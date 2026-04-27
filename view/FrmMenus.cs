using System;
using System.Data;
using System.Windows.Forms;
using MaterialSkin.Controls;
using Entidades;
using LogicaNegocio;

namespace View
{
    public partial class FrmMenus : MaterialForm
    {
        private ClsMenuLn _menuLn;
        private ClsMenus _menu;

        public FrmMenus()
        {
            InitializeComponent();
            _menuLn = new ClsMenuLn();
            _menu = new ClsMenus();
            CargarMenus();
        }

        private void CargarMenus()
        {
            _menu = new ClsMenus();
            _menuLn.IndexMenu(ref _menu);

            if (_menu.DtResultado != null && _menu.DtResultado.Rows.Count > 0)
            {
                dgvMenus.DataSource = _menu.DtResultado;
            }
            else
            {
                MessageBox.Show("No hay menus registrados o ocurrió un error.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNombreM.Text) || string.IsNullOrEmpty(txtDescripcion.Text))
            {
                MessageBox.Show("Por favor complete los campos obligatorios.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double precio;
            if (!double.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("El precio debe ser un número válido.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Aquí iría la lógica para guardar el menú
            // Como no existe el método Crear en ClsMenuLn, solo mostramos mensaje
            MessageBox.Show("Funcionalidad de guardado pendiente de implementar en la capa de lógica.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // Búsqueda pendiente de implementar
            MessageBox.Show("Funcionalidad de búsqueda pendiente de implementar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvMenus_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMenus.Rows[e.RowIndex];
                txtIdM.Text = row.Cells["IdM"].Value.ToString();
                txtNombreM.Text = row.Cells["NombreM"].Value.ToString();
                txtDescripcion.Text = row.Cells["Descripcion"].Value.ToString();
                txtPrecio.Text = row.Cells["Precio"].Value.ToString();
                cmbCategoria.Text = row.Cells["Categoria"].Value.ToString();
            }
        }
    }
}
