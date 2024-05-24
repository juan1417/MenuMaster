using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Viwe.dialogs;

namespace Viwe.controles
{
    public partial class cardMenu : UserControl
    {
        public string descipcion;
        public double precio;
        public cardMenu()
        {
            InitializeComponent();
        }

        private void btnMore_Click(object sender, EventArgs e)
        {
            frmDialog frm = new frmDialog();
            frm.Text = Titulo.Text;
            frm.imgM.Image = this.imgM.Image;
            frm.txtDescipcion.Text = descipcion;
            frm.lbPrecio.Text += precio.ToString();
            frm.ShowDialog();
        }
    }
}
