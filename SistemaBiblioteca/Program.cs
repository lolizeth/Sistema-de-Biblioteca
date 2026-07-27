using System;
using System.IO;
using System.Windows.Forms;

namespace SistemaBiblioteca
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug_launch.log");
            File.WriteAllText(logPath, "Main iniciado a las " + DateTime.Now + "\r\n");

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                File.AppendAllText(logPath, "UnhandledException: " + e.ExceptionObject + "\r\n");
            };

            Application.ThreadException += (s, e) =>
            {
                File.AppendAllText(logPath, "ThreadException: " + e.Exception + "\r\n");
            };

            try
            {
                File.AppendAllText(logPath, "Llamando a EnableVisualStyles\r\n");
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                
                File.AppendAllText(logPath, "Instanciando FrmLogin...\r\n");
                FrmLogin login = new FrmLogin();
                
                File.AppendAllText(logPath, "Llamando a Application.Run(login)...\r\n");
                Application.Run(login);
                
                File.AppendAllText(logPath, "Application.Run finalizado normalmente.\r\n");
            }
            catch (Exception ex)
            {
                File.AppendAllText(logPath, "Excepcion en Main: " + ex.ToString() + "\r\n");
                MessageBox.Show("Fatal Error: " + ex.ToString());
            }
        }
    }
}
