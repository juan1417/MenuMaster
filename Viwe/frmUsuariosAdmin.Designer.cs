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
            this.txtNombre = new Viwe.controles.MNTextBox();
            this.btnRealizar = new Viwe.controles.MNButton();
            this.btnEntregar = new Viwe.controles.MNButton();
            this.dgvInventario = new System.Windows.Forms.DataGridView();
            this.mnButton1 = new Viwe.controles.MNButton();
            this.mnTextBox1 = new Viwe.controles.MNTextBox();
            this.mnTextBox2 = new Viwe.controles.MNTextBox();
            this.mnTextBox3 = new Viwe.controles.MNTextBox();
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
            this.mnCard1.Controls.Add(this.mnButton1);
            this.mnCard1.Controls.Add(this.btnRealizar);
            this.mnCard1.Controls.Add(this.btnEntregar);
            this.mnCard1.Controls.Add(this.dgvInventario);
            this.mnCard1.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.mnCard1.Location = new System.Drawing.Point(34, 34);
            this.mnCard1.Margin = new System.Windows.Forms.Padding(25);
            this.mnCard1.Name = "mnCard1";
            this.mnCard1.Padding = new System.Windows.Forms.Padding(10);
            this.mnCard1.Size = new System.Drawing.Size(732, 382);
            this.mnCard1.TabIndex = 2;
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
            // btnRealizar
            // 
            this.btnRealizar.BackColor = System.Drawing.Color.Gold;
            this.btnRealizar.BorderColor = System.Drawing.Color.White;
            this.btnRealizar.BorderRadius = 40;
            this.btnRealizar.BorderSize = 0;
            this.btnRealizar.FlatAppearance.BorderSize = 0;
            this.btnRealizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRealizar.ForeColor = System.Drawing.Color.Green;
            this.btnRealizar.Location = new System.Drawing.Point(385, 169);
            this.btnRealizar.Name = "btnRealizar";
            this.btnRealizar.Size = new System.Drawing.Size(127, 56);
            this.btnRealizar.TabIndex = 1;
            this.btnRealizar.Text = "Buscar";
            this.btnRealizar.UseVisualStyleBackColor = false;
            // 
            // btnEntregar
            // 
            this.btnEntregar.BackColor = System.Drawing.Color.Gold;
            this.btnEntregar.BorderColor = System.Drawing.Color.White;
            this.btnEntregar.BorderRadius = 40;
            this.btnEntregar.BorderSize = 0;
            this.btnEntregar.FlatAppearance.BorderSize = 0;
            this.btnEntregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEntregar.ForeColor = System.Drawing.Color.Green;
            this.btnEntregar.Location = new System.Drawing.Point(22, 169);
            this.btnEntregar.Name = "btnEntregar";
            this.btnEntregar.Size = new System.Drawing.Size(122, 56);
            this.btnEntregar.TabIndex = 1;
            this.btnEntregar.Text = "editar";
            this.btnEntregar.UseVisualStyleBackColor = false;
            // 
            // dgvInventario
            // 
            this.dgvInventario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventario.Location = new System.Drawing.Point(13, 13);
            this.dgvInventario.Name = "dgvInventario";
            this.dgvInventario.Size = new System.Drawing.Size(706, 150);
            this.dgvInventario.TabIndex = 0;
            this.dgvInventario.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInventario_CellContentClick);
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
            this.mnButton1.Location = new System.Drawing.Point(204, 169);
            this.mnButton1.Name = "mnButton1";
            this.mnButton1.Size = new System.Drawing.Size(127, 56);
            this.mnButton1.TabIndex = 1;
            this.mnButton1.Text = "Borrar";
            this.mnButton1.UseVisualStyleBackColor = false;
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
        private controles.MNButton btnRealizar;
        private controles.MNButton btnEntregar;
        private System.Windows.Forms.DataGridView dgvInventario;
        private controles.MNTextBox mnTextBox2;
        private controles.MNTextBox mnTextBox1;
        private controles.MNButton mnButton1;
        private controles.MNTextBox mnTextBox3;
    }
}