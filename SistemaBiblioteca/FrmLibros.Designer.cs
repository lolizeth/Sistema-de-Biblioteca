namespace SistemaBiblioteca
{
    partial class FrmLibros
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLibros));
            this.lblTituloHeader = new AntdUI.Label();
            this.lblId = new AntdUI.Label();
            this.txtId = new AntdUI.Input();
            this.lblCodigo = new AntdUI.Label();
            this.txtCodigo = new AntdUI.Input();
            this.lblTitulo = new AntdUI.Label();
            this.txtTitulo = new AntdUI.Input();
            this.lblAutor = new AntdUI.Label();
            this.txtAutor = new AntdUI.Input();
            this.lblIsbn = new AntdUI.Label();
            this.txtIsbn = new AntdUI.Input();
            this.lblCategoria = new AntdUI.Label();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.lblEditorial = new AntdUI.Label();
            this.txtEditorial = new AntdUI.Input();
            this.lblAnio = new AntdUI.Label();
            this.txtAnio = new AntdUI.Input();
            this.lblStock = new AntdUI.Label();
            this.txtStock = new AntdUI.Input();
            this.lblUbicacion = new AntdUI.Label();
            this.txtUbicacion = new AntdUI.Input();
            this.btnGuardar = new AntdUI.Button();
            this.btnEditar = new AntdUI.Button();
            this.btnEliminar = new AntdUI.Button();
            this.btnLimpiar = new AntdUI.Button();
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
            this.lblTituloHeader.Size = new System.Drawing.Size(300, 24);
            this.lblTituloHeader.TabIndex = 0;
            this.lblTituloHeader.Text = "Gestión de Libros e Inventario";
            // 
            // lblId
            // 
            this.lblId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblId.Location = new System.Drawing.Point(15, 41);
            this.lblId.Margin = new System.Windows.Forms.Padding(2);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(45, 16);
            this.lblId.TabIndex = 1;
            this.lblId.Text = "ID:";
            // 
            // txtId
            // 
            this.txtId.Enabled = false;
            this.txtId.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtId.Location = new System.Drawing.Point(15, 57);
            this.txtId.Margin = new System.Windows.Forms.Padding(2);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(61, 28);
            this.txtId.TabIndex = 2;
            // 
            // lblCodigo
            // 
            this.lblCodigo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCodigo.Location = new System.Drawing.Point(80, 41);
            this.lblCodigo.Margin = new System.Windows.Forms.Padding(2);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(75, 16);
            this.lblCodigo.TabIndex = 3;
            this.lblCodigo.Text = "Código:";
            // 
            // txtCodigo
            // 
            this.txtCodigo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCodigo.Location = new System.Drawing.Point(80, 57);
            this.txtCodigo.Margin = new System.Windows.Forms.Padding(2);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.PlaceholderText = "LIB-001";
            this.txtCodigo.Size = new System.Drawing.Size(93, 28);
            this.txtCodigo.TabIndex = 4;
            // 
            // lblTitulo
            // 
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTitulo.Location = new System.Drawing.Point(177, 40);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(2);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(90, 16);
            this.lblTitulo.TabIndex = 5;
            this.lblTitulo.Text = "Título del Libro:";
            // 
            // txtTitulo
            // 
            this.txtTitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTitulo.Location = new System.Drawing.Point(177, 57);
            this.txtTitulo.Margin = new System.Windows.Forms.Padding(2);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.PlaceholderText = "Título de la obra";
            this.txtTitulo.Size = new System.Drawing.Size(265, 28);
            this.txtTitulo.TabIndex = 6;
            // 
            // lblAutor
            // 
            this.lblAutor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAutor.Location = new System.Drawing.Point(446, 41);
            this.lblAutor.Margin = new System.Windows.Forms.Padding(2);
            this.lblAutor.Name = "lblAutor";
            this.lblAutor.Size = new System.Drawing.Size(75, 16);
            this.lblAutor.TabIndex = 7;
            this.lblAutor.Text = "Autor:";
            // 
            // txtAutor
            // 
            this.txtAutor.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAutor.Location = new System.Drawing.Point(446, 57);
            this.txtAutor.Margin = new System.Windows.Forms.Padding(2);
            this.txtAutor.Name = "txtAutor";
            this.txtAutor.PlaceholderText = "Nombre del autor";
            this.txtAutor.Size = new System.Drawing.Size(184, 28);
            this.txtAutor.TabIndex = 8;
            // 
            // lblIsbn
            // 
            this.lblIsbn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIsbn.Location = new System.Drawing.Point(636, 41);
            this.lblIsbn.Margin = new System.Windows.Forms.Padding(2);
            this.lblIsbn.Name = "lblIsbn";
            this.lblIsbn.Size = new System.Drawing.Size(75, 16);
            this.lblIsbn.TabIndex = 9;
            this.lblIsbn.Text = "ISBN:";
            // 
            // txtIsbn
            // 
            this.txtIsbn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtIsbn.Location = new System.Drawing.Point(636, 57);
            this.txtIsbn.Margin = new System.Windows.Forms.Padding(2);
            this.txtIsbn.Name = "txtIsbn";
            this.txtIsbn.PlaceholderText = "978-0000000000";
            this.txtIsbn.Size = new System.Drawing.Size(138, 28);
            this.txtIsbn.TabIndex = 10;
            // 
            // lblCategoria
            // 
            this.lblCategoria.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCategoria.Location = new System.Drawing.Point(15, 89);
            this.lblCategoria.Margin = new System.Windows.Forms.Padding(2);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(75, 16);
            this.lblCategoria.TabIndex = 11;
            this.lblCategoria.Text = "Categoría:";
            // 
            // cmbCategoria
            // 
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCategoria.FormattingEnabled = true;
            this.cmbCategoria.Location = new System.Drawing.Point(15, 106);
            this.cmbCategoria.Margin = new System.Windows.Forms.Padding(2);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(136, 28);
            this.cmbCategoria.TabIndex = 12;
            // 
            // lblEditorial
            // 
            this.lblEditorial.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEditorial.Location = new System.Drawing.Point(158, 89);
            this.lblEditorial.Margin = new System.Windows.Forms.Padding(2);
            this.lblEditorial.Name = "lblEditorial";
            this.lblEditorial.Size = new System.Drawing.Size(75, 16);
            this.lblEditorial.TabIndex = 13;
            this.lblEditorial.Text = "Editorial:";
            // 
            // txtEditorial
            // 
            this.txtEditorial.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEditorial.Location = new System.Drawing.Point(158, 106);
            this.txtEditorial.Margin = new System.Windows.Forms.Padding(2);
            this.txtEditorial.Name = "txtEditorial";
            this.txtEditorial.PlaceholderText = "Editorial";
            this.txtEditorial.Size = new System.Drawing.Size(220, 28);
            this.txtEditorial.TabIndex = 14;
            // 
            // lblAnio
            // 
            this.lblAnio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAnio.Location = new System.Drawing.Point(390, 89);
            this.lblAnio.Margin = new System.Windows.Forms.Padding(2);
            this.lblAnio.Name = "lblAnio";
            this.lblAnio.Size = new System.Drawing.Size(52, 16);
            this.lblAnio.TabIndex = 15;
            this.lblAnio.Text = "Año:";
            // 
            // txtAnio
            // 
            this.txtAnio.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAnio.Location = new System.Drawing.Point(382, 106);
            this.txtAnio.Margin = new System.Windows.Forms.Padding(2);
            this.txtAnio.Name = "txtAnio";
            this.txtAnio.PlaceholderText = "2024";
            this.txtAnio.Size = new System.Drawing.Size(60, 28);
            this.txtAnio.TabIndex = 16;
            // 
            // lblStock
            // 
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStock.Location = new System.Drawing.Point(0, 0);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(0, 0);
            this.lblStock.TabIndex = 27;
            // 
            // txtStock
            // 
            this.txtStock.Location = new System.Drawing.Point(349, 8);
            this.txtStock.Name = "txtStock";
            this.txtStock.PlaceholderText = "Cantidad";
            this.txtStock.Size = new System.Drawing.Size(118, 28);
            this.txtStock.TabIndex = 18;
            // 
            // lblUbicacion
            // 
            this.lblUbicacion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUbicacion.Location = new System.Drawing.Point(602, 89);
            this.lblUbicacion.Margin = new System.Windows.Forms.Padding(2);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size = new System.Drawing.Size(75, 16);
            this.lblUbicacion.TabIndex = 19;
            this.lblUbicacion.Text = "Ubicación:";
            // 
            // txtUbicacion
            // 
            this.txtUbicacion.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtUbicacion.Location = new System.Drawing.Point(602, 106);
            this.txtUbicacion.Margin = new System.Windows.Forms.Padding(2);
            this.txtUbicacion.Name = "txtUbicacion";
            this.txtUbicacion.PlaceholderText = "Estante A-12";
            this.txtUbicacion.Size = new System.Drawing.Size(172, 28);
            this.txtUbicacion.TabIndex = 20;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.Location = new System.Drawing.Point(15, 146);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(2);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(136, 28);
            this.btnGuardar.TabIndex = 21;
            this.btnGuardar.Text = "💾 Guardar";
            this.btnGuardar.Type = AntdUI.TTypeMini.Primary;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnEditar.Location = new System.Drawing.Point(274, 146);
            this.btnEditar.Margin = new System.Windows.Forms.Padding(2);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(90, 28);
            this.btnEditar.TabIndex = 22;
            this.btnEditar.Text = "Editar";
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnEliminar.Location = new System.Drawing.Point(368, 146);
            this.btnEliminar.Margin = new System.Windows.Forms.Padding(2);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(90, 28);
            this.btnEliminar.TabIndex = 23;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Type = AntdUI.TTypeMini.Error;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLimpiar.Location = new System.Drawing.Point(462, 146);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(2);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(90, 28);
            this.btnLimpiar.TabIndex = 24;
            this.btnLimpiar.Text = "🧹 Limpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // txtBuscar
            // 
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBuscar.Location = new System.Drawing.Point(556, 146);
            this.txtBuscar.Margin = new System.Windows.Forms.Padding(2);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.PlaceholderText = "🔍 Buscar por título, autor, código o ISBN...";
            this.txtBuscar.Size = new System.Drawing.Size(218, 28);
            this.txtBuscar.TabIndex = 25;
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
            this.dataGridView1.Location = new System.Drawing.Point(15, 187);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(759, 309);
            this.dataGridView1.TabIndex = 26;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // FrmLibros
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(785, 512);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtUbicacion);
            this.Controls.Add(this.lblUbicacion);
            this.Controls.Add(this.txtStock);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.txtAnio);
            this.Controls.Add(this.lblAnio);
            this.Controls.Add(this.txtEditorial);
            this.Controls.Add(this.lblEditorial);
            this.Controls.Add(this.cmbCategoria);
            this.Controls.Add(this.lblCategoria);
            this.Controls.Add(this.txtIsbn);
            this.Controls.Add(this.lblIsbn);
            this.Controls.Add(this.txtAutor);
            this.Controls.Add(this.lblAutor);
            this.Controls.Add(this.txtTitulo);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.lblCodigo);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.lblTituloHeader);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmLibros";
            this.Text = "Gestión de Libros";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Label lblTituloHeader;
        private AntdUI.Label lblId;
        private AntdUI.Input txtId;
        private AntdUI.Label lblCodigo;
        private AntdUI.Input txtCodigo;
        private AntdUI.Label lblTitulo;
        private AntdUI.Input txtTitulo;
        private AntdUI.Label lblAutor;
        private AntdUI.Input txtAutor;
        private AntdUI.Label lblIsbn;
        private AntdUI.Input txtIsbn;
        private AntdUI.Label lblCategoria;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private AntdUI.Label lblEditorial;
        private AntdUI.Input txtEditorial;
        private AntdUI.Label lblAnio;
        private AntdUI.Input txtAnio;
        private AntdUI.Label lblStock;
        private AntdUI.Input txtStock;
        private AntdUI.Label lblUbicacion;
        private AntdUI.Input txtUbicacion;
        private AntdUI.Button btnGuardar;
        private AntdUI.Button btnEditar;
        private AntdUI.Button btnEliminar;
        private AntdUI.Button btnLimpiar;
        private AntdUI.Input txtBuscar;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}
