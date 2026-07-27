using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SistemaBiblioteca
{
    public partial class FrmMultas : Form
    {
        public FrmMultas()
        {
            InitializeComponent();
            this.Load += FrmMultas_Load;
        }

        private void FrmMultas_Load(object sender, EventArgs e)
        {
            CargarMultas();
        }

        private void CargarMultas(string buscar = "")
        {
            try
            {
                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();
                    string query = @"SELECT m.id_multa AS 'ID Multa', m.id_prestamo AS 'ID Préstamo', 
                                            u.nombre AS 'Lector / Usuario', u.identidad AS 'Identidad', 
                                            l.titulo AS 'Libro',
                                            m.monto AS 'Monto (L.)', 
                                            DATE_FORMAT(m.fecha_generada, '%Y-%m-%d') AS 'Fecha Generada', 
                                            m.estado_pago AS 'Estado Pago', 
                                            IFNULL(DATE_FORMAT(m.fecha_pago, '%Y-%m-%d'), '---') AS 'Fecha Pago'
                                     FROM multa m
                                     INNER JOIN prestamo p ON m.id_prestamo = p.id_prestamo
                                     INNER JOIN usuario u ON p.id_usuario = u.id_usuario
                                     INNER JOIN libro l ON p.id_libro = l.id_libro
                                     WHERE u.nombre LIKE @buscar OR u.identidad LIKE @buscar OR m.estado_pago LIKE @buscar
                                     ORDER BY m.id_multa DESC";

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
                MessageBox.Show("Error al cargar multas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Limpiar()
        {
            txtIdMulta.Clear();
            txtLector.Clear();
            txtMonto.Clear();
            txtEstadoPago.Clear();
            txtBuscar.Clear();
        }

        private void btnPagarMulta_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIdMulta.Text))
            {
                AntdUI.Message.warn(this, "Seleccione una multa de la lista para procesar el pago.");
                return;
            }

            if (txtEstadoPago.Text.Equals("Pagada", StringComparison.OrdinalIgnoreCase))
            {
                AntdUI.Message.warn(this, "Esta multa ya ha sido pagada previamente.");
                return;
            }

            if (MessageBox.Show($"¿Confirmar el cobro de L. {txtMonto.Text} al lector {txtLector.Text}?", "Confirmación de Pago", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    Conexion conexion = new Conexion();
                    using (MySqlConnection conn = conexion.ObtenerConexion())
                    {
                        conn.Open();
                        string query = @"UPDATE multa 
                                         SET estado_pago = 'Pagada', fecha_pago = @fPago 
                                         WHERE id_multa = @idM";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@idM", Convert.ToInt32(txtIdMulta.Text));
                            cmd.Parameters.AddWithValue("@fPago", DateTime.Today.ToString("yyyy-MM-dd"));
                            cmd.ExecuteNonQuery();

                            AntdUI.Message.success(this, "Pago registrado y comprobante emitido correctamente.");
                            Limpiar();
                            CargarMultas();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al registrar pago de multa: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRecargar_Click(object sender, EventArgs e)
        {
            Limpiar();
            CargarMultas();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarMultas(txtBuscar.Text.Trim());
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];
                txtIdMulta.Text = fila.Cells["ID Multa"].Value.ToString();
                txtLector.Text = fila.Cells["Lector / Usuario"].Value.ToString();
                txtMonto.Text = Convert.ToDecimal(fila.Cells["Monto (L.)"].Value).ToString("N2");
                txtEstadoPago.Text = fila.Cells["Estado Pago"].Value.ToString();
            }
        }
    }
}
