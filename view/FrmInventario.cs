using System;
using System.Data;
using System.Windows.Forms;
using MaterialSkin.Controls;
using Entidades;
using LogicaNegocio;

namespace View
{
    public partial class FrmInventario : MaterialForm
    {
        private ClsInventarioLn _inventarioLn;
        private ClsInventario _inventario;

        public FrmInventario()
        {
            InitializeComponent();
            _inventarioLn = new ClsInventarioLn();
            _inventario = new ClsInventario();
            CargarInventario();
        }

        private void CargarInventario()
        {
            _inventario = new ClsInventario();
            _inventarioLn.IndexInventario(ref _inventario);

            if (_inventario.DtResultado != null && _inventario.DtResultado.Rows.Count > 0)
            {
                dgvInventario.DataSource = _inventario.DtResultado;
            }
            else
            {
                MessageBox.Show("No hay productos en inventario o ocurrió un error.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNombreP.Text))
            {
                MessageBox.Show("Por favor complete el nombre del producto.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cantidad;
            if (!int.TryParse(txtCantidad.Text, out cantidad))
            {
                MessageBox.Show("La cantidad debe ser un número válido.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _inventario = new ClsInventario
            {
                NombreP = txtNombreP.Text,
                Descripcion = txtDescripcion.Text,
                Cantidad = cantidad
            };

            _inventarioLn.EditarInventario(ref _inventario);

            if (string.IsNullOrEmpty(_inventario.MensajeError))
            {
                MessageBox.Show("Producto guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarInventario();
            }
            else
            {
                MessageBox.Show(_inventario.MensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBuscar.Text))
            {
                MessageBox.Show("Ingrese el nombre del producto a buscar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _inventario = new ClsInventario { NombreP = txtBuscar.Text };
            _inventarioLn.BuscarInventario(ref _inventario);

            if (!string.IsNullOrEmpty(_inventario.NombreP))
            {
                txtNombreP.Text = _inventario.NombreP;
                txtDescripcion.Text = _inventario.Descripcion;
                txtCantidad.Text = _inventario.Cantidad.ToString();
            }
            else
            {
                MessageBox.Show("Producto no encontrado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNombreP.Text))
            {
                MessageBox.Show("Seleccione un producto para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("¿Está seguro de eliminar este producto?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _inventario = new ClsInventario { NombreP = txtNombreP.Text };
                _inventarioLn.BorrarInventario(ref _inventario);

                if (string.IsNullOrEmpty(_inventario.MensajeError))
                {
                    MessageBox.Show("Producto eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarInventario();
                }
                else
                {
                    MessageBox.Show(_inventario.MensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LimpiarCampos()
        {
            txtIdI.Clear();
            txtNombreP.Clear();
            txtDescripcion.Clear();
            txtCantidad.Clear();
            txtBuscar.Clear();
        }

        private void dgvInventario_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvInventario.Rows[e.RowIndex];
                txtIdI.Text = row.Cells["IdI"].Value.ToString();
                txtNombreP.Text = row.Cells["NombreP"].Value.ToString();
                txtDescripcion.Text = row.Cells["Descripcion"].Value.ToString();
                txtCantidad.Text = row.Cells["cantidad"].Value.ToString();
            }
        }
    }
}
