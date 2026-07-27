using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SistemaBiblioteca
{
    public partial class FrmUsuarios : Form
    {
        public FrmUsuarios()
        {
            InitializeComponent();
            this.Load += FrmUsuarios_Load;
        }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            cmbTipo.SelectedIndex = 0;
            CargarUsuarios();
        }

        private void CargarUsuarios(string buscar = "")
        {
            try
            {
                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();
                    string query = @"SELECT id_usuario AS 'ID', identidad AS 'Identidad', nombre AS 'Nombre', 
                                            telefono AS 'Teléfono', correo AS 'Correo', direccion AS 'Dirección', 
                                            tipo_usuario AS 'Tipo Usuario', 
                                            CASE WHEN estado = 1 THEN 'Activo' ELSE 'Inactivo' END AS 'Estado'
                                     FROM usuario
                                     WHERE nombre LIKE @buscar OR identidad LIKE @buscar OR correo LIKE @buscar
                                     ORDER BY id_usuario DESC";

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
                MessageBox.Show("Error al cargar usuarios: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Limpiar()
        {
            txtId.Clear();
            txtIdentidad.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
            cmbTipo.SelectedIndex = 0;
            swEstado.Checked = true;
            txtBuscar.Clear();
            txtIdentidad.Focus();
        }

        private List<string> Validar()
        {
            List<string> errores = new List<string>();

            // 1. Validar Identidad
            string identidad = txtIdentidad.Text.Trim();
            if (string.IsNullOrWhiteSpace(identidad))
            {
                errores.Add("• El número de identidad es obligatorio.");
            }
            else if (!Regex.IsMatch(identidad, @"^[0-9\-]+$"))
            {
                errores.Add("• El número de identidad solo debe contener números y guiones.");
            }
            else if (identidad.Replace("-", "").Length < 8 || identidad.Replace("-", "").Length > 15)
            {
                errores.Add("• El número de identidad debe tener entre 8 y 15 dígitos.");
            }

            // 2. Validar Nombre Completo
            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                errores.Add("• El nombre completo del lector es obligatorio.");
            }
            else if (nombre.Length < 3)
            {
                errores.Add("• El nombre del lector debe contener al menos 3 caracteres.");
            }
            else if (!Regex.IsMatch(nombre, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s\.\']+$"))
            {
                errores.Add("• El nombre solo debe contener letras y espacios.");
            }

            // 3. Validar Teléfono
            string telefono = txtTelefono.Text.Trim();
            if (string.IsNullOrWhiteSpace(telefono))
            {
                errores.Add("• El número telefónico es obligatorio.");
            }
            else if (!Regex.IsMatch(telefono, @"^[0-9\-\+\s]{8,15}$"))
            {
                errores.Add("• El teléfono ingresado no tiene un formato válido (ej. 9988-7766).");
            }

            // 4. Validar Correo Electrónico
            string correo = txtCorreo.Text.Trim();
            if (string.IsNullOrWhiteSpace(correo))
            {
                errores.Add("• El correo electrónico es obligatorio.");
            }
            else if (!Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errores.Add("• El formato del correo electrónico es inválido (ej. usuario@dominio.com).");
            }

            // 5. Validar Dirección
            string direccion = txtDireccion.Text.Trim();
            if (string.IsNullOrWhiteSpace(direccion))
            {
                errores.Add("• La dirección de residencia es obligatoria.");
            }
            else if (direccion.Length < 5)
            {
                errores.Add("• La dirección debe contener al menos 5 caracteres descriptivos.");
            }

            // 6. Validar Tipo de Usuario
            if (cmbTipo.SelectedItem == null)
            {
                errores.Add("• Debe seleccionar el tipo de usuario (Estudiante, Docente, Administrativo).");
            }

            return errores;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                List<string> errores = Validar();
                if (errores.Count > 0)
                {
                    MessageBox.Show("Por favor corrija los siguientes errores:\n\n" + string.Join("\n", errores), "Validación de Formulario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();

                    // Validar duplicidad de Identidad
                    string checkQuery = "SELECT COUNT(*) FROM usuario WHERE identidad = @identidad";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@identidad", txtIdentidad.Text.Trim());
                        int existe = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (existe > 0)
                        {
                            MessageBox.Show("El número de identidad ya se encuentra registrado en el sistema.", "Identidad Duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string query = @"INSERT INTO usuario (identidad, nombre, telefono, correo, direccion, tipo_usuario, estado)
                                     VALUES (@identidad, @nombre, @telefono, @correo, @direccion, @tipo, @estado)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@identidad", txtIdentidad.Text.Trim());
                        cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text.Trim());
                        cmd.Parameters.AddWithValue("@correo", txtCorreo.Text.Trim());
                        cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text.Trim());
                        cmd.Parameters.AddWithValue("@tipo", cmbTipo.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@estado", swEstado.Checked ? 1 : 0);

                        cmd.ExecuteNonQuery();
                        AntdUI.Message.success(this, "Lector registrado exitosamente.");
                        Limpiar();
                        CargarUsuarios();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar lector: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                AntdUI.Message.warn(this, "Seleccione un usuario de la tabla para editar.");
                return;
            }

            try
            {
                List<string> errores = Validar();
                if (errores.Count > 0)
                {
                    MessageBox.Show("Por favor corrija los siguientes errores:\n\n" + string.Join("\n", errores), "Validación de Formulario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idUser = Convert.ToInt32(txtId.Text);

                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();

                    // Validar duplicidad de Identidad excluyendo el actual
                    string checkQuery = "SELECT COUNT(*) FROM usuario WHERE identidad = @identidad AND id_usuario != @id";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@identidad", txtIdentidad.Text.Trim());
                        checkCmd.Parameters.AddWithValue("@id", idUser);
                        int existe = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (existe > 0)
                        {
                            MessageBox.Show("El número de identidad ingresado ya pertenece a otro lector.", "Identidad Duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string query = @"UPDATE usuario 
                                     SET identidad = @identidad, nombre = @nombre, telefono = @telefono, 
                                         correo = @correo, direccion = @direccion, tipo_usuario = @tipo, estado = @estado 
                                     WHERE id_usuario = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", idUser);
                        cmd.Parameters.AddWithValue("@identidad", txtIdentidad.Text.Trim());
                        cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text.Trim());
                        cmd.Parameters.AddWithValue("@correo", txtCorreo.Text.Trim());
                        cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text.Trim());
                        cmd.Parameters.AddWithValue("@tipo", cmbTipo.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@estado", swEstado.Checked ? 1 : 0);

                        cmd.ExecuteNonQuery();
                        AntdUI.Message.success(this, "Datos del lector actualizados exitosamente.");
                        Limpiar();
                        CargarUsuarios();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar usuario: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                AntdUI.Message.warn(this, "Seleccione un usuario para desactivar.");
                return;
            }

            if (MessageBox.Show("¿Desea cambiar el estado de la membresía a Inactivo?", "Confirmación de Desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    Conexion conexion = new Conexion();
                    using (MySqlConnection conn = conexion.ObtenerConexion())
                    {
                        conn.Open();
                        string query = @"UPDATE usuario SET estado = 0 WHERE id_usuario = @id";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));
                            cmd.ExecuteNonQuery();
                            AntdUI.Message.success(this, "Lector desactivado correctamente.");
                            Limpiar();
                            CargarUsuarios();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al desactivar usuario: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarUsuarios(txtBuscar.Text.Trim());
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];
                txtId.Text = fila.Cells["ID"].Value.ToString();
                txtIdentidad.Text = fila.Cells["Identidad"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtTelefono.Text = fila.Cells["Teléfono"].Value?.ToString() ?? "";
                txtCorreo.Text = fila.Cells["Correo"].Value?.ToString() ?? "";
                txtDireccion.Text = fila.Cells["Dirección"].Value?.ToString() ?? "";
                cmbTipo.SelectedItem = fila.Cells["Tipo Usuario"].Value?.ToString();
                swEstado.Checked = fila.Cells["Estado"].Value.ToString() == "Activo";
            }
        }
    }
}
