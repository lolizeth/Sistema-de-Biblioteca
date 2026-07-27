namespace SistemaBiblioteca
{
    partial class FrmDevoluciones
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
            this.lblPrestamo = new AntdUI.Label();
            this.cmbPrestamo = new System.Windows.Forms.ComboBox();
            this.lblFechaDevolucion = new AntdUI.Label();
            this.dtpFechaDevolucion = new System.Windows.Forms.DateTimePicker();
            this.lblDiasAtraso = new AntdUI.Label();
            this.txtDiasAtraso = new AntdUI.Input();
            this.lblMontoMulta = new AntdUI.Label();
            this.txtMontoMulta = new AntdUI.Input();
            this.btnRegistrar = new AntdUI.Button();
            this.btnRecargar = new AntdUI.Button();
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
            this.lblTituloHeader.Size = new System.Drawing.Size(338, 24);
            this.lblTituloHeader.TabIndex = 0;
            this.lblTituloHeader.Text = "Registro y Control de Devoluciones";
            // 
            // lblPrestamo
            // 
            this.lblPrestamo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPrestamo.Location = new System.Drawing.Point(15, 45);
            this.lblPrestamo.Margin = new System.Windows.Forms.Padding(2);
            this.lblPrestamo.Name = "lblPrestamo";
            this.lblPrestamo.Size = new System.Drawing.Size(150, 16);
            this.lblPrestamo.TabIndex = 1;
            this.lblPrestamo.Text = "Seleccionar Préstamo Activo:";
            // 
            // cmbPrestamo
            // 
            this.cmbPrestamo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrestamo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPrestamo.FormattingEnabled = true;
            this.cmbPrestamo.Location = new System.Drawing.Point(15, 61);
            this.cmbPrestamo.Margin = new System.Windows.Forms.Padding(2);
            this.cmbPrestamo.Name = "cmbPrestamo";
            this.cmbPrestamo.Size = new System.Drawing.Size(376, 25);
            this.cmbPrestamo.TabIndex = 2;
            this.cmbPrestamo.SelectedIndexChanged += new System.EventHandler(this.cmbPrestamo_SelectedIndexChanged);
            // 
            // lblFechaDevolucion
            // 
            this.lblFechaDevolucion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFechaDevolucion.Location = new System.Drawing.Point(405, 45);
            this.lblFechaDevolucion.Margin = new System.Windows.Forms.Padding(2);
            this.lblFechaDevolucion.Name = "lblFechaDevolucion";
            this.lblFechaDevolucion.Size = new System.Drawing.Size(105, 16);
            this.lblFechaDevolucion.TabIndex = 3;
            this.lblFechaDevolucion.Text = "Fecha Devolución:";
            // 
            // dtpFechaDevolucion
            // 
            this.dtpFechaDevolucion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFechaDevolucion.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaDevolucion.Location = new System.Drawing.Point(405, 61);
            this.dtpFechaDevolucion.Margin = new System.Windows.Forms.Padding(2);
            this.dtpFechaDevolucion.Name = "dtpFechaDevolucion";
            this.dtpFechaDevolucion.Size = new System.Drawing.Size(106, 25);
            this.dtpFechaDevolucion.TabIndex = 4;
            this.dtpFechaDevolucion.ValueChanged += new System.EventHandler(this.dtpFechaDevolucion_ValueChanged);
            // 
            // lblDiasAtraso
            // 
            this.lblDiasAtraso.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDiasAtraso.Location = new System.Drawing.Point(518, 45);
            this.lblDiasAtraso.Margin = new System.Windows.Forms.Padding(2);
            this.lblDiasAtraso.Name = "lblDiasAtraso";
            this.lblDiasAtraso.Size = new System.Drawing.Size(52, 16);
            this.lblDiasAtraso.TabIndex = 5;
            this.lblDiasAtraso.Text = "Días Atraso:";
            // 
            // txtDiasAtraso
            // 
            this.txtDiasAtraso.Enabled = false;
            this.txtDiasAtraso.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtDiasAtraso.Location = new System.Drawing.Point(518, 61);
            this.txtDiasAtraso.Margin = new System.Windows.Forms.Padding(2);
            this.txtDiasAtraso.Name = "txtDiasAtraso";
            this.txtDiasAtraso.Size = new System.Drawing.Size(70, 25);
            this.txtDiasAtraso.TabIndex = 6;
            this.txtDiasAtraso.Text = "0";
            // 
            // lblMontoMulta
            // 
            this.lblMontoMulta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMontoMulta.Location = new System.Drawing.Point(592, 45);
            this.lblMontoMulta.Margin = new System.Windows.Forms.Padding(2);
            this.lblMontoMulta.Name = "lblMontoMulta";
            this.lblMontoMulta.Size = new System.Drawing.Size(52, 16);
            this.lblMontoMulta.TabIndex = 7;
            this.lblMontoMulta.Text = "Multa (L.):";
            // 
            // txtMontoMulta
            // 
            this.txtMontoMulta.Enabled = false;
            this.txtMontoMulta.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtMontoMulta.Location = new System.Drawing.Point(592, 61);
            this.txtMontoMulta.Margin = new System.Windows.Forms.Padding(2);
            this.txtMontoMulta.Name = "txtMontoMulta";
            this.txtMontoMulta.Size = new System.Drawing.Size(91, 25);
            this.txtMontoMulta.TabIndex = 8;
            this.txtMontoMulta.Text = "0.00";
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRegistrar.Location = new System.Drawing.Point(15, 102);
            this.btnRegistrar.Margin = new System.Windows.Forms.Padding(2);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(179, 28);
            this.btnRegistrar.TabIndex = 9;
            this.btnRegistrar.Text = "🔄 Procesar Devolución";
            this.btnRegistrar.Type = AntdUI.TTypeMini.Primary;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnRecargar
            // 
            this.btnRecargar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnRecargar.Location = new System.Drawing.Point(214, 102);
            this.btnRecargar.Margin = new System.Windows.Forms.Padding(2);
            this.btnRecargar.Name = "btnRecargar";
            this.btnRecargar.Size = new System.Drawing.Size(117, 28);
            this.btnRecargar.TabIndex = 10;
            this.btnRecargar.Text = "🧹 Recargar";
            this.btnRecargar.Click += new System.EventHandler(this.btnRecargar_Click);
            // 
            // txtBuscar
            // 
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBuscar.Location = new System.Drawing.Point(412, 142);
            this.txtBuscar.Margin = new System.Windows.Forms.Padding(2);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.PlaceholderText = "🔍 Buscar devoluciones realizadas...";
            this.txtBuscar.Size = new System.Drawing.Size(218, 28);
            this.txtBuscar.TabIndex = 11;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // lblGridTitulo
            // 
            this.lblGridTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblGridTitulo.Location = new System.Drawing.Point(15, 146);
            this.lblGridTitulo.Margin = new System.Windows.Forms.Padding(2);
            this.lblGridTitulo.Name = "lblGridTitulo";
            this.lblGridTitulo.Size = new System.Drawing.Size(240, 20);
            this.lblGridTitulo.TabIndex = 12;
            this.lblGridTitulo.Text = "Historial de Devoluciones Procesadas";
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
            this.dataGridView1.Location = new System.Drawing.Point(15, 175);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(668, 321);
            this.dataGridView1.TabIndex = 13;
            // 
            // FrmDevoluciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(694, 512);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblGridTitulo);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.btnRecargar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.txtMontoMulta);
            this.Controls.Add(this.lblMontoMulta);
            this.Controls.Add(this.txtDiasAtraso);
            this.Controls.Add(this.lblDiasAtraso);
            this.Controls.Add(this.dtpFechaDevolucion);
            this.Controls.Add(this.lblFechaDevolucion);
            this.Controls.Add(this.cmbPrestamo);
            this.Controls.Add(this.lblPrestamo);
            this.Controls.Add(this.lblTituloHeader);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmDevoluciones";
            this.Text = "Registro de Devoluciones";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Label lblTituloHeader;
        private AntdUI.Label lblPrestamo;
        private System.Windows.Forms.ComboBox cmbPrestamo;
        private AntdUI.Label lblFechaDevolucion;
        private System.Windows.Forms.DateTimePicker dtpFechaDevolucion;
        private AntdUI.Label lblDiasAtraso;
        private AntdUI.Input txtDiasAtraso;
        private AntdUI.Label lblMontoMulta;
        private AntdUI.Input txtMontoMulta;
        private AntdUI.Button btnRegistrar;
        private AntdUI.Button btnRecargar;
        private AntdUI.Input txtBuscar;
        private AntdUI.Label lblGridTitulo;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}
