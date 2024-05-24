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
            if(inventario.MensajeError  == null)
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

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            inventario = new ClsInventario()
            {
                NombreP = txtCantidad.Texts,
                Cantidad = int.Parse(txtCantidad.Texts),
                Descripcion = txtDescripcion.Texts
            };
            inventarioLn.BorrarInventario(ref inventario);
            inventarioLn.EditarInventario(ref inventario);
            if (inventario.MensajeError == null)
            {
                MessageBox.Show("El Inventario se a Borrado");
                mostrarLista();
            }
            else
            {
                MessageBox.Show(inventario.MensajeError, "El producto no se eliminó", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            inventario = new ClsInventario()
            {
                NombreP = txtNombre.Texts
            };
            inventarioLn.BuscarInventario(ref inventario);
        }
    }
}
