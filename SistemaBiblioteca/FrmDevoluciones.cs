using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SistemaBiblioteca
{
    public partial class FrmDevoluciones : Form
    {
        private class InfoPrestamo
        {
            public int IdPrestamo { get; set; }
            public int IdLibro { get; set; }
            public DateTime FechaPrestamo { get; set; }
            public DateTime FechaLimite { get; set; }
        }

        private Dictionary<string, InfoPrestamo> prestamosMap = new Dictionary<string, InfoPrestamo>();
        private const decimal TARIFA_MULTA_DIARIA = 10.00m; // L. 10.00 lempiras por día de retraso

        public FrmDevoluciones()
        {
            InitializeComponent();
            this.Load += FrmDevoluciones_Load;
        }

        private void FrmDevoluciones_Load(object sender, EventArgs e)
        {
            dtpFechaDevolucion.Value = DateTime.Today;
            CargarPrestamosActivos();
            CargarDevoluciones();
        }

        private void CargarPrestamosActivos()
        {
            try
            {
                cmbPrestamo.Items.Clear();
                prestamosMap.Clear();

                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();
                    string query = @"SELECT p.id_prestamo, p.id_libro, u.nombre, l.titulo, l.codigo, p.fecha_prestamo, p.fecha_limite
                                     FROM prestamo p
                                     INNER JOIN usuario u ON p.id_usuario = u.id_usuario
                                     INNER JOIN libro l ON p.id_libro = l.id_libro
                                     WHERE p.estado = 'Activo' OR p.estado = 'Vencido'
                                     ORDER BY p.id_prestamo DESC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int idP = Convert.ToInt32(reader["id_prestamo"]);
                                int idL = Convert.ToInt32(reader["id_libro"]);
                                DateTime fPrest = Convert.ToDateTime(reader["fecha_prestamo"]);
                                DateTime fLim = Convert.ToDateTime(reader["fecha_limite"]);
                                string texto = $"Préstamo #{idP} - Lector: {reader["nombre"]} | Libro: {reader["titulo"]} [{reader["codigo"]}] (Límite: {fLim:yyyy-MM-dd})";

                                cmbPrestamo.Items.Add(texto);
                                prestamosMap[texto] = new InfoPrestamo
                                {
                                    IdPrestamo = idP,
                                    IdLibro = idL,
                                    FechaPrestamo = fPrest,
                                    FechaLimite = fLim
                                };
                            }
                        }
                    }
                }

                if (cmbPrestamo.Items.Count > 0)
                {
                    cmbPrestamo.SelectedIndex = 0;
                    CalcularDiasMulta();
                }
                else
                {
                    txtDiasAtraso.Text = "0";
                    txtMontoMulta.Text = "0.00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar préstamos activos: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalcularDiasMulta()
        {
            if (cmbPrestamo.SelectedItem == null || !prestamosMap.ContainsKey(cmbPrestamo.SelectedItem.ToString()))
            {
                txtDiasAtraso.Text = "0";
                txtMontoMulta.Text = "0.00";
                return;
            }

            InfoPrestamo info = prestamosMap[cmbPrestamo.SelectedItem.ToString()];
            DateTime fDevolucion = dtpFechaDevolucion.Value.Date;
            DateTime fLimite = info.FechaLimite.Date;

            if (fDevolucion > fLimite)
            {
                TimeSpan diferencia = fDevolucion - fLimite;
                int dias = (int)diferencia.TotalDays;
                decimal multa = dias * TARIFA_MULTA_DIARIA;

                txtDiasAtraso.Text = dias.ToString();
                txtMontoMulta.Text = multa.ToString("N2");
            }
            else
            {
                txtDiasAtraso.Text = "0";
                txtMontoMulta.Text = "0.00";
            }
        }

        private void cmbPrestamo_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalcularDiasMulta();
        }

        private void dtpFechaDevolucion_ValueChanged(object sender, EventArgs e)
        {
            CalcularDiasMulta();
        }

        private void CargarDevoluciones(string buscar = "")
        {
            try
            {
                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();
                    string query = @"SELECT d.id_devolucion AS 'ID Devolución', d.id_prestamo AS 'ID Préstamo', 
                                            u.nombre AS 'Lector / Usuario', l.titulo AS 'Libro Devuelto',
                                            DATE_FORMAT(d.fecha_devolucion, '%Y-%m-%d') AS 'Fecha Devolución', 
                                            d.dias_atraso AS 'Días Atraso',
                                            IFNULL(m.monto, 0.00) AS 'Monto Multa (L.)',
                                            IFNULL(m.estado_pago, 'Sin Multa') AS 'Estado Multa'
                                     FROM devolucion d
                                     INNER JOIN prestamo p ON d.id_prestamo = p.id_prestamo
                                     INNER JOIN usuario u ON p.id_usuario = u.id_usuario
                                     INNER JOIN libro l ON p.id_libro = l.id_libro
                                     LEFT JOIN multa m ON p.id_prestamo = m.id_prestamo
                                     WHERE u.nombre LIKE @buscar OR l.titulo LIKE @buscar
                                     ORDER BY d.id_devolucion DESC";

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
                MessageBox.Show("Error al cargar historial de devoluciones: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<string> Validar()
        {
            List<string> errores = new List<string>();

            if (cmbPrestamo.SelectedItem == null || !prestamosMap.ContainsKey(cmbPrestamo.SelectedItem.ToString()))
            {
                errores.Add("• Debe seleccionar un préstamo activo de la lista para procesar la devolución.");
            }
            else
            {
                InfoPrestamo info = prestamosMap[cmbPrestamo.SelectedItem.ToString()];
                if (dtpFechaDevolucion.Value.Date < info.FechaPrestamo.Date)
                {
                    errores.Add($"• La fecha de devolución ({dtpFechaDevolucion.Value:yyyy-MM-dd}) no puede ser anterior a la fecha en que se realizó el préstamo ({info.FechaPrestamo:yyyy-MM-dd}).");
                }
            }

            return errores;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            List<string> errores = Validar();
            if (errores.Count > 0)
            {
                MessageBox.Show("Por favor corrija los siguientes errores:\n\n" + string.Join("\n", errores), "Validación de Devolución", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            InfoPrestamo info = prestamosMap[cmbPrestamo.SelectedItem.ToString()];
            int idPrestamo = info.IdPrestamo;
            int idLibro = info.IdLibro;
            DateTime fDevolucion = dtpFechaDevolucion.Value.Date;
            int diasAtraso = Convert.ToInt32(txtDiasAtraso.Text);
            decimal montoMulta = Convert.ToDecimal(txtMontoMulta.Text);

            Conexion conexion = new Conexion();
            using (MySqlConnection conn = conexion.ObtenerConexion())
            {
                conn.Open();
                using (MySqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Insertar devolución
                        string queryDev = @"INSERT INTO devolucion (id_prestamo, fecha_devolucion, dias_atraso)
                                            VALUES (@idP, @fDev, @dias)";
                        using (MySqlCommand cmdDev = new MySqlCommand(queryDev, conn, trans))
                        {
                            cmdDev.Parameters.AddWithValue("@idP", idPrestamo);
                            cmdDev.Parameters.AddWithValue("@fDev", fDevolucion.ToString("yyyy-MM-dd"));
                            cmdDev.Parameters.AddWithValue("@dias", diasAtraso);
                            cmdDev.ExecuteNonQuery();
                        }

                        // 2. Actualizar préstamo a Finalizado
                        string queryP = "UPDATE prestamo SET estado = 'Finalizado' WHERE id_prestamo = @idP";
                        using (MySqlCommand cmdP = new MySqlCommand(queryP, conn, trans))
                        {
                            cmdP.Parameters.AddWithValue("@idP", idPrestamo);
                            cmdP.ExecuteNonQuery();
                        }

                        // 3. Incrementar stock del libro devuelto
                        string queryL = "UPDATE libro SET cantidad_disponible = cantidad_disponible + 1 WHERE id_libro = @idL";
                        using (MySqlCommand cmdL = new MySqlCommand(queryL, conn, trans))
                        {
                            cmdL.Parameters.AddWithValue("@idL", idLibro);
                            cmdL.ExecuteNonQuery();
                        }

                        // 4. Si hay días de atraso, generar multa automáticamente
                        if (diasAtraso > 0 && montoMulta > 0)
                        {
                            string queryM = @"INSERT INTO multa (id_prestamo, monto, fecha_generada, estado_pago)
                                              VALUES (@idP, @monto, @fGen, 'Pendiente')";
                            using (MySqlCommand cmdM = new MySqlCommand(queryM, conn, trans))
                            {
                                cmdM.Parameters.AddWithValue("@idP", idPrestamo);
                                cmdM.Parameters.AddWithValue("@monto", montoMulta);
                                cmdM.Parameters.AddWithValue("@fGen", fDevolucion.ToString("yyyy-MM-dd"));
                                cmdM.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();

                        if (diasAtraso > 0)
                        {
                            AntdUI.Message.warn(this, $"Devolución procesada con {diasAtraso} días de mora. Se generó una multa de L. {montoMulta:N2}");
                        }
                        else
                        {
                            AntdUI.Message.success(this, "Devolución registrada exitosamente sin penalizaciones.");
                        }

                        CargarPrestamosActivos();
                        CargarDevoluciones();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show("Error al procesar devolución: " + ex.Message, "Error en Transacción", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnRecargar_Click(object sender, EventArgs e)
        {
            CargarPrestamosActivos();
            CargarDevoluciones();
            txtBuscar.Clear();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarDevoluciones(txtBuscar.Text.Trim());
        }
    }
}
