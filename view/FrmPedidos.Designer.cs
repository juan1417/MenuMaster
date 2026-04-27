namespace View
{
    partial class FrmPedidos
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
            this.txtCodigoP = new MaterialSkin.Controls.MaterialTextBox();
            this.txtIdM = new MaterialSkin.Controls.MaterialTextBox();
            this.txtCantidad = new MaterialSkin.Controls.MaterialTextBox();
            this.txtPrecioTotal = new MaterialSkin.Controls.MaterialTextBox();
            this.cmbEstado = new MaterialSkin.Controls.MaterialComboBox();
            this.btnEnviarPedido = new MaterialSkin.Controls.MaterialButton();
            this.btnRealizarPedido = new MaterialSkin.Controls.MaterialButton();
            this.btnEntregarPedido = new MaterialSkin.Controls.MaterialButton();
            this.dgvPedidos = new System.Windows.Forms.DataGridView();
            this.lblTitulo = new MaterialSkin.Controls.MaterialLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidos)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = 20;
            this.lblTitulo.FontWeight = MaterialSkin.MaterialFontWeight.Bold;
            this.lblTitulo.Location = new System.Drawing.Point(20, 70);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(160, 35);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Gestión de Pedidos";
            // 
            // txtCodigoP
            // 
            this.txtCodigoP.AnimateOnFocusChange = true;
            this.txtCodigoP.Location = new System.Drawing.Point(20, 120);
            this.txtCodigoP.Name = "txtCodigoP";
            this.txtCodigoP.Size = new System.Drawing.Size(120, 48);
            this.txtCodigoP.TabIndex = 1;
            this.txtCodigoP.Text = "Código Pedido";
            // 
            // txtIdM
            // 
            this.txtIdM.AnimateOnFocusChange = true;
            this.txtIdM.Location = new System.Drawing.Point(160, 120);
            this.txtIdM.Name = "txtIdM";
            this.txtIdM.Size = new System.Drawing.Size(100, 48);
            this.txtIdM.TabIndex = 2;
            this.txtIdM.Text = "ID Menú";
            // 
            // txtCantidad
            // 
            this.txtCantidad.AnimateOnFocusChange = true;
            this.txtCantidad.Location = new System.Drawing.Point(280, 120);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(100, 48);
            this.txtCantidad.TabIndex = 3;
            this.txtCantidad.Text = "Cantidad";
            // 
            // txtPrecioTotal
            // 
            this.txtPrecioTotal.AnimateOnFocusChange = true;
            this.txtPrecioTotal.Location = new System.Drawing.Point(400, 120);
            this.txtPrecioTotal.Name = "txtPrecioTotal";
            this.txtPrecioTotal.Size = new System.Drawing.Size(120, 48);
            this.txtPrecioTotal.TabIndex = 4;
            this.txtPrecioTotal.Text = "Precio Total";
            // 
            // cmbEstado
            // 
            this.cmbEstado.AutoResize = false;
            this.cmbEstado.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.cmbEstado.Depth = 0;
            this.cmbEstado.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cmbEstado.DropDownHeight = 174;
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.DropDownWidth = 121;
            this.cmbEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.cmbEstado.ForeColor = System.Drawing.Color.FromArgb(222, 0, 0, 0);
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.IntegralHeight = false;
            this.cmbEstado.ItemHeight = 43;
            this.cmbEstado.Items.AddRange(new object[] { "Pendiente", "En Preparación", "Listo", "Entregado" });
            this.cmbEstado.Location = new System.Drawing.Point(540, 120);
            this.cmbEstado.MaxDropDownItems = 4;
            this.cmbEstado.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(150, 49);
            this.cmbEstado.StartIndex = 0;
            this.cmbEstado.TabIndex = 5;
            // 
            // btnEnviarPedido
            // 
            this.btnEnviarPedido.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEnviarPedido.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnEnviarPedido.HoverState = MaterialSkin.Controls.MaterialButton.HoverState.DEFAULT;
            this.btnEnviarPedido.Location = new System.Drawing.Point(20, 190);
            this.btnEnviarPedido.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnEnviarPedido.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEnviarPedido.Name = "btnEnviarPedido";
            this.btnEnviarPedido.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnEnviarPedido.Size = new System.Drawing.Size(120, 50);
            this.btnEnviarPedido.TabIndex = 6;
            this.btnEnviarPedido.Text = "Enviar Pedido";
            this.btnEnviarPedido.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnEnviarPedido.UseAccentColor = false;
            this.btnEnviarPedido.UseVisualStyleBackColor = true;
            this.btnEnviarPedido.Click += new System.EventHandler(this.btnEnviarPedido_Click);
            // 
            // btnRealizarPedido
            // 
            this.btnRealizarPedido.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRealizarPedido.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnRealizarPedido.HoverState = MaterialSkin.Controls.MaterialButton.HoverState.DEFAULT;
            this.btnRealizarPedido.Location = new System.Drawing.Point(160, 190);
            this.btnRealizarPedido.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRealizarPedido.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRealizarPedido.Name = "btnRealizarPedido";
            this.btnRealizarPedido.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRealizarPedido.Size = new System.Drawing.Size(130, 50);
            this.btnRealizarPedido.TabIndex = 7;
            this.btnRealizarPedido.Text = "Realizar Pedido";
            this.btnRealizarPedido.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnRealizarPedido.UseAccentColor = false;
            this.btnRealizarPedido.UseVisualStyleBackColor = true;
            this.btnRealizarPedido.Click += new System.EventHandler(this.btnRealizarPedido_Click);
            // 
            // btnEntregarPedido
            // 
            this.btnEntregarPedido.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEntregarPedido.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnEntregarPedido.HoverState = MaterialSkin.Controls.MaterialButton.HoverState.DEFAULT;
            this.btnEntregarPedido.Location = new System.Drawing.Point(310, 190);
            this.btnEntregarPedido.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnEntregarPedido.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEntregarPedido.Name = "btnEntregarPedido";
            this.btnEntregarPedido.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnEntregarPedido.Size = new System.Drawing.Size(130, 50);
            this.btnEntregarPedido.TabIndex = 8;
            this.btnEntregarPedido.Text = "Entregar Pedido";
            this.btnEntregarPedido.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnEntregarPedido.UseAccentColor = false;
            this.btnEntregarPedido.UseVisualStyleBackColor = true;
            this.btnEntregarPedido.Click += new System.EventHandler(this.btnEntregarPedido_Click);
            // 
            // dgvPedidos
            // 
            this.dgvPedidos.AllowUserToAddRows = false;
            this.dgvPedidos.AllowUserToDeleteRows = false;
            this.dgvPedidos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPedidos.Location = new System.Drawing.Point(20, 260);
            this.dgvPedidos.MultiSelect = false;
            this.dgvPedidos.Name = "dgvPedidos";
            this.dgvPedidos.ReadOnly = true;
            this.dgvPedidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPedidos.Size = new System.Drawing.Size(760, 320);
            this.dgvPedidos.TabIndex = 9;
            this.dgvPedidos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPedidos_CellClick);
            // 
            // FrmPedidos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.dgvPedidos);
            this.Controls.Add(this.btnEntregarPedido);
            this.Controls.Add(this.btnRealizarPedido);
            this.Controls.Add(this.btnEnviarPedido);
            this.Controls.Add(this.cmbEstado);
            this.Controls.Add(this.txtPrecioTotal);
            this.Controls.Add(this.txtCantidad);
            this.Controls.Add(this.txtIdM);
            this.Controls.Add(this.txtCodigoP);
            this.Controls.Add(this.lblTitulo);
            this.Name = "FrmPedidos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de Pedidos";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private MaterialSkin.Controls.MaterialTextBox txtCodigoP;
        private MaterialSkin.Controls.MaterialTextBox txtIdM;
        private MaterialSkin.Controls.MaterialTextBox txtCantidad;
        private MaterialSkin.Controls.MaterialTextBox txtPrecioTotal;
        private MaterialSkin.Controls.MaterialComboBox cmbEstado;
        private MaterialSkin.Controls.MaterialButton btnEnviarPedido;
        private MaterialSkin.Controls.MaterialButton btnRealizarPedido;
        private MaterialSkin.Controls.MaterialButton btnEntregarPedido;
        private System.Windows.Forms.DataGridView dgvPedidos;
        private MaterialSkin.Controls.MaterialLabel lblTitulo;
    }
}
