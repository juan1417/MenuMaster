namespace Viwe
{
    partial class frmMesasMesero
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
            this.panelPrincipal = new Viwe.controles.MNCard();
            this.SuspendLayout();
            // 
            // panelPrincipal
            // 
            this.panelPrincipal.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelPrincipal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.panelPrincipal.BorderColor = System.Drawing.Color.White;
            this.panelPrincipal.BorderRadius = 40;
            this.panelPrincipal.BorderSize = 0;
            this.panelPrincipal.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.panelPrincipal.Location = new System.Drawing.Point(34, 34);
            this.panelPrincipal.Margin = new System.Windows.Forms.Padding(25);
            this.panelPrincipal.Name = "panelPrincipal";
            this.panelPrincipal.Padding = new System.Windows.Forms.Padding(10);
            this.panelPrincipal.Size = new System.Drawing.Size(732, 382);
            this.panelPrincipal.TabIndex = 1;
            // 
            // frmMesasMesero
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelPrincipal);
            this.Name = "frmMesasMesero";
            this.Text = "frmMesasMesero";
            this.ResumeLayout(false);

        }

        #endregion

        private controles.MNCard panelPrincipal;
    }
}