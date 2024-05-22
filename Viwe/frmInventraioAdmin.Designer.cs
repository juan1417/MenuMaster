namespace Viwe
{
    partial class frmInventraioAdmin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.mnCard1 = new Viwe.controles.MNCard();
            this.txtCantidad = new Viwe.controles.MNTextBox();
            this.txtDescripcion = new Viwe.controles.MNTextBox();
            this.txtNombre = new Viwe.controles.MNTextBox();
            this.btnBuscar = new Viwe.controles.MNButton();
            this.mnButton1 = new Viwe.controles.MNButton();
            this.btnEditar = new Viwe.controles.MNButton();
            this.dgvInventario = new System.Windows.Forms.DataGridView();
            this.Editar = new System.Windows.Forms.DataGridViewImageColumn();
            this.mnCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventario)).BeginInit();
            this.SuspendLayout();
            // 
            // mnCard1
            // 
            this.mnCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.mnCard1.BorderColor = System.Drawing.Color.White;
            this.mnCard1.BorderRadius = 40;
            this.mnCard1.BorderSize = 0;
            this.mnCard1.Controls.Add(this.txtCantidad);
            this.mnCard1.Controls.Add(this.txtDescripcion);
            this.mnCard1.Controls.Add(this.txtNombre);
            this.mnCard1.Controls.Add(this.btnBuscar);
            this.mnCard1.Controls.Add(this.mnButton1);
            this.mnCard1.Controls.Add(this.btnEditar);
            this.mnCard1.Controls.Add(this.dgvInventario);
            this.mnCard1.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.mnCard1.Location = new System.Drawing.Point(34, 34);
            this.mnCard1.Margin = new System.Windows.Forms.Padding(25);
            this.mnCard1.Name = "mnCard1";
            this.mnCard1.Padding = new System.Windows.Forms.Padding(10);
            this.mnCard1.Size = new System.Drawing.Size(732, 382);
            this.mnCard1.TabIndex = 1;
            // 
            // txtCantidad
            // 
            this.txtCantidad.BackColor = System.Drawing.Color.Gold;
            this.txtCantidad.BorderColor = System.Drawing.Color.Transparent;
            this.txtCantidad.BorderFocusColor = System.Drawing.Color.HotPink;
            this.txtCantidad.BorderRadius = 15;
            this.txtCantidad.BorderSize = 2;
            this.txtCantidad.Location = new System.Drawing.Point(13, 327);
            this.txtCantidad.Multiline = true;
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtCantidad.PassChar = '\0';
            this.txtCantidad.PasswordChar = false;
            this.txtCantidad.PlaceholderColor = System.Drawing.Color.White;
            this.txtCantidad.PlaceholderText = "Cantidad";
            this.txtCantidad.Size = new System.Drawing.Size(236, 42);
            this.txtCantidad.TabIndex = 2;
            this.txtCantidad.Texts = "";
            this.txtCantidad.UnderlinedStyle = false;
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.BackColor = System.Drawing.Color.Gold;
            this.txtDescripcion.BorderColor = System.Drawing.Color.Transparent;
            this.txtDescripcion.BorderFocusColor = System.Drawing.Color.HotPink;
            this.txtDescripcion.BorderRadius = 15;
            this.txtDescripcion.BorderSize = 2;
            this.txtDescripcion.Location = new System.Drawing.Point(377, 261);
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Padding = new System.Windows.Forms.Padding(15, 8, 10, 7);
            this.txtDescripcion.PassChar = '\0';
            this.txtDescripcion.PasswordChar = false;
            this.txtDescripcion.PlaceholderColor = System.Drawing.Color.White;
            this.txtDescripcion.PlaceholderText = "Descripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(243, 108);
            this.txtDescripcion.TabIndex = 2;
            this.txtDescripcion.Texts = "";
            this.txtDescripcion.UnderlinedStyle = false;
            // 
            // txtNombre
            // 
            this.txtNombre.BackColor = System.Drawing.Color.Gold;
            this.txtNombre.BorderColor = System.Drawing.Color.Transparent;
            this.txtNombre.BorderFocusColor = System.Drawing.Color.HotPink;
            this.txtNombre.BorderRadius = 15;
            this.txtNombre.BorderSize = 2;
            this.txtNombre.Location = new System.Drawing.Point(13, 271);
            this.txtNombre.Multiline = true;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtNombre.PassChar = '\0';
            this.txtNombre.PasswordChar = false;
            this.txtNombre.PlaceholderColor = System.Drawing.Color.White;
            this.txtNombre.PlaceholderText = "Nombre";
            this.txtNombre.Size = new System.Drawing.Size(236, 41);
            this.txtNombre.TabIndex = 2;
            this.txtNombre.Texts = "";
            this.txtNombre.UnderlinedStyle = false;
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.Gold;
            this.btnBuscar.BorderColor = System.Drawing.Color.White;
            this.btnBuscar.BorderRadius = 40;
            this.btnBuscar.BorderSize = 0;
            this.btnBuscar.FlatAppearance.BorderSize = 0;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.ForeColor = System.Drawing.Color.Green;
            this.btnBuscar.Location = new System.Drawing.Point(426, 199);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(127, 56);
            this.btnBuscar.TabIndex = 1;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            // 
            // mnButton1
            // 
            this.mnButton1.BackColor = System.Drawing.Color.Gold;
            this.mnButton1.BorderColor = System.Drawing.Color.White;
            this.mnButton1.BorderRadius = 40;
            this.mnButton1.BorderSize = 0;
            this.mnButton1.FlatAppearance.BorderSize = 0;
            this.mnButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.mnButton1.ForeColor = System.Drawing.Color.Green;
            this.mnButton1.Location = new System.Drawing.Point(272, 199);
            this.mnButton1.Name = "mnButton1";
            this.mnButton1.Size = new System.Drawing.Size(122, 56);
            this.mnButton1.TabIndex = 1;
            this.mnButton1.Text = "Borrar";
            this.mnButton1.UseVisualStyleBackColor = false;
            this.mnButton1.Click += new System.EventHandler(this.mnButton1_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.BackColor = System.Drawing.Color.Gold;
            this.btnEditar.BorderColor = System.Drawing.Color.White;
            this.btnEditar.BorderRadius = 40;
            this.btnEditar.BorderSize = 0;
            this.btnEditar.FlatAppearance.BorderSize = 0;
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.ForeColor = System.Drawing.Color.Green;
            this.btnEditar.Location = new System.Drawing.Point(127, 199);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(122, 56);
            this.btnEditar.TabIndex = 1;
            this.btnEditar.Text = "editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // dgvInventario
            // 
            this.dgvInventario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventario.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Editar});
            this.dgvInventario.Location = new System.Drawing.Point(13, 43);
            this.dgvInventario.Name = "dgvInventario";
            this.dgvInventario.Size = new System.Drawing.Size(706, 150);
            this.dgvInventario.TabIndex = 0;
            this.dgvInventario.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInventario_CellContentClick);
            // 
            // Editar
            // 
            this.Editar.HeaderText = "Editar";
            this.Editar.Name = "Editar";
            // 
            // frmInventraioAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.mnCard1);
            this.Name = "frmInventraioAdmin";
            this.Text = "frmInventraioAdmin";
            this.Load += new System.EventHandler(this.frmInventraioAdmin_Load);
            this.mnCard1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventario)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private controles.MNCard mnCard1;
        private controles.MNTextBox txtCantidad;
        private controles.MNTextBox txtDescripcion;
        private controles.MNTextBox txtNombre;
        private controles.MNButton btnBuscar;
        private controles.MNButton btnEditar;
        private System.Windows.Forms.DataGridView dgvInventario;
        private controles.MNButton mnButton1;
        private System.Windows.Forms.DataGridViewImageColumn Editar;
    }
}