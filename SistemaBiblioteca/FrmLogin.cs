using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SistemaBiblioteca
{
    public partial class FrmLogin : Form
    {
        private string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug_launch.log");

        public FrmLogin()
        {
            File.AppendAllText(logPath, "Entrando al constructor FrmLogin()\r\n");
            try
            {
                InitializeComponent();
                File.AppendAllText(logPath, "InitializeComponent() completado con exito en FrmLogin\r\n");
            }
            catch (Exception ex)
            {
                File.AppendAllText(logPath, "Error en InitializeComponent() FrmLogin: " + ex.ToString() + "\r\n");
                throw;
            }
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string username = txtUsuario.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                AntdUI.Message.error(this, "Por favor ingrese su usuario y contraseña.");
                return;
            }

            try
            {
                Conexion conexion = new Conexion();
                using (MySqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();
                    string query = @"SELECT id_sistema_user, username, nombre, rol 
                                     FROM usuario_sistema 
                                     WHERE username = @user AND password = @pass";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        cmd.Parameters.AddWithValue("@pass", password);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string nombreUsuario = reader["nombre"].ToString();
                                string rolUsuario = reader["rol"].ToString();

                                AntdUI.Message.success(this, "Bienvenido " + nombreUsuario);
                                
                                this.Hide();
                                FrmPrincipal principal = new FrmPrincipal(nombreUsuario, rolUsuario);
                                principal.FormClosed += (s, args) => this.Close();
                                principal.Show();
                            }
                            else
                            {
                                AntdUI.Message.error(this, "Usuario o contraseña incorrectos.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos: " + ex.Message, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
