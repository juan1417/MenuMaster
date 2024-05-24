namespace Viwe
{
    partial class frmComprasAdmin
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
            this.btnPagar = new Viwe.controles.MNButton();
            this.btnEditar = new Viwe.controles.MNButton();
            this.dgvInventario = new System.Windows.Forms.DataGridView();
            this.Editar = new System.Windows.Forms.DataGridViewImageColumn();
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
            this.mnCard1.Controls.Add(this.txtNombre);
            this.mnCard1.Controls.Add(this.btnPagar);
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
            // txtNombre
            // 
            this.txtNombre.BackColor = System.Drawing.Color.Gold;
            this.txtNombre.BorderColor = System.Drawing.Color.Transparent;
            this.txtNombre.BorderFocusColor = System.Drawing.Color.HotPink;
            this.txtNombre.BorderRadius = 15;
            this.txtNombre.BorderSize = 2;
            this.txtNombre.Location = new System.Drawing.Point(127, 279);
            this.txtNombre.Multiline = true;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtNombre.PassChar = '\0';
            this.txtNombre.PasswordChar = false;
            this.txtNombre.PlaceholderColor = System.Drawing.Color.White;
            this.txtNombre.PlaceholderText = "Numero de factura";
            this.txtNombre.Size = new System.Drawing.Size(236, 41);
            this.txtNombre.TabIndex = 2;
            this.txtNombre.Texts = "Numero de factura";
            this.txtNombre.UnderlinedStyle = false;
            // 
            // btnPagar
            // 
            this.btnPagar.BackColor = System.Drawing.Color.Gold;
            this.btnPagar.BorderColor = System.Drawing.Color.White;
            this.btnPagar.BorderRadius = 40;
            this.btnPagar.BorderSize = 0;
            this.btnPagar.FlatAppearance.BorderSize = 0;
            this.btnPagar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPagar.ForeColor = System.Drawing.Color.Green;
            this.btnPagar.Location = new System.Drawing.Point(264, 199);
            this.btnPagar.Name = "btnPagar";
            this.btnPagar.Size = new System.Drawing.Size(127, 56);
            this.btnPagar.TabIndex = 1;
            this.btnPagar.Text = "Pagar";
            this.btnPagar.UseVisualStyleBackColor = false;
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
            this.btnEditar.Location = new System.Drawing.Point(127, 199);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(122, 56);
            this.btnEditar.TabIndex = 1;
            this.btnEditar.Text = "Buscar";
            this.btnEditar.UseVisualStyleBackColor = false;
            // 
            // dgvInventario
            // 
            this.dgvInventario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventario.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Editar});
            this.dgvInventario.Location = new System.Drawing.Point(13, 43);
            this.dgvInventario.Name = "dgvInventario";
            this.dgvInventario.Size = new System.Drawing.Size(706, 150);
            this.dgvInventario.TabIndex = 0;
            // 
            // Editar
            // 
            this.Editar.HeaderText = "Editar";
            this.Editar.Name = "Editar";
            // 
            // frmComprasAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.mnCard1);
            this.Name = "frmComprasAdmin";
            this.Text = "frmComprasAdmin";
            this.mnCard1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventario)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private controles.MNCard mnCard1;
        private controles.MNTextBox txtNombre;
        private controles.MNButton btnPagar;
        private controles.MNButton btnEditar;
        private System.Windows.Forms.DataGridView dgvInventario;
        private System.Windows.Forms.DataGridViewImageColumn Editar;
    }
}