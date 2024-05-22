namespace Viwe
{
    partial class frmUsuariosAdmin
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
            this.mnTextBox2 = new Viwe.controles.MNTextBox();
            this.mnTextBox3 = new Viwe.controles.MNTextBox();
            this.mnTextBox1 = new Viwe.controles.MNTextBox();
            this.txtNombre = new Viwe.controles.MNTextBox();
            this.btnBorrar = new Viwe.controles.MNButton();
            this.btnBuscar = new Viwe.controles.MNButton();
            this.btnEditar = new Viwe.controles.MNButton();
            this.dgvInventario = new System.Windows.Forms.DataGridView();
            this.Editar = new System.Windows.Forms.DataGridViewImageColumn();
            this.btnAgregar = new Viwe.controles.MNButton();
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
            this.mnCard1.Controls.Add(this.mnTextBox2);
            this.mnCard1.Controls.Add(this.mnTextBox3);
            this.mnCard1.Controls.Add(this.mnTextBox1);
            this.mnCard1.Controls.Add(this.txtNombre);
            this.mnCard1.Controls.Add(this.btnBorrar);
            this.mnCard1.Controls.Add(this.btnAgregar);
            this.mnCard1.Controls.Add(this.btnBuscar);
            this.mnCard1.Controls.Add(this.btnEditar);
            this.mnCard1.Controls.Add(this.dgvInventario);
            this.mnCard1.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.mnCard1.Location = new System.Drawing.Point(34, 34);
            this.mnCard1.Margin = new System.Windows.Forms.Padding(25);
            this.mnCard1.Name = "mnCard1";
            this.mnCard1.Padding = new System.Windows.Forms.Padding(10);
            this.mnCard1.Size = new System.Drawing.Size(732, 382);
            this.mnCard1.TabIndex = 2;
            // 
            // mnTextBox2
            // 
            this.mnTextBox2.BackColor = System.Drawing.Color.Gold;
            this.mnTextBox2.BorderColor = System.Drawing.Color.Transparent;
            this.mnTextBox2.BorderFocusColor = System.Drawing.Color.HotPink;
            this.mnTextBox2.BorderRadius = 15;
            this.mnTextBox2.BorderSize = 2;
            this.mnTextBox2.Location = new System.Drawing.Point(324, 305);
            this.mnTextBox2.Multiline = true;
            this.mnTextBox2.Name = "mnTextBox2";
            this.mnTextBox2.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.mnTextBox2.PassChar = '\0';
            this.mnTextBox2.PasswordChar = false;
            this.mnTextBox2.PlaceholderColor = System.Drawing.Color.White;
            this.mnTextBox2.PlaceholderText = "Contraseña";
            this.mnTextBox2.Size = new System.Drawing.Size(236, 41);
            this.mnTextBox2.TabIndex = 2;
            this.mnTextBox2.Texts = "";
            this.mnTextBox2.UnderlinedStyle = false;
            // 
            // mnTextBox3
            // 
            this.mnTextBox3.BackColor = System.Drawing.Color.Gold;
            this.mnTextBox3.BorderColor = System.Drawing.Color.Transparent;
            this.mnTextBox3.BorderFocusColor = System.Drawing.Color.HotPink;
            this.mnTextBox3.BorderRadius = 15;
            this.mnTextBox3.BorderSize = 2;
            this.mnTextBox3.Location = new System.Drawing.Point(22, 305);
            this.mnTextBox3.Multiline = true;
            this.mnTextBox3.Name = "mnTextBox3";
            this.mnTextBox3.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.mnTextBox3.PassChar = '\0';
            this.mnTextBox3.PasswordChar = false;
            this.mnTextBox3.PlaceholderColor = System.Drawing.Color.White;
            this.mnTextBox3.PlaceholderText = "Rol";
            this.mnTextBox3.Size = new System.Drawing.Size(236, 41);
            this.mnTextBox3.TabIndex = 2;
            this.mnTextBox3.Texts = "";
            this.mnTextBox3.UnderlinedStyle = false;
            // 
            // mnTextBox1
            // 
            this.mnTextBox1.BackColor = System.Drawing.Color.Gold;
            this.mnTextBox1.BorderColor = System.Drawing.Color.Transparent;
            this.mnTextBox1.BorderFocusColor = System.Drawing.Color.HotPink;
            this.mnTextBox1.BorderRadius = 15;
            this.mnTextBox1.BorderSize = 2;
            this.mnTextBox1.Location = new System.Drawing.Point(324, 242);
            this.mnTextBox1.Multiline = true;
            this.mnTextBox1.Name = "mnTextBox1";
            this.mnTextBox1.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.mnTextBox1.PassChar = '\0';
            this.mnTextBox1.PasswordChar = false;
            this.mnTextBox1.PlaceholderColor = System.Drawing.Color.White;
            this.mnTextBox1.PlaceholderText = "Usuario";
            this.mnTextBox1.Size = new System.Drawing.Size(236, 41);
            this.mnTextBox1.TabIndex = 2;
            this.mnTextBox1.Texts = "";
            this.mnTextBox1.UnderlinedStyle = false;
            // 
            // txtNombre
            // 
            this.txtNombre.BackColor = System.Drawing.Color.Gold;
            this.txtNombre.BorderColor = System.Drawing.Color.Transparent;
            this.txtNombre.BorderFocusColor = System.Drawing.Color.HotPink;
            this.txtNombre.BorderRadius = 15;
            this.txtNombre.BorderSize = 2;
            this.txtNombre.Location = new System.Drawing.Point(22, 242);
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
            // btnBorrar
            // 
            this.btnBorrar.BackColor = System.Drawing.Color.Gold;
            this.btnBorrar.BorderColor = System.Drawing.Color.White;
            this.btnBorrar.BorderRadius = 40;
            this.btnBorrar.BorderSize = 0;
            this.btnBorrar.FlatAppearance.BorderSize = 0;
            this.btnBorrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrar.ForeColor = System.Drawing.Color.Green;
            this.btnBorrar.Location = new System.Drawing.Point(204, 169);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(127, 56);
            this.btnBorrar.TabIndex = 1;
            this.btnBorrar.Text = "Borrar";
            this.btnBorrar.UseVisualStyleBackColor = false;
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
            this.btnBuscar.Location = new System.Drawing.Point(385, 169);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(127, 56);
            this.btnBuscar.TabIndex = 1;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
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
            this.btnEditar.Location = new System.Drawing.Point(22, 169);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(122, 56);
            this.btnEditar.TabIndex = 1;
            this.btnEditar.Text = "editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            // 
            // dgvInventario
            // 
            this.dgvInventario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventario.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Editar});
            this.dgvInventario.Location = new System.Drawing.Point(13, 13);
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
            // btnAgregar
            // 
            this.btnAgregar.BackColor = System.Drawing.Color.Gold;
            this.btnAgregar.BorderColor = System.Drawing.Color.White;
            this.btnAgregar.BorderRadius = 40;
            this.btnAgregar.BorderSize = 0;
            this.btnAgregar.FlatAppearance.BorderSize = 0;
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.ForeColor = System.Drawing.Color.Green;
            this.btnAgregar.Location = new System.Drawing.Point(550, 169);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(127, 56);
            this.btnAgregar.TabIndex = 1;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = false;
            // 
            // frmUsuariosAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.mnCard1);
            this.Name = "frmUsuariosAdmin";
            this.Text = "frmUsuariosAdmin";
            this.mnCard1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventario)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private controles.MNCard mnCard1;
        private controles.MNTextBox txtNombre;
        private controles.MNButton btnBuscar;
        private controles.MNButton btnEditar;
        private System.Windows.Forms.DataGridView dgvInventario;
        private controles.MNTextBox mnTextBox2;
        private controles.MNTextBox mnTextBox1;
        private controles.MNButton btnBorrar;
        private controles.MNTextBox mnTextBox3;
        private System.Windows.Forms.DataGridViewImageColumn Editar;
        private controles.MNButton btnAgregar;
    }
}