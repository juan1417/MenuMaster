namespace Viwe
{
    partial class FrmLogin
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelLogin = new System.Windows.Forms.Panel();
            this.CrdLogin = new Viwe.controles.MNCard();
            this.btnIngresar = new Viwe.controles.MNButton();
            this.txtPass = new Viwe.controles.MNTextBox();
            this.txtUser = new Viwe.controles.MNTextBox();
            this.lbPass = new System.Windows.Forms.Label();
            this.lbUsuario = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelLogin.SuspendLayout();
            this.CrdLogin.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(389, 450);
            this.panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::Viwe.Properties.Resources.logoMenuMaster;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(389, 450);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panelLogin
            // 
            this.panelLogin.Controls.Add(this.CrdLogin);
            this.panelLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLogin.Location = new System.Drawing.Point(389, 0);
            this.panelLogin.Name = "panelLogin";
            this.panelLogin.Size = new System.Drawing.Size(411, 450);
            this.panelLogin.TabIndex = 1;
            // 
            // CrdLogin
            // 
            this.CrdLogin.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.CrdLogin.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.CrdLogin.BorderColor = System.Drawing.Color.White;
            this.CrdLogin.BorderRadius = 15;
            this.CrdLogin.BorderSize = 0;
            this.CrdLogin.Controls.Add(this.btnIngresar);
            this.CrdLogin.Controls.Add(this.txtPass);
            this.CrdLogin.Controls.Add(this.txtUser);
            this.CrdLogin.Controls.Add(this.lbPass);
            this.CrdLogin.Controls.Add(this.lbUsuario);
            this.CrdLogin.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.CrdLogin.Location = new System.Drawing.Point(20, 39);
            this.CrdLogin.Name = "CrdLogin";
            this.CrdLogin.Size = new System.Drawing.Size(364, 350);
            this.CrdLogin.TabIndex = 0;
            // 
            // btnIngresar
            // 
            this.btnIngresar.BackColor = System.Drawing.Color.Blue;
            this.btnIngresar.BorderColor = System.Drawing.Color.White;
            this.btnIngresar.BorderRadius = 40;
            this.btnIngresar.BorderSize = 0;
            this.btnIngresar.FlatAppearance.BorderSize = 0;
            this.btnIngresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIngresar.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.btnIngresar.Location = new System.Drawing.Point(144, 254);
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Size = new System.Drawing.Size(150, 40);
            this.btnIngresar.TabIndex = 2;
            this.btnIngresar.Text = "ingresar";
            this.btnIngresar.UseVisualStyleBackColor = false;
            this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);
            // 
            // txtPass
            // 
            this.txtPass.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtPass.BorderColor = System.Drawing.Color.Transparent;
            this.txtPass.BorderFocusColor = System.Drawing.Color.HotPink;
            this.txtPass.BorderRadius = 10;
            this.txtPass.BorderSize = 2;
            this.txtPass.Location = new System.Drawing.Point(45, 190);
            this.txtPass.Multiline = true;
            this.txtPass.Name = "txtPass";
            this.txtPass.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtPass.PassChar = '*';
            this.txtPass.PasswordChar = false;
            this.txtPass.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtPass.PlaceholderText = "";
            this.txtPass.Size = new System.Drawing.Size(249, 36);
            this.txtPass.TabIndex = 2;
            this.txtPass.Texts = "";
            this.txtPass.UnderlinedStyle = false;
            // 
            // txtUser
            // 
            this.txtUser.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtUser.BorderColor = System.Drawing.Color.Transparent;
            this.txtUser.BorderFocusColor = System.Drawing.Color.HotPink;
            this.txtUser.BorderRadius = 10;
            this.txtUser.BorderSize = 2;
            this.txtUser.Location = new System.Drawing.Point(45, 110);
            this.txtUser.Multiline = true;
            this.txtUser.Name = "txtUser";
            this.txtUser.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtUser.PassChar = '\0';
            this.txtUser.PasswordChar = true;
            this.txtUser.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtUser.PlaceholderText = "";
            this.txtUser.Size = new System.Drawing.Size(249, 36);
            this.txtUser.TabIndex = 1;
            this.txtUser.Texts = "";
            this.txtUser.UnderlinedStyle = false;
            // 
            // lbPass
            // 
            this.lbPass.AutoSize = true;
            this.lbPass.BackColor = System.Drawing.Color.Transparent;
            this.lbPass.Location = new System.Drawing.Point(42, 163);
            this.lbPass.Name = "lbPass";
            this.lbPass.Size = new System.Drawing.Size(60, 13);
            this.lbPass.TabIndex = 0;
            this.lbPass.Text = "contraseña";
            // 
            // lbUsuario
            // 
            this.lbUsuario.AutoSize = true;
            this.lbUsuario.BackColor = System.Drawing.Color.Transparent;
            this.lbUsuario.Location = new System.Drawing.Point(42, 83);
            this.lbUsuario.Name = "lbUsuario";
            this.lbUsuario.Size = new System.Drawing.Size(41, 13);
            this.lbUsuario.TabIndex = 0;
            this.lbUsuario.Text = "usuario";
            // 
            // FrmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelLogin);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "FrmLogin";
            this.Text = "Login";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelLogin.ResumeLayout(false);
            this.CrdLogin.ResumeLayout(false);
            this.CrdLogin.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panelLogin;
        private controles.MNCard CrdLogin;
        private System.Windows.Forms.Label lbUsuario;
        private controles.MNTextBox txtUser;
        private controles.MNTextBox txtPass;
        private System.Windows.Forms.Label lbPass;
        private controles.MNButton btnIngresar;
    }
}

