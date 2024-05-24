namespace Viwe
{
    partial class frmFacturaMesero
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
            this.printDialog1 = new System.Windows.Forms.PrintDialog();
            this.mnCard1 = new Viwe.controles.MNCard();
            this.btnImprimir = new Viwe.controles.MNButton();
            this.mnCard1.SuspendLayout();
            this.SuspendLayout();
            // 
            // printDialog1
            // 
            this.printDialog1.AllowCurrentPage = true;
            this.printDialog1.UseEXDialog = true;
            // 
            // mnCard1
            // 
            this.mnCard1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mnCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.mnCard1.BorderColor = System.Drawing.Color.White;
            this.mnCard1.BorderRadius = 40;
            this.mnCard1.BorderSize = 0;
            this.mnCard1.Controls.Add(this.btnImprimir);
            this.mnCard1.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.mnCard1.Location = new System.Drawing.Point(34, 34);
            this.mnCard1.Margin = new System.Windows.Forms.Padding(25);
            this.mnCard1.Name = "mnCard1";
            this.mnCard1.Padding = new System.Windows.Forms.Padding(10);
            this.mnCard1.Size = new System.Drawing.Size(732, 382);
            this.mnCard1.TabIndex = 1;
            // 
            // btnImprimir
            // 
            this.btnImprimir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnImprimir.BackColor = System.Drawing.Color.Gold;
            this.btnImprimir.BorderColor = System.Drawing.Color.White;
            this.btnImprimir.BorderRadius = 25;
            this.btnImprimir.BorderSize = 0;
            this.btnImprimir.FlatAppearance.BorderSize = 0;
            this.btnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimir.ForeColor = System.Drawing.Color.Green;
            this.btnImprimir.Location = new System.Drawing.Point(616, 329);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(103, 40);
            this.btnImprimir.TabIndex = 1;
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.UseVisualStyleBackColor = false;
            // 
            // frmFacturaMesero
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.mnCard1);
            this.Name = "frmFacturaMesero";
            this.Text = "frmFacturaMesero";
            this.mnCard1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private controles.MNCard mnCard1;
        private controles.MNButton btnImprimir;
        private System.Windows.Forms.PrintDialog printDialog1;
    }
}