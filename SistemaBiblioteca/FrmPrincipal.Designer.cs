namespace SistemaBiblioteca
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblRol = new AntdUI.Label();
            this.lblBienvenida = new AntdUI.Label();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.btnCerrarSesion = new AntdUI.Button();
            this.btnReportes = new AntdUI.Button();
            this.btnMultas = new AntdUI.Button();
            this.btnDevoluciones = new AntdUI.Button();
            this.btnPrestamos = new AntdUI.Button();
            this.btnLibros = new AntdUI.Button();
            this.btnUsuarios = new AntdUI.Button();
            this.btnCategorias = new AntdUI.Button();
            this.pnlContenedor = new System.Windows.Forms.Panel();
            this.lblInfoInicio = new AntdUI.Label();
            this.pnlTop.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.pnlContenedor.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(21)))), ((int)(((byte)(41)))));
            this.pnlTop.Controls.Add(this.lblRol);
            this.pnlTop.Controls.Add(this.lblBienvenida);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(825, 49);
            this.pnlTop.TabIndex = 0;
            // 
            // lblRol
            // 
            this.lblRol.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRol.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(178)))), ((int)(((byte)(224)))));
            this.lblRol.Location = new System.Drawing.Point(525, 12);
            this.lblRol.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lblRol.Name = "lblRol";
            this.lblRol.Size = new System.Drawing.Size(285, 24);
            this.lblRol.TabIndex = 1;
            this.lblRol.Text = "Usuario: Admin | Rol: Administrador";
            this.lblRol.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblBienvenida
            // 
            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBienvenida.ForeColor = System.Drawing.Color.White;
            this.lblBienvenida.Location = new System.Drawing.Point(15, 12);
            this.lblBienvenida.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(375, 24);
            this.lblBienvenida.TabIndex = 0;
            this.lblBienvenida.Text = "Sistema de Gestión de Biblioteca";
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(12)))), ((int)(((byte)(23)))));
            this.pnlMenu.Controls.Add(this.btnCerrarSesion);
            this.pnlMenu.Controls.Add(this.btnReportes);
            this.pnlMenu.Controls.Add(this.btnMultas);
            this.pnlMenu.Controls.Add(this.btnDevoluciones);
            this.pnlMenu.Controls.Add(this.btnPrestamos);
            this.pnlMenu.Controls.Add(this.btnLibros);
            this.pnlMenu.Controls.Add(this.btnUsuarios);
            this.pnlMenu.Controls.Add(this.btnCategorias);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(0, 49);
            this.pnlMenu.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(165, 520);
            this.pnlMenu.TabIndex = 1;
            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnCerrarSesion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCerrarSesion.Location = new System.Drawing.Point(0, 483);
            this.btnCerrarSesion.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(165, 37);
            this.btnCerrarSesion.TabIndex = 7;
            this.btnCerrarSesion.Text = "🚪 Cerrar Sesión";
            this.btnCerrarSesion.Click += new System.EventHandler(this.btnCerrarSesion_Click);
            // 
            // btnReportes
            // 
            this.btnReportes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnReportes.Location = new System.Drawing.Point(8, 284);
            this.btnReportes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Size = new System.Drawing.Size(150, 37);
            this.btnReportes.TabIndex = 6;
            this.btnReportes.Text = "📊 Reportes Excel";
            this.btnReportes.Click += new System.EventHandler(this.btnReportes_Click);
            // 
            // btnMultas
            // 
            this.btnMultas.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnMultas.Location = new System.Drawing.Point(8, 240);
            this.btnMultas.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnMultas.Name = "btnMultas";
            this.btnMultas.Size = new System.Drawing.Size(150, 37);
            this.btnMultas.TabIndex = 5;
            this.btnMultas.Text = "💰 Multas y Cobros";
            this.btnMultas.Click += new System.EventHandler(this.btnMultas_Click);
            // 
            // btnDevoluciones
            // 
            this.btnDevoluciones.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDevoluciones.Location = new System.Drawing.Point(8, 195);
            this.btnDevoluciones.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDevoluciones.Name = "btnDevoluciones";
            this.btnDevoluciones.Size = new System.Drawing.Size(150, 37);
            this.btnDevoluciones.TabIndex = 4;
            this.btnDevoluciones.Text = "🔄 Devoluciones";
            this.btnDevoluciones.Click += new System.EventHandler(this.btnDevoluciones_Click);
            // 
            // btnPrestamos
            // 
            this.btnPrestamos.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPrestamos.Location = new System.Drawing.Point(8, 150);
            this.btnPrestamos.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnPrestamos.Name = "btnPrestamos";
            this.btnPrestamos.Size = new System.Drawing.Size(150, 37);
            this.btnPrestamos.TabIndex = 3;
            this.btnPrestamos.Text = "🔖 Préstamos";
            this.btnPrestamos.Click += new System.EventHandler(this.btnPrestamos_Click);
            // 
            // btnLibros
            // 
            this.btnLibros.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLibros.Location = new System.Drawing.Point(8, 106);
            this.btnLibros.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnLibros.Name = "btnLibros";
            this.btnLibros.Size = new System.Drawing.Size(150, 37);
            this.btnLibros.TabIndex = 2;
            this.btnLibros.Text = "📚 Libros / Inventario";
            this.btnLibros.Click += new System.EventHandler(this.btnLibros_Click);
            // 
            // btnUsuarios
            // 
            this.btnUsuarios.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnUsuarios.Location = new System.Drawing.Point(8, 61);
            this.btnUsuarios.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnUsuarios.Name = "btnUsuarios";
            this.btnUsuarios.Size = new System.Drawing.Size(150, 37);
            this.btnUsuarios.TabIndex = 1;
            this.btnUsuarios.Text = "👤 Lectores / Usuarios";
            this.btnUsuarios.Click += new System.EventHandler(this.btnUsuarios_Click);
            // 
            // btnCategorias
            // 
            this.btnCategorias.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCategorias.Location = new System.Drawing.Point(8, 16);
            this.btnCategorias.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCategorias.Name = "btnCategorias";
            this.btnCategorias.Size = new System.Drawing.Size(150, 37);
            this.btnCategorias.TabIndex = 0;
            this.btnCategorias.Text = "📂 Categorías";
            this.btnCategorias.Click += new System.EventHandler(this.btnCategorias_Click);
            // 
            // pnlContenedor
            // 
            this.pnlContenedor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlContenedor.Controls.Add(this.lblInfoInicio);
            this.pnlContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenedor.Location = new System.Drawing.Point(165, 49);
            this.pnlContenedor.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlContenedor.Name = "pnlContenedor";
            this.pnlContenedor.Size = new System.Drawing.Size(660, 520);
            this.pnlContenedor.TabIndex = 2;
            // 
            // lblInfoInicio
            // 
            this.lblInfoInicio.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblInfoInicio.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblInfoInicio.ForeColor = System.Drawing.Color.Gray;
            this.lblInfoInicio.Location = new System.Drawing.Point(105, 211);
            this.lblInfoInicio.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lblInfoInicio.Name = "lblInfoInicio";
            this.lblInfoInicio.Size = new System.Drawing.Size(450, 81);
            this.lblInfoInicio.TabIndex = 0;
            this.lblInfoInicio.Text = "Bienvenido al Sistema de Gestión de Biblioteca\r\nSeleccione una opción del menú la" +
    "teral para comenzar.";
            this.lblInfoInicio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(825, 569);
            this.Controls.Add(this.pnlContenedor);
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.pnlTop);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Gestión Bibliotecario - Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlTop.ResumeLayout(false);
            this.pnlMenu.ResumeLayout(false);
            this.pnlContenedor.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private AntdUI.Label lblBienvenida;
        private AntdUI.Label lblRol;
        private System.Windows.Forms.Panel pnlMenu;
        private AntdUI.Button btnCategorias;
        private AntdUI.Button btnUsuarios;
        private AntdUI.Button btnLibros;
        private AntdUI.Button btnPrestamos;
        private AntdUI.Button btnDevoluciones;
        private AntdUI.Button btnMultas;
        private AntdUI.Button btnReportes;
        private AntdUI.Button btnCerrarSesion;
        private System.Windows.Forms.Panel pnlContenedor;
        private AntdUI.Label lblInfoInicio;
    }
}
