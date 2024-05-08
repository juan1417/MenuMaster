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
            this.mnCard2 = new Viwe.controles.MNCard();
            this.lbFactura = new System.Windows.Forms.Label();
            this.vScrollBar1 = new System.Windows.Forms.VScrollBar();
            this.mnCard1.SuspendLayout();
            this.mnCard2.SuspendLayout();
            this.SuspendLayout();
            // 
            // printDialog1
            // 
            this.printDialog1.AllowCurrentPage = true;
            this.printDialog1.UseEXDialog = true;
            // 
            // mnCard1
            // 
            this.mnCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.mnCard1.BorderColor = System.Drawing.Color.White;
            this.mnCard1.BorderRadius = 40;
            this.mnCard1.BorderSize = 0;
            this.mnCard1.Controls.Add(this.btnImprimir);
            this.mnCard1.Controls.Add(this.mnCard2);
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
            this.btnImprimir.BackColor = System.Drawing.Color.Gold;
            this.btnImprimir.BorderColor = System.Drawing.Color.White;
            this.btnImprimir.BorderRadius = 25;
            this.btnImprimir.BorderSize = 0;
            this.btnImprimir.FlatAppearance.BorderSize = 0;
            this.btnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimir.ForeColor = System.Drawing.Color.Green;
            this.btnImprimir.Location = new System.Drawing.Point(595, 329);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(103, 40);
            this.btnImprimir.TabIndex = 1;
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.UseVisualStyleBackColor = false;
            // 
            // mnCard2
            // 
            this.mnCard2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.mnCard2.BorderColor = System.Drawing.Color.White;
            this.mnCard2.BorderRadius = 0;
            this.mnCard2.BorderSize = 0;
            this.mnCard2.Controls.Add(this.lbFactura);
            this.mnCard2.Controls.Add(this.vScrollBar1);
            this.mnCard2.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.mnCard2.Location = new System.Drawing.Point(13, 13);
            this.mnCard2.Name = "mnCard2";
            this.mnCard2.Size = new System.Drawing.Size(706, 309);
            this.mnCard2.TabIndex = 0;
            // 
            // lbFactura
            // 
            this.lbFactura.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbFactura.Location = new System.Drawing.Point(0, 0);
            this.lbFactura.Name = "lbFactura";
            this.lbFactura.Padding = new System.Windows.Forms.Padding(10);
            this.lbFactura.Size = new System.Drawing.Size(706, 309);
            this.lbFactura.TabIndex = 1;
            this.lbFactura.Text = "label1";
            // 
            // vScrollBar1
            // 
            this.vScrollBar1.Location = new System.Drawing.Point(686, 0);
            this.vScrollBar1.Name = "vScrollBar1";
            this.vScrollBar1.Size = new System.Drawing.Size(20, 319);
            this.vScrollBar1.TabIndex = 0;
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
            this.mnCard2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private controles.MNCard mnCard1;
        private controles.MNCard mnCard2;
        private System.Windows.Forms.VScrollBar vScrollBar1;
        private System.Windows.Forms.Label lbFactura;
        private controles.MNButton btnImprimir;
        private System.Windows.Forms.PrintDialog printDialog1;
    }
}