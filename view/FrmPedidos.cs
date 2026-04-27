using System;
using System.Data;
using System.Windows.Forms;
using MaterialSkin.Controls;
using Entidades;
using LogicaNegocio;

namespace View
{
    public partial class FrmPedidos : MaterialForm
    {
        private ClsPedidosLn _pedidosLn;
        private ClsPedidos _pedido;

        public FrmPedidos()
        {
            InitializeComponent();
            _pedidosLn = new ClsPedidosLn();
            _pedido = new ClsPedidos();
            CargarPedidos();
        }

        private void CargarPedidos()
        {
            _pedido = new ClsPedidos();
            _pedidosLn.IndexPedidos(ref _pedido);

            if (_pedido.DtResultado != null && _pedido.DtResultado.Rows.Count > 0)
            {
                dgvPedidos.DataSource = _pedido.DtResultado;
            }
            else
            {
                MessageBox.Show("No hay pedidos registrados o ocurrió un error.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEnviarPedido_Click(object sender, EventArgs e)
        {
            int idMenu, cantidad;
            double precioTotal;

            if (!int.TryParse(txtIdM.Text, out idMenu) || !int.TryParse(txtCantidad.Text, out cantidad))
            {
                MessageBox.Show("ID del menú y cantidad deben ser números válidos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtPrecioTotal.Text, out precioTotal))
            {
                MessageBox.Show("El precio total debe ser un número válido.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _pedido = new ClsPedidos
            {
                IdM = idMenu,
                Cantidad = cantidad,
                PreicoTotal = precioTotal
            };

            _pedidosLn.EnviarPedidos(ref _pedido);

            if (string.IsNullOrEmpty(_pedido.MensajeError))
            {
                MessageBox.Show("Pedido enviado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarPedidos();
            }
            else
            {
                MessageBox.Show(_pedido.MensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRealizarPedido_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCodigoP.Text))
            {
                MessageBox.Show("Ingrese el código del pedido.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _pedido = new ClsPedidos { CodigoP = txtCodigoP.Text };
            _pedidosLn.RealizarPedido(ref _pedido);

            if (string.IsNullOrEmpty(_pedido.MensajeError))
            {
                MessageBox.Show("Pedido realizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarPedidos();
            }
            else
            {
                MessageBox.Show(_pedido.MensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEntregarPedido_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCodigoP.Text))
            {
                MessageBox.Show("Ingrese el código del pedido.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _pedido = new ClsPedidos { CodigoP = txtCodigoP.Text };
            _pedidosLn.EntregarPedido(ref _pedido);

            if (string.IsNullOrEmpty(_pedido.MensajeError))
            {
                MessageBox.Show("Pedido entregado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarPedidos();
            }
            else
            {
                MessageBox.Show(_pedido.MensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtCodigoP.Clear();
            txtIdM.Clear();
            txtCantidad.Clear();
            txtPrecioTotal.Clear();
            cmbEstado.SelectedIndex = -1;
        }

        private void dgvPedidos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPedidos.Rows[e.RowIndex];
                txtCodigoP.Text = row.Cells["CodigoP"].Value.ToString();
                txtIdM.Text = row.Cells["IDM"].Value.ToString();
                txtCantidad.Text = row.Cells["Cantidad"].Value.ToString();
                txtPrecioTotal.Text = row.Cells["PrecioTotal"].Value.ToString();
                cmbEstado.Text = row.Cells["Estado"].Value.ToString();
            }
        }
    }
}
