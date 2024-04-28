namespace Presentacion
{
    partial class Frm_UsuariosAdmin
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
            this.card1 = new Presentacion.componentes.Card();
            this.lbEmail = new System.Windows.Forms.Label();
            this.lbNombre = new System.Windows.Forms.Label();
            this.txtBox2 = new Presentacion.componentes.TxtBox();
            this.txtBox1 = new Presentacion.componentes.TxtBox();
            this.boton1 = new Presentacion.componentes.Boton();
            this.DgvUsuarios = new System.Windows.Forms.DataGridView();
            this.card1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvUsuarios)).BeginInit();
            this.SuspendLayout();
            // 
            // card1
            // 
            this.card1.BackColor = System.Drawing.Color.White;
            this.card1.BackColorHex = null;
            this.card1.Controls.Add(this.lbEmail);
            this.card1.Controls.Add(this.lbNombre);
            this.card1.Controls.Add(this.txtBox2);
            this.card1.Controls.Add(this.txtBox1);
            this.card1.Controls.Add(this.boton1);
            this.card1.Controls.Add(this.DgvUsuarios);
            this.card1.Location = new System.Drawing.Point(12, 12);
            this.card1.Name = "card1";
            this.card1.Size = new System.Drawing.Size(560, 387);
            this.card1.TabIndex = 0;
            // 
            // lbEmail
            // 
            this.lbEmail.AutoSize = true;
            this.lbEmail.Location = new System.Drawing.Point(238, 15);
            this.lbEmail.Name = "lbEmail";
            this.lbEmail.Size = new System.Drawing.Size(32, 13);
            this.lbEmail.TabIndex = 3;
            this.lbEmail.Text = "Email";
            // 
            // lbNombre
            // 
            this.lbNombre.AutoSize = true;
            this.lbNombre.Location = new System.Drawing.Point(35, 12);
            this.lbNombre.Name = "lbNombre";
            this.lbNombre.Size = new System.Drawing.Size(44, 13);
            this.lbNombre.TabIndex = 3;
            this.lbNombre.Text = "Nombre";
            // 
            // txtBox2
            // 
            this.txtBox2.BackColorHex = null;
            this.txtBox2.ConerRadius = 10;
            this.txtBox2.Location = new System.Drawing.Point(241, 31);
            this.txtBox2.Name = "txtBox2";
            this.txtBox2.Size = new System.Drawing.Size(157, 20);
            this.txtBox2.TabIndex = 2;
            // 
            // txtBox1
            // 
            this.txtBox1.BackColorHex = null;
            this.txtBox1.ConerRadius = 10;
            this.txtBox1.Location = new System.Drawing.Point(35, 31);
            this.txtBox1.Name = "txtBox1";
            this.txtBox1.Size = new System.Drawing.Size(157, 20);
            this.txtBox1.TabIndex = 2;
            // 
            // boton1
            // 
            this.boton1.ConerRadius = 10;
            this.boton1.Location = new System.Drawing.Point(323, 57);
            this.boton1.Name = "boton1";
            this.boton1.Size = new System.Drawing.Size(75, 30);
            this.boton1.TabIndex = 1;
            this.boton1.Text = "Buscar";
            this.boton1.UseVisualStyleBackColor = true;
            // 
            // DgvUsuarios
            // 
            this.DgvUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvUsuarios.Location = new System.Drawing.Point(15, 111);
            this.DgvUsuarios.Name = "DgvUsuarios";
            this.DgvUsuarios.Size = new System.Drawing.Size(531, 174);
            this.DgvUsuarios.TabIndex = 0;
            // 
            // Frm_UsuariosAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(584, 411);
            this.Controls.Add(this.card1);
            this.Name = "Frm_UsuariosAdmin";
            this.Text = "Frm_UsuariosAdmin";
            this.Load += new System.EventHandler(this.Frm_UsuariosAdmin_Load);
            this.card1.ResumeLayout(false);
            this.card1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvUsuarios)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private componentes.Card card1;
        private System.Windows.Forms.DataGridView DgvUsuarios;
        private System.Windows.Forms.Label lbNombre;
        private componentes.TxtBox txtBox2;
        private componentes.TxtBox txtBox1;
        private componentes.Boton boton1;
        private System.Windows.Forms.Label lbEmail;
    }
}