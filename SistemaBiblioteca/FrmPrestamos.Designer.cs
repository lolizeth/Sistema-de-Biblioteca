namespace SistemaBiblioteca
{
    partial class FrmPrestamos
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
            this.lblTituloHeader = new AntdUI.Label();
            this.lblUsuario = new AntdUI.Label();
            this.cmbUsuario = new System.Windows.Forms.ComboBox();
            this.lblLibro = new AntdUI.Label();
            this.cmbLibro = new System.Windows.Forms.ComboBox();
            this.lblFechaPrestamo = new AntdUI.Label();
            this.dtpFechaPrestamo = new System.Windows.Forms.DateTimePicker();
            this.lblFechaLimite = new AntdUI.Label();
            this.dtpFechaLimite = new System.Windows.Forms.DateTimePicker();
            this.btnRegistrar = new AntdUI.Button();
            this.btnLimpiar = new AntdUI.Button();
            this.txtBuscar = new AntdUI.Input();
            this.lblGridTitulo = new AntdUI.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTituloHeader
            // 
            this.lblTituloHeader.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTituloHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.lblTituloHeader.Location = new System.Drawing.Point(15, 12);
            this.lblTituloHeader.Margin = new System.Windows.Forms.Padding(2);
            this.lblTituloHeader.Name = "lblTituloHeader";
            this.lblTituloHeader.Size = new System.Drawing.Size(300, 24);
            this.lblTituloHeader.TabIndex = 0;
            this.lblTituloHeader.Text = "Registro y Consulta de Préstamos";
            // 
            // lblUsuario
            // 
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUsuario.Location = new System.Drawing.Point(15, 45);
            this.lblUsuario.Margin = new System.Windows.Forms.Padding(2);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(135, 16);
            this.lblUsuario.TabIndex = 1;
            this.lblUsuario.Text = "Lector / Usuario Activo:";
            // 
            // cmbUsuario
            // 
            this.cmbUsuario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUsuario.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbUsuario.FormattingEnabled = true;
            this.cmbUsuario.Location = new System.Drawing.Point(15, 61);
            this.cmbUsuario.Margin = new System.Windows.Forms.Padding(2);
            this.cmbUsuario.Name = "cmbUsuario";
            this.cmbUsuario.Size = new System.Drawing.Size(264, 25);
            this.cmbUsuario.TabIndex = 2;
            // 
            // lblLibro
            // 
            this.lblLibro.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLibro.Location = new System.Drawing.Point(292, 45);
            this.lblLibro.Margin = new System.Windows.Forms.Padding(2);
            this.lblLibro.Name = "lblLibro";
            this.lblLibro.Size = new System.Drawing.Size(150, 16);
            this.lblLibro.TabIndex = 3;
            this.lblLibro.Text = "Libro Disponible:";
            // 
            // cmbLibro
            // 
            this.cmbLibro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLibro.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbLibro.FormattingEnabled = true;
            this.cmbLibro.Location = new System.Drawing.Point(292, 61);
            this.cmbLibro.Margin = new System.Windows.Forms.Padding(2);
            this.cmbLibro.Name = "cmbLibro";
            this.cmbLibro.Size = new System.Drawing.Size(338, 25);
            this.cmbLibro.TabIndex = 4;
            // 
            // lblFechaPrestamo
            // 
            this.lblFechaPrestamo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFechaPrestamo.Location = new System.Drawing.Point(15, 93);
            this.lblFechaPrestamo.Margin = new System.Windows.Forms.Padding(2);
            this.lblFechaPrestamo.Name = "lblFechaPrestamo";
            this.lblFechaPrestamo.Size = new System.Drawing.Size(90, 16);
            this.lblFechaPrestamo.TabIndex = 5;
            this.lblFechaPrestamo.Text = "Fecha Préstamo:";
            // 
            // dtpFechaPrestamo
            // 
            this.dtpFechaPrestamo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFechaPrestamo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaPrestamo.Location = new System.Drawing.Point(15, 110);
            this.dtpFechaPrestamo.Margin = new System.Windows.Forms.Padding(2);
            this.dtpFechaPrestamo.Name = "dtpFechaPrestamo";
            this.dtpFechaPrestamo.Size = new System.Drawing.Size(121, 25);
            this.dtpFechaPrestamo.TabIndex = 6;
            this.dtpFechaPrestamo.ValueChanged += new System.EventHandler(this.dtpFechaPrestamo_ValueChanged);
            // 
            // lblFechaLimite
            // 
            this.lblFechaLimite.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFechaLimite.Location = new System.Drawing.Point(150, 93);
            this.lblFechaLimite.Margin = new System.Windows.Forms.Padding(2);
            this.lblFechaLimite.Name = "lblFechaLimite";
            this.lblFechaLimite.Size = new System.Drawing.Size(128, 16);
            this.lblFechaLimite.TabIndex = 7;
            this.lblFechaLimite.Text = "Fecha Límite Devolución:";
            // 
            // dtpFechaLimite
            // 
            this.dtpFechaLimite.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFechaLimite.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaLimite.Location = new System.Drawing.Point(150, 110);
            this.dtpFechaLimite.Margin = new System.Windows.Forms.Padding(2);
            this.dtpFechaLimite.Name = "dtpFechaLimite";
            this.dtpFechaLimite.Size = new System.Drawing.Size(128, 25);
            this.dtpFechaLimite.TabIndex = 8;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRegistrar.Location = new System.Drawing.Point(292, 107);
            this.btnRegistrar.Margin = new System.Windows.Forms.Padding(2);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(120, 28);
            this.btnRegistrar.TabIndex = 9;
            this.btnRegistrar.Text = "🔖 Autorizar Préstamo";
            this.btnRegistrar.Type = AntdUI.TTypeMini.Primary;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLimpiar.Location = new System.Drawing.Point(420, 107);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(2);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(128, 28);
            this.btnLimpiar.TabIndex = 10;
            this.btnLimpiar.Text = "🧹 Recargar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // txtBuscar
            // 
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBuscar.Location = new System.Drawing.Point(412, 146);
            this.txtBuscar.Margin = new System.Windows.Forms.Padding(2);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.PlaceholderText = "🔍 Buscar préstamo por lector o libro...";
            this.txtBuscar.Size = new System.Drawing.Size(218, 28);
            this.txtBuscar.TabIndex = 11;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // lblGridTitulo
            // 
            this.lblGridTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblGridTitulo.Location = new System.Drawing.Point(15, 150);
            this.lblGridTitulo.Margin = new System.Windows.Forms.Padding(2);
            this.lblGridTitulo.Name = "lblGridTitulo";
            this.lblGridTitulo.Size = new System.Drawing.Size(225, 20);
            this.lblGridTitulo.TabIndex = 12;
            this.lblGridTitulo.Text = "Listado de Préstamos Registrados";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(15, 179);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(615, 317);
            this.dataGridView1.TabIndex = 13;
            // 
            // FrmPrestamos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(645, 512);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblGridTitulo);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.dtpFechaLimite);
            this.Controls.Add(this.lblFechaLimite);
            this.Controls.Add(this.dtpFechaPrestamo);
            this.Controls.Add(this.lblFechaPrestamo);
            this.Controls.Add(this.cmbLibro);
            this.Controls.Add(this.lblLibro);
            this.Controls.Add(this.cmbUsuario);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.lblTituloHeader);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmPrestamos";
            this.Text = "Registro de Préstamos";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Label lblTituloHeader;
        private AntdUI.Label lblUsuario;
        private System.Windows.Forms.ComboBox cmbUsuario;
        private AntdUI.Label lblLibro;
        private System.Windows.Forms.ComboBox cmbLibro;
        private AntdUI.Label lblFechaPrestamo;
        private System.Windows.Forms.DateTimePicker dtpFechaPrestamo;
        private AntdUI.Label lblFechaLimite;
        private System.Windows.Forms.DateTimePicker dtpFechaLimite;
        private AntdUI.Button btnRegistrar;
        private AntdUI.Button btnLimpiar;
        private AntdUI.Input txtBuscar;
        private AntdUI.Label lblGridTitulo;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}
