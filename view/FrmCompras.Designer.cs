namespace View
{
    partial class FrmCompras
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtCodigoF = new MaterialSkin.Controls.MaterialTextBox();
            this.txtEstado = new MaterialSkin.Controls.MaterialTextBox();
            this.txtTotal = new MaterialSkin.Controls.MaterialTextBox();
            this.txtFecha = new MaterialSkin.Controls.MaterialTextBox();
            this.btnPagar = new MaterialSkin.Controls.MaterialButton();
            this.btnBuscar = new MaterialSkin.Controls.MaterialButton();
            this.txtBuscar = new MaterialSkin.Controls.MaterialTextBox();
            this.dgvCompras = new System.Windows.Forms.DataGridView();
            this.lblTitulo = new MaterialSkin.Controls.MaterialLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompras)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = 20;
            this.lblTitulo.FontWeight = MaterialSkin.MaterialFontWeight.Bold;
            this.lblTitulo.Location = new System.Drawing.Point(20, 70);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(170, 35);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Gestión de Compras";
            // 
            // txtCodigoF
            // 
            this.txtCodigoF.AnimateOnFocusChange = true;
            this.txtCodigoF.Location = new System.Drawing.Point(20, 120);
            this.txtCodigoF.Name = "txtCodigoF";
            this.txtCodigoF.ReadOnly = true;
            this.txtCodigoF.Size = new System.Drawing.Size(120, 48);
            this.txtCodigoF.TabIndex = 1;
            this.txtCodigoF.Text = "Código Factura";
            // 
            // txtEstado
            // 
            this.txtEstado.AnimateOnFocusChange = true;
            this.txtEstado.Location = new System.Drawing.Point(160, 120);
            this.txtEstado.Name = "txtEstado";
            this.txtEstado.ReadOnly = true;
            this.txtEstado.Size = new System.Drawing.Size(150, 48);
            this.txtEstado.TabIndex = 2;
            this.txtEstado.Text = "Estado";
            // 
            // txtTotal
            // 
            this.txtTotal.AnimateOnFocusChange = true;
            this.txtTotal.Location = new System.Drawing.Point(330, 120);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(120, 48);
            this.txtTotal.TabIndex = 3;
            this.txtTotal.Text = "Total";
            // 
            // txtFecha
            // 
            this.txtFecha.AnimateOnFocusChange = true;
            this.txtFecha.Location = new System.Drawing.Point(470, 120);
            this.txtFecha.Name = "txtFecha";
            this.txtFecha.ReadOnly = true;
            this.txtFecha.Size = new System.Drawing.Size(150, 48);
            this.txtFecha.TabIndex = 4;
            this.txtFecha.Text = "Fecha";
            // 
            // btnPagar
            // 
            this.btnPagar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnPagar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnPagar.HoverState = MaterialSkin.Controls.MaterialButton.HoverState.DEFAULT;
            this.btnPagar.Location = new System.Drawing.Point(20, 190);
            this.btnPagar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnPagar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnPagar.Name = "btnPagar";
            this.btnPagar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnPagar.Size = new System.Drawing.Size(100, 50);
            this.btnPagar.TabIndex = 5;
            this.btnPagar.Text = "Pagar";
            this.btnPagar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnPagar.UseAccentColor = false;
            this.btnPagar.UseVisualStyleBackColor = true;
            this.btnPagar.Click += new System.EventHandler(this.btnPagar_Click);
            // 
            // btnBuscar
            // 
            this.btnBuscar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnBuscar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnBuscar.HoverState = MaterialSkin.Controls.MaterialButton.HoverState.DEFAULT;
            this.btnBuscar.Location = new System.Drawing.Point(300, 190);
            this.btnBuscar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnBuscar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnBuscar.Size = new System.Drawing.Size(100, 50);
            this.btnBuscar.TabIndex = 7;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnBuscar.UseAccentColor = false;
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // txtBuscar
            // 
            this.txtBuscar.AnimateOnFocusChange = true;
            this.txtBuscar.Location = new System.Drawing.Point(140, 190);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(140, 48);
            this.txtBuscar.TabIndex = 6;
            this.txtBuscar.Text = "Buscar por código";
            // 
            // dgvCompras
            // 
            this.dgvCompras.AllowUserToAddRows = false;
            this.dgvCompras.AllowUserToDeleteRows = false;
            this.dgvCompras.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCompras.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCompras.Location = new System.Drawing.Point(20, 260);
            this.dgvCompras.MultiSelect = false;
            this.dgvCompras.Name = "dgvCompras";
            this.dgvCompras.ReadOnly = true;
            this.dgvCompras.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCompras.Size = new System.Drawing.Size(760, 320);
            this.dgvCompras.TabIndex = 8;
            this.dgvCompras.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCompras_CellClick);
            // 
            // FrmCompras
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.dgvCompras);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.btnPagar);
            this.Controls.Add(this.txtFecha);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.txtEstado);
            this.Controls.Add(this.txtCodigoF);
            this.Controls.Add(this.lblTitulo);
            this.Name = "FrmCompras";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de Compras";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompras)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private MaterialSkin.Controls.MaterialTextBox txtCodigoF;
        private MaterialSkin.Controls.MaterialTextBox txtEstado;
        private MaterialSkin.Controls.MaterialTextBox txtTotal;
        private MaterialSkin.Controls.MaterialTextBox txtFecha;
        private MaterialSkin.Controls.MaterialButton btnPagar;
        private MaterialSkin.Controls.MaterialButton btnBuscar;
        private MaterialSkin.Controls.MaterialTextBox txtBuscar;
        private System.Windows.Forms.DataGridView dgvCompras;
        private MaterialSkin.Controls.MaterialLabel lblTitulo;
    }
}
