using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SistemaBiblioteca
{
    public partial class FrmPrestamos : Form
    {
        private Dictionary<string, int> usuariosMap = new Dictionary<string, int>();
        private Dictionary<string, int> librosMap = new Dictionary<string, int>();

        public FrmPrestamos()
        {
            InitializeComponent();
            this.Load += FrmPrestamos_Load;
        }

        private void FrmPrestamos_Load(object sender, EventArgs e)
        {
            dtpFechaPrestamo.Value = DateTime.Today;
            dtpFechaLimite.Value = DateTime.Today.AddDays(14); // 14 días reglamentarios de préstamo

            CargarUsuariosActivos();
            CargarLibrosDisponibles();
            CargarPrestamos();
        }

        private void dtpFechaPrestamo_ValueChanged(object sender, EventArgs e)
        {
            dtpFechaLimite.Value = dtpFechaPrestamo.Value.AddDays(14);
        }

        private void CargarUsuariosActivos()
        {
            try
            {
                cmbUsuario.Items.Clear();
                usuariosMap.Clear();

                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();
                    string query = "SELECT id_usuario, nombre, identidad FROM usuario WHERE estado = 1 ORDER BY nombre ASC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = Convert.ToInt32(reader["id_usuario"]);
                                string texto = $"{reader["nombre"]} (Identidad: {reader["identidad"]})";
                                cmbUsuario.Items.Add(texto);
                                usuariosMap[texto] = id;
                            }
                        }
                    }
                }

                if (cmbUsuario.Items.Count > 0) cmbUsuario.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios activos: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarLibrosDisponibles()
        {
            try
            {
                cmbLibro.Items.Clear();
                librosMap.Clear();

                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();
                    string query = "SELECT id_libro, titulo, codigo, cantidad_disponible FROM libro WHERE cantidad_disponible > 0 ORDER BY titulo ASC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = Convert.ToInt32(reader["id_libro"]);
                                string texto = $"{reader["titulo"]} [{reader["codigo"]}] - Disponibles: {reader["cantidad_disponible"]}";
                                cmbLibro.Items.Add(texto);
                                librosMap[texto] = id;
                            }
                        }
                    }
                }

                if (cmbLibro.Items.Count > 0) cmbLibro.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar libros disponibles: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarPrestamos(string buscar = "")
        {
            try
            {
                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();
                    string query = @"SELECT p.id_prestamo AS 'ID Préstamo', u.nombre AS 'Lector / Usuario', u.identidad AS 'Identidad',
                                            l.titulo AS 'Libro Prestado', l.codigo AS 'Código Libro',
                                            DATE_FORMAT(p.fecha_prestamo, '%Y-%m-%d') AS 'Fecha Préstamo', 
                                            DATE_FORMAT(p.fecha_limite, '%Y-%m-%d') AS 'Fecha Límite', 
                                            p.estado AS 'Estado'
                                     FROM prestamo p
                                     INNER JOIN usuario u ON p.id_usuario = u.id_usuario
                                     INNER JOIN libro l ON p.id_libro = l.id_libro
                                     WHERE u.nombre LIKE @buscar OR u.identidad LIKE @buscar OR l.titulo LIKE @buscar OR l.codigo LIKE @buscar
                                     ORDER BY p.id_prestamo DESC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@buscar", "%" + buscar + "%");
                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable tabla = new DataTable();
                        adapter.Fill(tabla);
                        dataGridView1.DataSource = tabla;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar lista de préstamos: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<string> Validar()
        {
            List<string> errores = new List<string>();

            // Validar selección de usuario
            if (cmbUsuario.SelectedItem == null || !usuariosMap.ContainsKey(cmbUsuario.SelectedItem.ToString()))
            {
                errores.Add("• Debe seleccionar un lector / usuario activo de la lista.");
            }

            // Validar selección de libro
            if (cmbLibro.SelectedItem == null || !librosMap.ContainsKey(cmbLibro.SelectedItem.ToString()))
            {
                errores.Add("• Debe seleccionar un libro disponible para préstamo.");
            }

            // Validar fechas
            if (dtpFechaLimite.Value.Date <= dtpFechaPrestamo.Value.Date)
            {
                errores.Add("• La fecha límite de devolución debe ser posterior a la fecha de préstamo.");
            }

            return errores;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            List<string> errores = Validar();
            if (errores.Count > 0)
            {
                MessageBox.Show("Por favor corrija los siguientes errores:\n\n" + string.Join("\n", errores), "Validación de Préstamo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idUsuario = usuariosMap[cmbUsuario.SelectedItem.ToString()];
            int idLibro = librosMap[cmbLibro.SelectedItem.ToString()];
            DateTime fechaPrestamo = dtpFechaPrestamo.Value.Date;
            DateTime fechaLimite = dtpFechaLimite.Value.Date;

            Conexion conexion = new Conexion();
            using (MySqlConnection conn = conexion.ObtenerConexion())
            {
                conn.Open();

                // Validar si el usuario tiene multas pendientes de pago
                string checkMultas = @"SELECT COUNT(*) FROM multa m
                                       INNER JOIN prestamo p ON m.id_prestamo = p.id_prestamo
                                       WHERE p.id_usuario = @idUser AND m.estado_pago = 'Pendiente'";
                using (MySqlCommand cmdM = new MySqlCommand(checkMultas, conn))
                {
                    cmdM.Parameters.AddWithValue("@idUser", idUsuario);
                    int multasPendientes = Convert.ToInt32(cmdM.ExecuteScalar());
                    if (multasPendientes > 0)
                    {
                        MessageBox.Show("El lector seleccionado tiene multas pendientes de pago. No es posible autorizar nuevos préstamos hasta cancelar su saldo pendiente.", "Lector en Mora", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Validar préstamos activos máximos del usuario (límite de 3 libros por lector)
                string checkPrestamosActivos = "SELECT COUNT(*) FROM prestamo WHERE id_usuario = @idUser AND estado = 'Activo'";
                using (MySqlCommand cmdP = new MySqlCommand(checkPrestamosActivos, conn))
                {
                    cmdP.Parameters.AddWithValue("@idUser", idUsuario);
                    int prestamosActivos = Convert.ToInt32(cmdP.ExecuteScalar());
                    if (prestamosActivos >= 3)
                    {
                        MessageBox.Show("El lector ya cuenta con 3 préstamos activos (límite máximo permitido). Deberá devolver un libro antes de solicitar otro.", "Límite de Préstamos Alcanzado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                using (MySqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Validar disponibilidad actual del libro en la BD
                        string queryCheck = "SELECT cantidad_disponible FROM libro WHERE id_libro = @idLibro FOR UPDATE";
                        using (MySqlCommand cmdCheck = new MySqlCommand(queryCheck, conn, trans))
                        {
                            cmdCheck.Parameters.AddWithValue("@idLibro", idLibro);
                            int stock = Convert.ToInt32(cmdCheck.ExecuteScalar());
                            if (stock <= 0)
                            {
                                trans.Rollback();
                                AntdUI.Message.error(this, "El libro seleccionado ya no cuenta con ejemplares disponibles.");
                                CargarLibrosDisponibles();
                                return;
                            }
                        }

                        // 2. Insertar préstamo
                        string queryInsert = @"INSERT INTO prestamo (id_usuario, id_libro, fecha_prestamo, fecha_limite, estado)
                                               VALUES (@idUser, @idLibro, @fPrestamo, @fLimite, 'Activo')";
                        using (MySqlCommand cmdInsert = new MySqlCommand(queryInsert, conn, trans))
                        {
                            cmdInsert.Parameters.AddWithValue("@idUser", idUsuario);
                            cmdInsert.Parameters.AddWithValue("@idLibro", idLibro);
                            cmdInsert.Parameters.AddWithValue("@fPrestamo", fechaPrestamo.ToString("yyyy-MM-dd"));
                            cmdInsert.Parameters.AddWithValue("@fLimite", fechaLimite.ToString("yyyy-MM-dd"));
                            cmdInsert.ExecuteNonQuery();
                        }

                        // 3. Decrementar stock disponible
                        string queryUpdate = "UPDATE libro SET cantidad_disponible = cantidad_disponible - 1 WHERE id_libro = @idLibro";
                        using (MySqlCommand cmdUpdate = new MySqlCommand(queryUpdate, conn, trans))
                        {
                            cmdUpdate.Parameters.AddWithValue("@idLibro", idLibro);
                            cmdUpdate.ExecuteNonQuery();
                        }

                        trans.Commit();
                        AntdUI.Message.success(this, "Préstamo registrado exitosamente.");

                        CargarLibrosDisponibles();
                        CargarPrestamos();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show("Error al autorizar préstamo: " + ex.Message, "Error en Transacción", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            CargarUsuariosActivos();
            CargarLibrosDisponibles();
            CargarPrestamos();
            txtBuscar.Clear();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarPrestamos(txtBuscar.Text.Trim());
        }
    }
}
