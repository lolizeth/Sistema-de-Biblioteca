namespace SistemaBiblioteca
{
    partial class FrmReportes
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
            this.lblTipoReporte = new AntdUI.Label();
            this.cmbReporte = new System.Windows.Forms.ComboBox();
            this.btnGenerar = new AntdUI.Button();
            this.btnExportar = new AntdUI.Button();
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
            this.lblTituloHeader.Size = new System.Drawing.Size(375, 24);
            this.lblTituloHeader.TabIndex = 0;
            this.lblTituloHeader.Text = "Reportes Generales y Exportación a Excel";
            // 
            // lblTipoReporte
            // 
            this.lblTipoReporte.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTipoReporte.Location = new System.Drawing.Point(15, 45);
            this.lblTipoReporte.Margin = new System.Windows.Forms.Padding(2);
            this.lblTipoReporte.Name = "lblTipoReporte";
            this.lblTipoReporte.Size = new System.Drawing.Size(135, 16);
            this.lblTipoReporte.TabIndex = 1;
            this.lblTipoReporte.Text = "Seleccionar Reporte:";
            // 
            // cmbReporte
            // 
            this.cmbReporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReporte.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbReporte.FormattingEnabled = true;
            this.cmbReporte.Items.AddRange(new object[] {
            "📚 Catálogo Completo de Libros",
            "🔖 Historial General de Préstamos",
            "⚠️ Préstamos Vencidos (Mora Activa)",
            "💰 Control de Multas y Recaudación",
            "👤 Lectores y Estado de Membresía"});
            this.cmbReporte.Location = new System.Drawing.Point(15, 61);
            this.cmbReporte.Margin = new System.Windows.Forms.Padding(2);
            this.cmbReporte.Name = "cmbReporte";
            this.cmbReporte.Size = new System.Drawing.Size(349, 25);
            this.cmbReporte.TabIndex = 2;
            // 
            // btnGenerar
            // 
            this.btnGenerar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGenerar.Location = new System.Drawing.Point(392, 59);
            this.btnGenerar.Margin = new System.Windows.Forms.Padding(2);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(164, 28);
            this.btnGenerar.TabIndex = 3;
            this.btnGenerar.Text = "🔍 Generar Reporte";
            this.btnGenerar.Type = AntdUI.TTypeMini.Primary;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExportar.Location = new System.Drawing.Point(585, 59);
            this.btnExportar.Margin = new System.Windows.Forms.Padding(2);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(155, 28);
            this.btnExportar.TabIndex = 4;
            this.btnExportar.Text = "📊 Exportar a Excel";
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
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
            this.dataGridView1.Location = new System.Drawing.Point(15, 102);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(725, 394);
            this.dataGridView1.TabIndex = 5;
            // 
            // FrmReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(751, 512);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnExportar);
            this.Controls.Add(this.btnGenerar);
            this.Controls.Add(this.cmbReporte);
            this.Controls.Add(this.lblTipoReporte);
            this.Controls.Add(this.lblTituloHeader);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmReportes";
            this.Text = "Reportes y Exportación";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Label lblTituloHeader;
        private AntdUI.Label lblTipoReporte;
        private System.Windows.Forms.ComboBox cmbReporte;
        private AntdUI.Button btnGenerar;
        private AntdUI.Button btnExportar;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}
