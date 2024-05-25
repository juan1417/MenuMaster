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
    public partial class frmComprasAdmin : Form
    {
        ClsCompra compra = new ClsCompra();
        ClsCompraLn CompraLn = new ClsCompraLn();

        public frmComprasAdmin()
        {
            InitializeComponent();
            MostrarLista();
        }

        void MostrarLista()
        {
            compra = new ClsCompra();
            CompraLn.Compras(ref compra);
            if (compra.MensajeError == null)
            {
                this.dgvInventario.DataSource = compra.DtResultado;
            }
            else
            {
                MessageBox.Show(compra.MensajeError, "Mensaje de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {

        }

        private void dgvInventario_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvInventario.Columns[e.ColumnIndex].Name == "Editar")
                {
                    compra = new ClsCompra()
                    {
                        CodigoF = dgvInventario.Rows[e.RowIndex].Cells["CodigoF"].Value.ToString(),

                    };
                    txtCodigoF.Texts = compra.CodigoF.ToString();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }
    }
}
