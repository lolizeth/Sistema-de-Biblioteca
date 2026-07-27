using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using ClosedXML.Excel;
using MySql.Data.MySqlClient;

namespace SistemaBiblioteca
{
    public partial class FrmReportes : Form
    {
        public FrmReportes()
        {
            InitializeComponent();
            this.Load += FrmReportes_Load;
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            cmbReporte.SelectedIndex = 0;
            GenerarReporte();
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            GenerarReporte();
        }

        private void GenerarReporte()
        {
            int index = cmbReporte.SelectedIndex;
            string query = "";

            switch (index)
            {
                case 0: // Catálogo Completo de Libros
                    query = @"SELECT l.codigo AS 'Código', l.titulo AS 'Título del Libro', l.autor AS 'Autor', 
                                     c.nombre AS 'Categoría', l.isbn AS 'ISBN', l.editorial AS 'Editorial', 
                                     l.anio_publicacion AS 'Año', l.cantidad_disponible AS 'Stock Disponible', 
                                     l.ubicacion AS 'Ubicación'
                              FROM libro l
                              INNER JOIN categoria c ON l.id_categoria = c.id_categoria
                              ORDER BY l.titulo ASC";
                    break;

                case 1: // Historial General de Préstamos
                    query = @"SELECT p.id_prestamo AS 'ID Préstamo', u.nombre AS 'Lector / Usuario', u.identidad AS 'Identidad', 
                                     l.titulo AS 'Libro Prestado', l.codigo AS 'Código Libro',
                                     DATE_FORMAT(p.fecha_prestamo, '%Y-%m-%d') AS 'Fecha Préstamo', 
                                     DATE_FORMAT(p.fecha_limite, '%Y-%m-%d') AS 'Fecha Límite', 
                                     p.estado AS 'Estado'
                              FROM prestamo p
                              INNER JOIN usuario u ON p.id_usuario = u.id_usuario
                              INNER JOIN libro l ON p.id_libro = l.id_libro
                              ORDER BY p.id_prestamo DESC";
                    break;

                case 2: // Préstamos Vencidos (Mora Activa)
                    query = @"SELECT p.id_prestamo AS 'ID Préstamo', u.nombre AS 'Lector / Usuario', u.telefono AS 'Teléfono Contacto',
                                     l.titulo AS 'Libro Vencido', 
                                     DATE_FORMAT(p.fecha_prestamo, '%Y-%m-%d') AS 'Fecha Préstamo', 
                                     DATE_FORMAT(p.fecha_limite, '%Y-%m-%d') AS 'Fecha Límite Vencida',
                                     DATEDIFF(CURDATE(), p.fecha_limite) AS 'Días de Retraso Activos'
                              FROM prestamo p
                              INNER JOIN usuario u ON p.id_usuario = u.id_usuario
                              INNER JOIN libro l ON p.id_libro = l.id_libro
                              WHERE p.estado = 'Activo' AND p.fecha_limite < CURDATE()
                              ORDER BY DATEDIFF(CURDATE(), p.fecha_limite) DESC";
                    break;

                case 3: // Control de Multas y Recaudación
                    query = @"SELECT m.id_multa AS 'ID Multa', m.id_prestamo AS 'ID Préstamo', u.nombre AS 'Lector Deudor', 
                                     l.titulo AS 'Libro', m.monto AS 'Monto Multa (L.)', 
                                     DATE_FORMAT(m.fecha_generada, '%Y-%m-%d') AS 'Fecha Generada', 
                                     m.estado_pago AS 'Estado Pago', 
                                     IFNULL(DATE_FORMAT(m.fecha_pago, '%Y-%m-%d'), '---') AS 'Fecha Pago'
                              FROM multa m
                              INNER JOIN prestamo p ON m.id_prestamo = p.id_prestamo
                              INNER JOIN usuario u ON p.id_usuario = u.id_usuario
                              INNER JOIN libro l ON p.id_libro = l.id_libro
                              ORDER BY m.id_multa DESC";
                    break;

                case 4: // Lectores y Estado de Membresía
                    query = @"SELECT id_usuario AS 'ID Lector', identidad AS 'N° Identidad', nombre AS 'Nombre Completo', 
                                     telefono AS 'Teléfono', correo AS 'Correo Electrónico', direccion AS 'Dirección Residencia', 
                                     tipo_usuario AS 'Tipo Lector', 
                                     CASE WHEN estado = 1 THEN 'Activo' ELSE 'Inactivo' END AS 'Estado Membresía'
                              FROM usuario
                              ORDER BY nombre ASC";
                    break;
            }

            try
            {
                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable tabla = new DataTable();
                        adapter.Fill(tabla);
                        dataGridView1.DataSource = tabla;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar reporte: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                AntdUI.Message.warn(this, "No hay información disponible para exportar.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivos de Excel (*.xlsx)|*.xlsx";
            sfd.FileName = $"Reporte_Biblioteca_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable dataTable = (DataTable)dataGridView1.DataSource;

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add(dataTable, "Reporte Biblioteca");
                        ws.Columns().AdjustToContents();
                        wb.SaveAs(sfd.FileName);
                    }

                    AntdUI.Message.success(this, "Reporte exportado exitosamente a Excel.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar a Excel: " + ex.Message, "Error de Exportación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
