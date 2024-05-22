using Entidades;
using LogicaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Viwe
{
    public partial class frmInventraioAdmin : Form
    {
        ClsInventario inventario = new ClsInventario();
        ClsInventarioLn inventarioLn = new ClsInventarioLn();

        public frmInventraioAdmin()
        {
            InitializeComponent();
        }

        private void mostrarLista()
        {
            inventarioLn.IndexInventario(ref inventario);
            if(inventario.MensajeError  != null)
            {
                this.dgvInventario.DataSource = inventario.DtResultado;
            }
            else
            {
                MessageBox.Show(inventario.MensajeError, "Mensaje de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void frmInventraioAdmin_Load(object sender, EventArgs e)
        {
            mostrarLista();
        }

        private void dgvInventario_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvInventario.Columns[e.ColumnIndex].Name == "Editar")
                {
                    inventario = new ClsInventario()
                    {
                        NombreP = dgvInventario.Rows[e.RowIndex].Cells["NombreP"].Value.ToString(),

                    };
                    txtNombre.Texts = inventario.NombreP.ToString();
                    txtDescripcion.Texts = inventario.Descripcion.ToString();
                    txtCantidad.Texts = inventario.Cantidad.ToString();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            inventario = new ClsInventario()
            {
                NombreP = txtNombre.Texts,
                Cantidad = int.Parse(txtCantidad.Text),
                Descripcion = txtDescripcion.Text
            };
            inventarioLn.EditarInventario(ref inventario);
            if (inventario.MensajeError == null)
            {
                MessageBox.Show("El Inventario se a actualiozado");
                mostrarLista();
            }
            else
            {
                MessageBox.Show(inventario.MensajeError, "El producto no se eliminó", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnButton1_Click(object sender, EventArgs e)
        {
            inventario = new ClsInventario()
            {
                NombreP = txtNombre.Texts,
                Cantidad = int.Parse(txtCantidad.Text),
                Descripcion = txtDescripcion.Text
            };
            inventarioLn.BorrarInventario(ref inventario);
            if (inventario.MensajeError == null)
            {
                MessageBox.Show("El medico: " + inventario.NombreP + " fue eliminado con éxito");
                mostrarLista();
            }
            else
            {
                MessageBox.Show(inventario.MensajeError, "El medico no se eliminó", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
