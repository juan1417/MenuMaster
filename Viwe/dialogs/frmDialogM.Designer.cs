namespace Viwe.dialogs
{
    partial class frmDialog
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
            this.imgM = new System.Windows.Forms.PictureBox();
            this.txtDescipcion = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCerrar = new Viwe.controles.MNButton();
            this.btnComprar = new Viwe.controles.MNButton();
            this.lbPrecio = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.imgM)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // imgM
            // 
            this.imgM.Dock = System.Windows.Forms.DockStyle.Top;
            this.imgM.Image = global::Viwe.Properties.Resources.logoMenuMaster;
            this.imgM.Location = new System.Drawing.Point(0, 0);
            this.imgM.Name = "imgM";
            this.imgM.Size = new System.Drawing.Size(800, 192);
            this.imgM.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imgM.TabIndex = 0;
            this.imgM.TabStop = false;
            // 
            // txtDescipcion
            // 
            this.txtDescipcion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDescipcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescipcion.Location = new System.Drawing.Point(0, 192);
            this.txtDescipcion.Name = "txtDescipcion";
            this.txtDescipcion.Size = new System.Drawing.Size(800, 258);
            this.txtDescipcion.TabIndex = 1;
            this.txtDescipcion.Text = "label1";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.btnCerrar);
            this.flowLayoutPanel1.Controls.Add(this.btnComprar);
            this.flowLayoutPanel1.Controls.Add(this.lbPrecio);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 369);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(800, 81);
            this.flowLayoutPanel1.TabIndex = 2;
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnCerrar.BorderColor = System.Drawing.Color.White;
            this.btnCerrar.BorderRadius = 40;
            this.btnCerrar.BorderSize = 0;
            this.btnCerrar.FlatAppearance.BorderSize = 0;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.btnCerrar.Location = new System.Drawing.Point(647, 3);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(150, 55);
            this.btnCerrar.TabIndex = 0;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnComprar
            // 
            this.btnComprar.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnComprar.BorderColor = System.Drawing.Color.White;
            this.btnComprar.BorderRadius = 40;
            this.btnComprar.BorderSize = 0;
            this.btnComprar.FlatAppearance.BorderSize = 0;
            this.btnComprar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComprar.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.btnComprar.Location = new System.Drawing.Point(491, 3);
            this.btnComprar.Name = "btnComprar";
            this.btnComprar.Size = new System.Drawing.Size(150, 55);
            this.btnComprar.TabIndex = 0;
            this.btnComprar.Text = "Comprar";
            this.btnComprar.UseVisualStyleBackColor = false;
            // 
            // lbPrecio
            // 
            this.lbPrecio.AutoSize = true;
            this.lbPrecio.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPrecio.Location = new System.Drawing.Point(371, 0);
            this.lbPrecio.Name = "lbPrecio";
            this.lbPrecio.Size = new System.Drawing.Size(114, 31);
            this.lbPrecio.TabIndex = 1;
            this.lbPrecio.Text = "Precio: ";
            this.lbPrecio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.txtDescipcion);
            this.Controls.Add(this.imgM);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmDialog";
            this.Text = "Mas informacion";
            ((System.ComponentModel.ISupportInitialize)(this.imgM)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private controles.MNButton btnCerrar;
        private controles.MNButton btnComprar;
        public System.Windows.Forms.PictureBox imgM;
        public System.Windows.Forms.Label txtDescipcion;
        public System.Windows.Forms.Label lbPrecio;
    }
}