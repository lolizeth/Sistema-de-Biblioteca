namespace SistemaBiblioteca
{
    partial class FrmUsuarios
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
            this.lblTitulo = new AntdUI.Label();
            this.lblId = new AntdUI.Label();
            this.txtId = new AntdUI.Input();
            this.lblIdentidad = new AntdUI.Label();
            this.txtIdentidad = new AntdUI.Input();
            this.lblNombre = new AntdUI.Label();
            this.txtNombre = new AntdUI.Input();
            this.lblTelefono = new AntdUI.Label();
            this.txtTelefono = new AntdUI.Input();
            this.lblCorreo = new AntdUI.Label();
            this.txtCorreo = new AntdUI.Input();
            this.lblDireccion = new AntdUI.Label();
            this.txtDireccion = new AntdUI.Input();
            this.lblTipo = new AntdUI.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.lblEstado = new AntdUI.Label();
            this.swEstado = new AntdUI.Switch();
            this.btnGuardar = new AntdUI.Button();
            this.btnEditar = new AntdUI.Button();
            this.btnEliminar = new AntdUI.Button();
            this.btnLimpiar = new AntdUI.Button();
            this.txtBuscar = new AntdUI.Input();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.lblTitulo.Location = new System.Drawing.Point(15, 12);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(2);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(300, 24);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Gestión de Lectores / Usuarios";
            // 
            // lblId
            // 
            this.lblId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblId.Location = new System.Drawing.Point(15, 45);
            this.lblId.Margin = new System.Windows.Forms.Padding(2);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(60, 16);
            this.lblId.TabIndex = 1;
            this.lblId.Text = "ID:";
            // 
            // txtId
            // 
            this.txtId.Enabled = false;
            this.txtId.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtId.Location = new System.Drawing.Point(15, 61);
            this.txtId.Margin = new System.Windows.Forms.Padding(2);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(60, 28);
            this.txtId.TabIndex = 2;
            // 
            // lblIdentidad
            // 
            this.lblIdentidad.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIdentidad.Location = new System.Drawing.Point(86, 45);
            this.lblIdentidad.Margin = new System.Windows.Forms.Padding(2);
            this.lblIdentidad.Name = "lblIdentidad";
            this.lblIdentidad.Size = new System.Drawing.Size(98, 16);
            this.lblIdentidad.TabIndex = 3;
            this.lblIdentidad.Text = "N° Identidad:";
            // 
            // txtIdentidad
            // 
            this.txtIdentidad.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtIdentidad.Location = new System.Drawing.Point(86, 61);
            this.txtIdentidad.Margin = new System.Windows.Forms.Padding(2);
            this.txtIdentidad.Name = "txtIdentidad";
            this.txtIdentidad.PlaceholderText = "0801-2000-12345";
            this.txtIdentidad.Size = new System.Drawing.Size(155, 28);
            this.txtIdentidad.TabIndex = 4;
            // 
            // lblNombre
            // 
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNombre.Location = new System.Drawing.Point(245, 45);
            this.lblNombre.Margin = new System.Windows.Forms.Padding(2);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(105, 16);
            this.lblNombre.TabIndex = 5;
            this.lblNombre.Text = "Nombre Completo:";
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNombre.Location = new System.Drawing.Point(245, 61);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(2);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.PlaceholderText = "Nombre del Lector";
            this.txtNombre.Size = new System.Drawing.Size(225, 28);
            this.txtNombre.TabIndex = 6;
            // 
            // lblTelefono
            // 
            this.lblTelefono.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTelefono.Location = new System.Drawing.Point(475, 45);
            this.lblTelefono.Margin = new System.Windows.Forms.Padding(2);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(75, 16);
            this.lblTelefono.TabIndex = 7;
            this.lblTelefono.Text = "Teléfono:";
            // 
            // txtTelefono
            // 
            this.txtTelefono.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTelefono.Location = new System.Drawing.Point(475, 61);
            this.txtTelefono.Margin = new System.Windows.Forms.Padding(2);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.PlaceholderText = "9988-7766";
            this.txtTelefono.Size = new System.Drawing.Size(109, 28);
            this.txtTelefono.TabIndex = 8;
            // 
            // lblCorreo
            // 
            this.lblCorreo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCorreo.Location = new System.Drawing.Point(588, 45);
            this.lblCorreo.Margin = new System.Windows.Forms.Padding(2);
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.Size = new System.Drawing.Size(75, 16);
            this.lblCorreo.TabIndex = 9;
            this.lblCorreo.Text = "Correo:";
            // 
            // txtCorreo
            // 
            this.txtCorreo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCorreo.Location = new System.Drawing.Point(588, 61);
            this.txtCorreo.Margin = new System.Windows.Forms.Padding(2);
            this.txtCorreo.Name = "txtCorreo";
            this.txtCorreo.PlaceholderText = "correo@ejemplo.com";
            this.txtCorreo.Size = new System.Drawing.Size(187, 28);
            this.txtCorreo.TabIndex = 10;
            // 
            // lblDireccion
            // 
            this.lblDireccion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDireccion.Location = new System.Drawing.Point(15, 93);
            this.lblDireccion.Margin = new System.Windows.Forms.Padding(2);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.Size = new System.Drawing.Size(60, 16);
            this.lblDireccion.TabIndex = 11;
            this.lblDireccion.Text = "Dirección:";
            // 
            // txtDireccion
            // 
            this.txtDireccion.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDireccion.Location = new System.Drawing.Point(15, 110);
            this.txtDireccion.Margin = new System.Windows.Forms.Padding(2);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.PlaceholderText = "Dirección de residencia";
            this.txtDireccion.Size = new System.Drawing.Size(322, 64);
            this.txtDireccion.TabIndex = 12;
            // 
            // lblTipo
            // 
            this.lblTipo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTipo.Location = new System.Drawing.Point(349, 109);
            this.lblTipo.Margin = new System.Windows.Forms.Padding(2);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(82, 16);
            this.lblTipo.TabIndex = 13;
            this.lblTipo.Text = "Tipo Lector:";
            // 
            // cmbTipo
            // 
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Items.AddRange(new object[] {
            "Estudiante",
            "Docente",
            "Administrativo"});
            this.cmbTipo.Location = new System.Drawing.Point(349, 129);
            this.cmbTipo.Margin = new System.Windows.Forms.Padding(2);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(121, 25);
            this.cmbTipo.TabIndex = 14;
            // 
            // lblEstado
            // 
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEstado.Location = new System.Drawing.Point(490, 110);
            this.lblEstado.Margin = new System.Windows.Forms.Padding(2);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(45, 16);
            this.lblEstado.TabIndex = 15;
            this.lblEstado.Text = "Activo:";
            // 
            // swEstado
            // 
            this.swEstado.Checked = true;
            this.swEstado.CheckedText = "Sí";
            this.swEstado.Location = new System.Drawing.Point(490, 126);
            this.swEstado.Margin = new System.Windows.Forms.Padding(2);
            this.swEstado.Name = "swEstado";
            this.swEstado.Size = new System.Drawing.Size(60, 28);
            this.swEstado.TabIndex = 16;
            this.swEstado.Text = "Sí";
            this.swEstado.UnCheckedText = "No";
            // 
            // btnGuardar
            // 
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.Location = new System.Drawing.Point(614, 110);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(2);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(115, 28);
            this.btnGuardar.TabIndex = 17;
            this.btnGuardar.Text = "💾 Guardar";
            this.btnGuardar.Type = AntdUI.TTypeMini.Primary;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnEditar.Location = new System.Drawing.Point(245, 213);
            this.btnEditar.Margin = new System.Windows.Forms.Padding(2);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(90, 28);
            this.btnEditar.TabIndex = 18;
            this.btnEditar.Text = "Editar";
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnEliminar.Location = new System.Drawing.Point(349, 213);
            this.btnEliminar.Margin = new System.Windows.Forms.Padding(2);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(90, 28);
            this.btnEliminar.TabIndex = 19;
            this.btnEliminar.Text = "Desactivar";
            this.btnEliminar.Type = AntdUI.TTypeMini.Error;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLimpiar.Location = new System.Drawing.Point(454, 213);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(2);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(90, 28);
            this.btnLimpiar.TabIndex = 20;
            this.btnLimpiar.Text = "🧹 Limpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // txtBuscar
            // 
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBuscar.Location = new System.Drawing.Point(557, 213);
            this.txtBuscar.Margin = new System.Windows.Forms.Padding(2);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.PlaceholderText = "🔍 Buscar por nombre o identidad...";
            this.txtBuscar.Size = new System.Drawing.Size(218, 28);
            this.txtBuscar.TabIndex = 21;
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
            this.dataGridView1.Location = new System.Drawing.Point(15, 245);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(760, 305);
            this.dataGridView1.TabIndex = 22;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // FrmUsuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(786, 561);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.swEstado);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.cmbTipo);
            this.Controls.Add(this.lblTipo);
            this.Controls.Add(this.txtDireccion);
            this.Controls.Add(this.lblDireccion);
            this.Controls.Add(this.txtCorreo);
            this.Controls.Add(this.lblCorreo);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtIdentidad);
            this.Controls.Add(this.lblIdentidad);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.lblTitulo);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmUsuarios";
            this.Text = "Gestión de Usuarios";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Label lblTitulo;
        private AntdUI.Label lblId;
        private AntdUI.Input txtId;
        private AntdUI.Label lblIdentidad;
        private AntdUI.Input txtIdentidad;
        private AntdUI.Label lblNombre;
        private AntdUI.Input txtNombre;
        private AntdUI.Label lblTelefono;
        private AntdUI.Input txtTelefono;
        private AntdUI.Label lblCorreo;
        private AntdUI.Input txtCorreo;
        private AntdUI.Label lblDireccion;
        private AntdUI.Input txtDireccion;
        private AntdUI.Label lblTipo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private AntdUI.Label lblEstado;
        private AntdUI.Switch swEstado;
        private AntdUI.Button btnGuardar;
        private AntdUI.Button btnEditar;
        private AntdUI.Button btnEliminar;
        private AntdUI.Button btnLimpiar;
        private AntdUI.Input txtBuscar;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}
