namespace SistemaBiblioteca
{
    partial class FrmMultas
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
            this.lblIdMulta = new AntdUI.Label();
            this.txtIdMulta = new AntdUI.Input();
            this.lblLector = new AntdUI.Label();
            this.txtLector = new AntdUI.Input();
            this.lblMonto = new AntdUI.Label();
            this.txtMonto = new AntdUI.Input();
            this.lblEstadoPago = new AntdUI.Label();
            this.txtEstadoPago = new AntdUI.Input();
            this.btnPagarMulta = new AntdUI.Button();
            this.btnRecargar = new AntdUI.Button();
            this.txtBuscar = new AntdUI.Input();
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
            this.lblTituloHeader.Text = "Gestión y Cobro de Multas por Mora";
            // 
            // lblIdMulta
            // 
            this.lblIdMulta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIdMulta.Location = new System.Drawing.Point(15, 45);
            this.lblIdMulta.Margin = new System.Windows.Forms.Padding(2);
            this.lblIdMulta.Name = "lblIdMulta";
            this.lblIdMulta.Size = new System.Drawing.Size(60, 16);
            this.lblIdMulta.TabIndex = 1;
            this.lblIdMulta.Text = "ID Multa:";
            // 
            // txtIdMulta
            // 
            this.txtIdMulta.Enabled = false;
            this.txtIdMulta.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtIdMulta.Location = new System.Drawing.Point(15, 61);
            this.txtIdMulta.Margin = new System.Windows.Forms.Padding(2);
            this.txtIdMulta.Name = "txtIdMulta";
            this.txtIdMulta.Size = new System.Drawing.Size(60, 28);
            this.txtIdMulta.TabIndex = 2;
            // 
            // lblLector
            // 
            this.lblLector.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLector.Location = new System.Drawing.Point(86, 45);
            this.lblLector.Margin = new System.Windows.Forms.Padding(2);
            this.lblLector.Name = "lblLector";
            this.lblLector.Size = new System.Drawing.Size(90, 16);
            this.lblLector.TabIndex = 3;
            this.lblLector.Text = "Lector / Deudor:";
            // 
            // txtLector
            // 
            this.txtLector.Enabled = false;
            this.txtLector.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtLector.Location = new System.Drawing.Point(86, 61);
            this.txtLector.Margin = new System.Windows.Forms.Padding(2);
            this.txtLector.Name = "txtLector";
            this.txtLector.Size = new System.Drawing.Size(225, 28);
            this.txtLector.TabIndex = 4;
            // 
            // lblMonto
            // 
            this.lblMonto.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMonto.Location = new System.Drawing.Point(322, 45);
            this.lblMonto.Margin = new System.Windows.Forms.Padding(2);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new System.Drawing.Size(75, 16);
            this.lblMonto.TabIndex = 5;
            this.lblMonto.Text = "Monto (L.):";
            // 
            // txtMonto
            // 
            this.txtMonto.Enabled = false;
            this.txtMonto.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtMonto.Location = new System.Drawing.Point(322, 61);
            this.txtMonto.Margin = new System.Windows.Forms.Padding(2);
            this.txtMonto.Name = "txtMonto";
            this.txtMonto.Size = new System.Drawing.Size(82, 28);
            this.txtMonto.TabIndex = 6;
            // 
            // lblEstadoPago
            // 
            this.lblEstadoPago.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEstadoPago.Location = new System.Drawing.Point(412, 45);
            this.lblEstadoPago.Margin = new System.Windows.Forms.Padding(2);
            this.lblEstadoPago.Name = "lblEstadoPago";
            this.lblEstadoPago.Size = new System.Drawing.Size(75, 16);
            this.lblEstadoPago.TabIndex = 7;
            this.lblEstadoPago.Text = "Estado Pago:";
            // 
            // txtEstadoPago
            // 
            this.txtEstadoPago.Enabled = false;
            this.txtEstadoPago.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtEstadoPago.Location = new System.Drawing.Point(412, 61);
            this.txtEstadoPago.Margin = new System.Windows.Forms.Padding(2);
            this.txtEstadoPago.Name = "txtEstadoPago";
            this.txtEstadoPago.Size = new System.Drawing.Size(90, 28);
            this.txtEstadoPago.TabIndex = 8;
            // 
            // btnPagarMulta
            // 
            this.btnPagarMulta.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnPagarMulta.Location = new System.Drawing.Point(514, 61);
            this.btnPagarMulta.Margin = new System.Windows.Forms.Padding(2);
            this.btnPagarMulta.Name = "btnPagarMulta";
            this.btnPagarMulta.Size = new System.Drawing.Size(116, 28);
            this.btnPagarMulta.TabIndex = 9;
            this.btnPagarMulta.Text = "Registrar Pago";
            this.btnPagarMulta.Type = AntdUI.TTypeMini.Primary;
            this.btnPagarMulta.Click += new System.EventHandler(this.btnPagarMulta_Click);
            // 
            // btnRecargar
            // 
            this.btnRecargar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnRecargar.Location = new System.Drawing.Point(15, 106);
            this.btnRecargar.Margin = new System.Windows.Forms.Padding(2);
            this.btnRecargar.Name = "btnRecargar";
            this.btnRecargar.Size = new System.Drawing.Size(149, 28);
            this.btnRecargar.TabIndex = 10;
            this.btnRecargar.Text = "🧹 Recargar";
            this.btnRecargar.Click += new System.EventHandler(this.btnRecargar_Click);
            // 
            // txtBuscar
            // 
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBuscar.Location = new System.Drawing.Point(412, 106);
            this.txtBuscar.Margin = new System.Windows.Forms.Padding(2);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.PlaceholderText = "🔍 Buscar por lector o estado de multa...";
            this.txtBuscar.Size = new System.Drawing.Size(218, 28);
            this.txtBuscar.TabIndex = 11;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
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
            this.dataGridView1.Location = new System.Drawing.Point(15, 146);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(615, 349);
            this.dataGridView1.TabIndex = 12;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // FrmMultas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(645, 512);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.btnRecargar);
            this.Controls.Add(this.btnPagarMulta);
            this.Controls.Add(this.txtEstadoPago);
            this.Controls.Add(this.lblEstadoPago);
            this.Controls.Add(this.txtMonto);
            this.Controls.Add(this.lblMonto);
            this.Controls.Add(this.txtLector);
            this.Controls.Add(this.lblLector);
            this.Controls.Add(this.txtIdMulta);
            this.Controls.Add(this.lblIdMulta);
            this.Controls.Add(this.lblTituloHeader);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmMultas";
            this.Text = "Gestión de Multas";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Label lblTituloHeader;
        private AntdUI.Label lblIdMulta;
        private AntdUI.Input txtIdMulta;
        private AntdUI.Label lblLector;
        private AntdUI.Input txtLector;
        private AntdUI.Label lblMonto;
        private AntdUI.Input txtMonto;
        private AntdUI.Label lblEstadoPago;
        private AntdUI.Input txtEstadoPago;
        private AntdUI.Button btnPagarMulta;
        private AntdUI.Button btnRecargar;
        private AntdUI.Input txtBuscar;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}
