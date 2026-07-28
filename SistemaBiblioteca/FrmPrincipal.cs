using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaBiblioteca
{
    public partial class FrmPrincipal : Form
    {
        private string nombreUsuario;
        private string rolUsuario;
        private Form formularioActivo = null;

        public FrmPrincipal(string nombre, string rol)
        {
            InitializeComponent();
            this.nombreUsuario = nombre;
            this.rolUsuario = rol;
            AplicarPermisosPorRol();
        }

        private void AplicarPermisosPorRol()
        {
            lblRol.Text = $"Usuario: {nombreUsuario} | Rol: {rolUsuario}";

            // RNF-04: Limitar funciones según rol
            if (rolUsuario.Equals("Auxiliar", StringComparison.OrdinalIgnoreCase))
            {
                btnCategorias.Enabled = false;
                btnUsuarios.Enabled = false;
                btnReportes.Enabled = false;
            }
        }

        private void AbrirFormularioHijo(Form formularioHijo)
        {
            if (formularioActivo != null)
            {
                formularioActivo.Close();
            }
            formularioActivo = formularioHijo;
            formularioHijo.TopLevel = false;
            formularioHijo.FormBorderStyle = FormBorderStyle.None;
            formularioHijo.Dock = DockStyle.Fill;
            pnlContenedor.Controls.Add(formularioHijo);
            pnlContenedor.Tag = formularioHijo;
            formularioHijo.BringToFront();
            formularioHijo.Show();

        }

        private void btnCategorias_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmCategorias());
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmUsuarios());
        }

        private void btnLibros_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmLibros());
        }

        private void btnPrestamos_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmPrestamos());
        }

        private void btnDevoluciones_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmDevoluciones());
        }

        private void btnMultas_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmMultas());
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FrmReportes());
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmLogin login = new FrmLogin();
            login.Show();
        }
    }
}
