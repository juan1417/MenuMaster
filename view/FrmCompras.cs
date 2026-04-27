using System;
using System.Data;
using System.Windows.Forms;
using MaterialSkin.Controls;
using Entidades;
using LogicaNegocio;

namespace View
{
    public partial class FrmCompras : MaterialForm
    {
        private ClsCompraLn _compraLn;
        private ClsCompra _compra;

        public FrmCompras()
        {
            InitializeComponent();
            _compraLn = new ClsCompraLn();
            _compra = new ClsCompra();
            CargarCompras();
        }

        private void CargarCompras()
        {
            _compra = new ClsCompra();
            _compraLn.Compras(ref _compra);

            if (_compra.DtResultado != null && _compra.DtResultado.Rows.Count > 0)
            {
                dgvCompras.DataSource = _compra.DtResultado;
            }
            else
            {
                MessageBox.Show("No hay compras registradas o ocurrió un error.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnPagar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCodigoF.Text))
            {
                MessageBox.Show("Ingrese el código de la factura.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _compra = new ClsCompra { CodigoF = txtCodigoF.Text };
            _compraLn.PagarCompra(ref _compra);

            if (string.IsNullOrEmpty(_compra.MensajeError))
            {
                MessageBox.Show("Compra pagada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarCompras();
            }
            else
            {
                MessageBox.Show(_compra.MensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBuscar.Text))
            {
                MessageBox.Show("Ingrese el código de la factura a buscar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _compra = new ClsCompra { CodigoF = txtBuscar.Text };
            _compraLn.LeerCompra(ref _compra);

            if (!string.IsNullOrEmpty(_compra.CodigoF))
            {
                txtCodigoF.Text = _compra.CodigoF;
                txtEstado.Text = _compra.Estado;
                txtTotal.Text = _compra.Total.ToString();
                txtFecha.Text = _compra.Fecha;
            }
            else
            {
                MessageBox.Show("Compra no encontrada.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LimpiarCampos()
        {
            txtCodigoF.Clear();
            txtEstado.Clear();
            txtTotal.Clear();
            txtFecha.Clear();
            txtBuscar.Clear();
        }

        private void dgvCompras_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCompras.Rows[e.RowIndex];
                txtCodigoF.Text = row.Cells["CodigoF"].Value.ToString();
                txtEstado.Text = row.Cells["Estado"].Value.ToString();
                txtTotal.Text = row.Cells["Total"].Value.ToString();
                txtFecha.Text = row.Cells["Fecha"].Value.ToString();
            }
        }
    }
}
