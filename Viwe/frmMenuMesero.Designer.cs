namespace Viwe
{
    partial class frmMenuMesero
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
            this.TabControlM = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.cardComida = new Viwe.controles.MNCard();
            this.flpComida = new System.Windows.Forms.FlowLayoutPanel();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.mnCard3 = new Viwe.controles.MNCard();
            this.flp = new System.Windows.Forms.FlowLayoutPanel();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.mnCard4 = new Viwe.controles.MNCard();
            this.mnCard1.SuspendLayout();
            this.TabControlM.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.cardComida.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.mnCard3.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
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
            this.mnCard1.Controls.Add(this.TabControlM);
            this.mnCard1.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.mnCard1.Location = new System.Drawing.Point(34, 34);
            this.mnCard1.Margin = new System.Windows.Forms.Padding(25);
            this.mnCard1.Name = "mnCard1";
            this.mnCard1.Padding = new System.Windows.Forms.Padding(10);
            this.mnCard1.Size = new System.Drawing.Size(732, 382);
            this.mnCard1.TabIndex = 0;
            // 
            // TabControlM
            // 
            this.TabControlM.Controls.Add(this.tabPage1);
            this.TabControlM.Controls.Add(this.tabPage2);
            this.TabControlM.Controls.Add(this.tabPage3);
            this.TabControlM.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabControlM.Location = new System.Drawing.Point(10, 10);
            this.TabControlM.Margin = new System.Windows.Forms.Padding(5);
            this.TabControlM.Name = "TabControlM";
            this.TabControlM.Padding = new System.Drawing.Point(25, 10);
            this.TabControlM.SelectedIndex = 0;
            this.TabControlM.Size = new System.Drawing.Size(712, 362);
            this.TabControlM.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.Transparent;
            this.tabPage1.Controls.Add(this.cardComida);
            this.tabPage1.Location = new System.Drawing.Point(4, 36);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(704, 322);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Comidas";
            // 
            // cardComida
            // 
            this.cardComida.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardComida.AutoScroll = true;
            this.cardComida.AutoSize = true;
            this.cardComida.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.cardComida.BorderColor = System.Drawing.Color.Black;
            this.cardComida.BorderRadius = 40;
            this.cardComida.BorderSize = 1;
            this.cardComida.Controls.Add(this.flpComida);
            this.cardComida.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.cardComida.Location = new System.Drawing.Point(0, 0);
            this.cardComida.Name = "cardComida";
            this.cardComida.Size = new System.Drawing.Size(704, 322);
            this.cardComida.TabIndex = 0;
            // 
            // flpComida
            // 
            this.flpComida.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpComida.AutoScroll = true;
            this.flpComida.BackColor = System.Drawing.Color.Transparent;
            this.flpComida.Location = new System.Drawing.Point(0, 0);
            this.flpComida.Name = "flpComida";
            this.flpComida.Size = new System.Drawing.Size(704, 322);
            this.flpComida.TabIndex = 0;
            this.flpComida.AutoSizeChanged += new System.EventHandler(this.flpComida_AutoSizeChanged);
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.Transparent;
            this.tabPage2.Controls.Add(this.mnCard3);
            this.tabPage2.Location = new System.Drawing.Point(4, 36);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(0);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(704, 322);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Postre";
            // 
            // mnCard3
            // 
            this.mnCard3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.mnCard3.BorderColor = System.Drawing.Color.Black;
            this.mnCard3.BorderRadius = 40;
            this.mnCard3.BorderSize = 1;
            this.mnCard3.Controls.Add(this.flp);
            this.mnCard3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mnCard3.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.mnCard3.Location = new System.Drawing.Point(0, 0);
            this.mnCard3.Name = "mnCard3";
            this.mnCard3.Size = new System.Drawing.Size(704, 322);
            this.mnCard3.TabIndex = 1;
            // 
            // flp
            // 
            this.flp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flp.Location = new System.Drawing.Point(0, 0);
            this.flp.Name = "flp";
            this.flp.Size = new System.Drawing.Size(704, 322);
            this.flp.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.mnCard4);
            this.tabPage3.Location = new System.Drawing.Point(4, 36);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(0);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(704, 322);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Bebida";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // mnCard4
            // 
            this.mnCard4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.mnCard4.BorderColor = System.Drawing.Color.Black;
            this.mnCard4.BorderRadius = 40;
            this.mnCard4.BorderSize = 1;
            this.mnCard4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mnCard4.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.mnCard4.Location = new System.Drawing.Point(0, 0);
            this.mnCard4.Margin = new System.Windows.Forms.Padding(0);
            this.mnCard4.Name = "mnCard4";
            this.mnCard4.Size = new System.Drawing.Size(704, 322);
            this.mnCard4.TabIndex = 1;
            // 
            // frmMenuMesero
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.mnCard1);
            this.Name = "frmMenuMesero";
            this.Text = "frmMenuMesero";
            this.mnCard1.ResumeLayout(false);
            this.TabControlM.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.cardComida.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.mnCard3.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private controles.MNCard mnCard1;
        private System.Windows.Forms.TabControl TabControlM;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private controles.MNCard cardComida;
        private controles.MNCard mnCard3;
        private System.Windows.Forms.TabPage tabPage3;
        private controles.MNCard mnCard4;
        private System.Windows.Forms.FlowLayoutPanel flpComida;
        private System.Windows.Forms.FlowLayoutPanel flp;
    }
}