namespace Viwe
{
    partial class frmDashBoardAdmin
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnCompras = new Viwe.controles.MNButton();
            this.btnInventario = new Viwe.controles.MNButton();
            this.btnUsuarios = new Viwe.controles.MNButton();
            this.btnCloseSeccion = new Viwe.controles.MNButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelPrincipal = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.panel1.Controls.Add(this.btnCompras);
            this.panel1.Controls.Add(this.btnInventario);
            this.panel1.Controls.Add(this.btnUsuarios);
            this.panel1.Controls.Add(this.btnCloseSeccion);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 489);
            this.panel1.TabIndex = 0;
            // 
            // btnCompras
            // 
            this.btnCompras.BackColor = System.Drawing.Color.Gold;
            this.btnCompras.BorderColor = System.Drawing.Color.White;
            this.btnCompras.BorderRadius = 20;
            this.btnCompras.BorderSize = 0;
            this.btnCompras.FlatAppearance.BorderSize = 0;
            this.btnCompras.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompras.ForeColor = System.Drawing.Color.Green;
            this.btnCompras.Location = new System.Drawing.Point(27, 285);
            this.btnCompras.Name = "btnCompras";
            this.btnCompras.Size = new System.Drawing.Size(150, 40);
            this.btnCompras.TabIndex = 2;
            this.btnCompras.Text = "Compras";
            this.btnCompras.UseVisualStyleBackColor = false;
            this.btnCompras.Click += new System.EventHandler(this.btnCompras_Click);
            // 
            // btnInventario
            // 
            this.btnInventario.BackColor = System.Drawing.Color.Gold;
            this.btnInventario.BorderColor = System.Drawing.Color.White;
            this.btnInventario.BorderRadius = 20;
            this.btnInventario.BorderSize = 0;
            this.btnInventario.FlatAppearance.BorderSize = 0;
            this.btnInventario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventario.ForeColor = System.Drawing.Color.Green;
            this.btnInventario.Location = new System.Drawing.Point(27, 224);
            this.btnInventario.Name = "btnInventario";
            this.btnInventario.Size = new System.Drawing.Size(150, 40);
            this.btnInventario.TabIndex = 2;
            this.btnInventario.Text = "Inventario";
            this.btnInventario.UseVisualStyleBackColor = false;
            this.btnInventario.Click += new System.EventHandler(this.btnInventario_Click);
            // 
            // btnUsuarios
            // 
            this.btnUsuarios.BackColor = System.Drawing.Color.Gold;
            this.btnUsuarios.BorderColor = System.Drawing.Color.White;
            this.btnUsuarios.BorderRadius = 20;
            this.btnUsuarios.BorderSize = 0;
            this.btnUsuarios.FlatAppearance.BorderSize = 0;
            this.btnUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsuarios.ForeColor = System.Drawing.Color.Green;
            this.btnUsuarios.Location = new System.Drawing.Point(27, 168);
            this.btnUsuarios.Name = "btnUsuarios";
            this.btnUsuarios.Size = new System.Drawing.Size(150, 40);
            this.btnUsuarios.TabIndex = 2;
            this.btnUsuarios.Text = "Usuarios";
            this.btnUsuarios.UseVisualStyleBackColor = false;
            this.btnUsuarios.Click += new System.EventHandler(this.btnUsuarios_Click);
            // 
            // btnCloseSeccion
            // 
            this.btnCloseSeccion.BackColor = System.Drawing.Color.Tomato;
            this.btnCloseSeccion.BorderColor = System.Drawing.Color.White;
            this.btnCloseSeccion.BorderRadius = 0;
            this.btnCloseSeccion.BorderSize = 0;
            this.btnCloseSeccion.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnCloseSeccion.FlatAppearance.BorderSize = 0;
            this.btnCloseSeccion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseSeccion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnCloseSeccion.Image = global::Viwe.Properties.Resources.leave;
            this.btnCloseSeccion.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCloseSeccion.Location = new System.Drawing.Point(0, 443);
            this.btnCloseSeccion.Name = "btnCloseSeccion";
            this.btnCloseSeccion.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnCloseSeccion.Size = new System.Drawing.Size(200, 46);
            this.btnCloseSeccion.TabIndex = 1;
            this.btnCloseSeccion.Text = "cerrar seccion";
            this.btnCloseSeccion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCloseSeccion.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = global::Viwe.Properties.Resources.logoMenuMaster;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(200, 126);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panelPrincipal
            // 
            this.panelPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPrincipal.Location = new System.Drawing.Point(200, 0);
            this.panelPrincipal.Name = "panelPrincipal";
            this.panelPrincipal.Size = new System.Drawing.Size(816, 489);
            this.panelPrincipal.TabIndex = 1;
            // 
            // frmDashBoardAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1016, 489);
            this.Controls.Add(this.panelPrincipal);
            this.Controls.Add(this.panel1);
            this.Name = "frmDashBoardAdmin";
            this.Text = " ";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panelPrincipal;
        private controles.MNButton btnCompras;
        private controles.MNButton btnInventario;
        private controles.MNButton btnUsuarios;
        private controles.MNButton btnCloseSeccion;
    }
}