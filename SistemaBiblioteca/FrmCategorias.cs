using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SistemaBiblioteca
{
    public partial class FrmCategorias : Form
    {
        public FrmCategorias()
        {
            InitializeComponent();
            this.Load += FrmCategorias_Load;
        }

        private void FrmCategorias_Load(object sender, EventArgs e)
        {
            CargarCategoria();
        }

        private void CargarCategoria(string buscar = "")
        {
            try
            {
                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();
                    string query = @"SELECT id_categoria AS 'ID', nombre AS 'Nombre', descripcion AS 'Descripción'
                                     FROM categoria
                                     WHERE nombre LIKE @buscar OR descripcion LIKE @buscar
                                     ORDER BY id_categoria DESC";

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
                MessageBox.Show("Error al cargar categorías: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Limpiar()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtBuscar.Clear();
            txtNombre.Focus();
        }

        private List<string> Validar()
        {
            List<string> errores = new List<string>();

            // Validar Nombre
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errores.Add("• El nombre de la categoría es obligatorio.");
            }
            else if (txtNombre.Text.Trim().Length < 3)
            {
                errores.Add("• El nombre de la categoría debe tener al menos 3 caracteres.");
            }
            else if (txtNombre.Text.Trim().Length > 50)
            {
                errores.Add("• El nombre de la categoría no puede exceder los 50 caracteres.");
            }

            // Validar Descripción
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                errores.Add("• La descripción de la categoría es obligatoria.");
            }
            else if (txtDescripcion.Text.Trim().Length < 5)
            {
                errores.Add("• La descripción debe contener al menos 5 caracteres.");
            }
            else if (txtDescripcion.Text.Trim().Length > 150)
            {
                errores.Add("• La descripción no puede exceder los 150 caracteres.");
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
                    MessageBox.Show("Corrija los siguientes errores de validación:\n\n" + string.Join("\n", errores), "Validación de Campos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();

                    // Validar duplicidad de nombre
                    string checkQuery = "SELECT COUNT(*) FROM categoria WHERE LOWER(nombre) = LOWER(@nombre)";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                        int existe = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (existe > 0)
                        {
                            MessageBox.Show("Ya existe una categoría registrada con el nombre ingresado.", "Categoría Duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string query = @"INSERT INTO categoria (nombre, descripcion) VALUES (@nombre, @descripcion)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@descripcion", txtDescripcion.Text.Trim());

                        cmd.ExecuteNonQuery();
                        AntdUI.Message.success(this, "Categoría guardada exitosamente.");
                        Limpiar();
                        CargarCategoria();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar categoría: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                AntdUI.Message.warn(this, "Seleccione una categoría de la tabla para editar.");
                return;
            }

            try
            {
                List<string> errores = Validar();
                if (errores.Count > 0)
                {
                    MessageBox.Show("Corrija los siguientes errores de validación:\n\n" + string.Join("\n", errores), "Validación de Campos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idCat = Convert.ToInt32(txtId.Text);

                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();

                    // Validar duplicidad de nombre excluyendo la actual
                    string checkQuery = "SELECT COUNT(*) FROM categoria WHERE LOWER(nombre) = LOWER(@nombre) AND id_categoria != @id";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                        checkCmd.Parameters.AddWithValue("@id", idCat);
                        int existe = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (existe > 0)
                        {
                            MessageBox.Show("Ya existe otra categoría registrada con este nombre.", "Categoría Duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string query = @"UPDATE categoria SET nombre = @nombre, descripcion = @descripcion WHERE id_categoria = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", idCat);
                        cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@descripcion", txtDescripcion.Text.Trim());

                        cmd.ExecuteNonQuery();
                        AntdUI.Message.success(this, "Categoría actualizada exitosamente.");
                        Limpiar();
                        CargarCategoria();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar categoría: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                AntdUI.Message.warn(this, "Seleccione una categoría para eliminar.");
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar esta categoría?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    Conexion conexion = new Conexion();
                    using (MySqlConnection conn = conexion.ObtenerConexion())
                    {
                        conn.Open();
                        string query = @"DELETE FROM categoria WHERE id_categoria = @id";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));
                            cmd.ExecuteNonQuery();
                            AntdUI.Message.success(this, "Categoría eliminada.");
                            Limpiar();
                            CargarCategoria();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se puede eliminar la categoría porque tiene libros asociados: " + ex.Message, "Error de Integridad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarCategoria(txtBuscar.Text.Trim());
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];
                txtId.Text = fila.Cells["ID"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripción"].Value?.ToString() ?? "";
            }
        }
    }
}
