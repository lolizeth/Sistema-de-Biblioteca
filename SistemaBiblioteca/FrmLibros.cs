using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SistemaBiblioteca
{
    public partial class FrmLibros : Form
    {
        private Dictionary<string, int> categoriasMap = new Dictionary<string, int>();

        public FrmLibros()
        {
            InitializeComponent();
            this.Load += FrmLibros_Load;
        }

        private void FrmLibros_Load(object sender, EventArgs e)
        {
            CargarComboCategorias();
            CargarLibros();
        }

        private void CargarComboCategorias()
        {
            try
            {
                cmbCategoria.Items.Clear();
                categoriasMap.Clear();

                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();
                    string query = "SELECT id_categoria, nombre FROM categoria ORDER BY nombre ASC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = Convert.ToInt32(reader["id_categoria"]);
                                string nombre = reader["nombre"].ToString();
                                cmbCategoria.Items.Add(nombre);
                                categoriasMap[nombre] = id;
                            }
                        }
                    }
                }

                if (cmbCategoria.Items.Count > 0)
                    cmbCategoria.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorías en combo: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarLibros(string buscar = "")
        {
            try
            {
                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();
                    string query = @"SELECT l.id_libro AS 'ID', l.codigo AS 'Código', l.titulo AS 'Título', 
                                            l.autor AS 'Autor', l.isbn AS 'ISBN', c.nombre AS 'Categoría', 
                                            l.editorial AS 'Editorial', l.anio_publicacion AS 'Año', 
                                            l.cantidad_disponible AS 'Stock Disponible', l.ubicacion AS 'Ubicación'
                                     FROM libro l
                                     INNER JOIN categoria c ON l.id_categoria = c.id_categoria
                                     WHERE l.titulo LIKE @buscar OR l.autor LIKE @buscar OR l.codigo LIKE @buscar OR l.isbn LIKE @buscar OR c.nombre LIKE @buscar
                                     ORDER BY l.id_libro DESC";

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
                MessageBox.Show("Error al cargar catálogo de libros: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Limpiar()
        {
            txtId.Clear();
            txtCodigo.Clear();
            txtTitulo.Clear();
            txtAutor.Clear();
            txtIsbn.Clear();
            txtEditorial.Clear();
            txtAnio.Clear();
            txtStock.Clear();
            txtUbicacion.Clear();
            txtBuscar.Clear();
            if (cmbCategoria.Items.Count > 0) cmbCategoria.SelectedIndex = 0;
            txtCodigo.Focus();
        }

        private List<string> Validar()
        {
            List<string> errores = new List<string>();

            // 1. Código interno
            string codigo = txtCodigo.Text.Trim();
            if (string.IsNullOrWhiteSpace(codigo))
            {
                errores.Add("• El código interno del libro es obligatorio.");
            }
            else if (!Regex.IsMatch(codigo, @"^[a-zA-Z0-9\-]+$"))
            {
                errores.Add("• El código del libro debe ser alfanumérico (ej. LIB-001).");
            }

            // 2. Título del libro
            string titulo = txtTitulo.Text.Trim();
            if (string.IsNullOrWhiteSpace(titulo))
            {
                errores.Add("• El título del libro es obligatorio.");
            }
            else if (titulo.Length < 2)
            {
                errores.Add("• El título debe contener al menos 2 caracteres.");
            }

            // 3. Autor
            string autor = txtAutor.Text.Trim();
            if (string.IsNullOrWhiteSpace(autor))
            {
                errores.Add("• El autor del libro es obligatorio.");
            }
            else if (!Regex.IsMatch(autor, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s\.\']+$"))
            {
                errores.Add("• El nombre del autor solo debe contener letras y caracteres de puntuación estándar.");
            }

            // 4. ISBN
            string isbn = txtIsbn.Text.Trim();
            if (string.IsNullOrWhiteSpace(isbn))
            {
                errores.Add("• El código ISBN es obligatorio.");
            }
            else if (!Regex.IsMatch(isbn, @"^[0-9\-]+$") || isbn.Replace("-", "").Length < 10)
            {
                errores.Add("• El número ISBN debe contener dígitos y guiones (mínimo 10 números).");
            }

            // 5. Categoría
            if (cmbCategoria.SelectedItem == null || !categoriasMap.ContainsKey(cmbCategoria.SelectedItem.ToString()))
            {
                errores.Add("• Debe seleccionar una categoría válida.");
            }

            // 6. Editorial
            string editorial = txtEditorial.Text.Trim();
            if (string.IsNullOrWhiteSpace(editorial))
            {
                errores.Add("• La editorial responsable es obligatoria.");
            }

            // 7. Año de publicación
            string strAnio = txtAnio.Text.Trim();
            if (string.IsNullOrWhiteSpace(strAnio))
            {
                errores.Add("• El año de publicación es obligatorio.");
            }
            else if (!int.TryParse(strAnio, out int anio) || anio < 1500 || anio > DateTime.Now.Year + 1)
            {
                errores.Add($"• El año de publicación debe ser un valor numérico entre 1500 y {DateTime.Now.Year + 1}.");
            }

            // 8. Cantidad disponible (Stock)
            string strStock = txtStock.Text.Trim();
            if (string.IsNullOrWhiteSpace(strStock))
            {
                errores.Add("• La cantidad disponible de ejemplares es obligatoria.");
            }
            else if (!int.TryParse(strStock, out int stock) || stock < 0)
            {
                errores.Add("• La cantidad disponible debe ser un entero igual o mayor a 0.");
            }

            // 9. Ubicación
            string ubicacion = txtUbicacion.Text.Trim();
            if (string.IsNullOrWhiteSpace(ubicacion))
            {
                errores.Add("• La ubicación física en estante es obligatoria.");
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
                    MessageBox.Show("Por favor corrija los siguientes errores de validación:\n\n" + string.Join("\n", errores), "Validación de Formulario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idCat = categoriasMap[cmbCategoria.SelectedItem.ToString()];
                int anio = Convert.ToInt32(txtAnio.Text.Trim());
                int stock = Convert.ToInt32(txtStock.Text.Trim());

                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();

                    // Validar duplicidad de Código o ISBN
                    string checkQuery = "SELECT COUNT(*) FROM libro WHERE codigo = @codigo OR isbn = @isbn";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@codigo", txtCodigo.Text.Trim());
                        checkCmd.Parameters.AddWithValue("@isbn", txtIsbn.Text.Trim());
                        int existe = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (existe > 0)
                        {
                            MessageBox.Show("Ya existe un libro registrado con el mismo Código interno o ISBN.", "Libro Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string query = @"INSERT INTO libro (id_categoria, codigo, titulo, autor, isbn, editorial, anio_publicacion, cantidad_disponible, ubicacion)
                                     VALUES (@idCat, @codigo, @titulo, @autor, @isbn, @editorial, @anio, @stock, @ubicacion)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@idCat", idCat);
                        cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text.Trim());
                        cmd.Parameters.AddWithValue("@titulo", txtTitulo.Text.Trim());
                        cmd.Parameters.AddWithValue("@autor", txtAutor.Text.Trim());
                        cmd.Parameters.AddWithValue("@isbn", txtIsbn.Text.Trim());
                        cmd.Parameters.AddWithValue("@editorial", txtEditorial.Text.Trim());
                        cmd.Parameters.AddWithValue("@anio", anio);
                        cmd.Parameters.AddWithValue("@stock", stock);
                        cmd.Parameters.AddWithValue("@ubicacion", txtUbicacion.Text.Trim());

                        cmd.ExecuteNonQuery();
                        AntdUI.Message.success(this, "Libro guardado exitosamente.");
                        Limpiar();
                        CargarLibros();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar libro: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                AntdUI.Message.warn(this, "Seleccione un libro de la tabla para editar.");
                return;
            }

            try
            {
                List<string> errores = Validar();
                if (errores.Count > 0)
                {
                    MessageBox.Show("Por favor corrija los siguientes errores de validación:\n\n" + string.Join("\n", errores), "Validación de Formulario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idLibro = Convert.ToInt32(txtId.Text);
                int idCat = categoriasMap[cmbCategoria.SelectedItem.ToString()];
                int anio = Convert.ToInt32(txtAnio.Text.Trim());
                int stock = Convert.ToInt32(txtStock.Text.Trim());

                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();

                    // Validar duplicidad excluyendo el actual
                    string checkQuery = "SELECT COUNT(*) FROM libro WHERE (codigo = @codigo OR isbn = @isbn) AND id_libro != @id";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@codigo", txtCodigo.Text.Trim());
                        checkCmd.Parameters.AddWithValue("@isbn", txtIsbn.Text.Trim());
                        checkCmd.Parameters.AddWithValue("@id", idLibro);
                        int existe = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (existe > 0)
                        {
                            MessageBox.Show("Ya existe otro libro registrado con el mismo Código interno o ISBN.", "Libro Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string query = @"UPDATE libro 
                                     SET id_categoria = @idCat, codigo = @codigo, titulo = @titulo, 
                                         autor = @autor, isbn = @isbn, editorial = @editorial, 
                                         anio_publicacion = @anio, cantidad_disponible = @stock, ubicacion = @ubicacion 
                                     WHERE id_libro = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", idLibro);
                        cmd.Parameters.AddWithValue("@idCat", idCat);
                        cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text.Trim());
                        cmd.Parameters.AddWithValue("@titulo", txtTitulo.Text.Trim());
                        cmd.Parameters.AddWithValue("@autor", txtAutor.Text.Trim());
                        cmd.Parameters.AddWithValue("@isbn", txtIsbn.Text.Trim());
                        cmd.Parameters.AddWithValue("@editorial", txtEditorial.Text.Trim());
                        cmd.Parameters.AddWithValue("@anio", anio);
                        cmd.Parameters.AddWithValue("@stock", stock);
                        cmd.Parameters.AddWithValue("@ubicacion", txtUbicacion.Text.Trim());

                        cmd.ExecuteNonQuery();
                        AntdUI.Message.success(this, "Datos del libro actualizados exitosamente.");
                        Limpiar();
                        CargarLibros();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar libro: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                AntdUI.Message.warn(this, "Seleccione un libro para eliminar.");
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar este libro del catálogo?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    Conexion conexion = new Conexion();
                    using (MySqlConnection conn = conexion.ObtenerConexion())
                    {
                        conn.Open();
                        string query = @"DELETE FROM libro WHERE id_libro = @id";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));
                            cmd.ExecuteNonQuery();
                            AntdUI.Message.success(this, "Libro eliminado del catálogo.");
                            Limpiar();
                            CargarLibros();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se puede eliminar el libro porque cuenta con préstamos asociados: " + ex.Message, "Error de Integridad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarLibros(txtBuscar.Text.Trim());
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];
                txtId.Text = fila.Cells["ID"].Value.ToString();
                txtCodigo.Text = fila.Cells["Código"].Value.ToString();
                txtTitulo.Text = fila.Cells["Título"].Value.ToString();
                txtAutor.Text = fila.Cells["Autor"].Value.ToString();
                txtIsbn.Text = fila.Cells["ISBN"].Value.ToString();
                cmbCategoria.SelectedItem = fila.Cells["Categoría"].Value.ToString();
                txtEditorial.Text = fila.Cells["Editorial"].Value?.ToString() ?? "";
                txtAnio.Text = fila.Cells["Año"].Value?.ToString() ?? "";
                txtStock.Text = fila.Cells["Stock Disponible"].Value.ToString();
                txtUbicacion.Text = fila.Cells["Ubicación"].Value?.ToString() ?? "";
            }
        }
    }
}
