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
    public partial class frmDashBoardMesero : Form
    {
        private Color Background = Color.FromArgb(217, 217, 217);
        private Color PanelColor = Color.FromArgb(242, 242, 242);
        private Color ButonColor = Color.FromArgb(255, 215, 0);
        private Color ForeButon = Color.FromArgb(0, 128, 0);
        private Color SeccionColor = Color.FromArgb(255, 99, 71);
        private Color ForeSeccion = Color.FromArgb(61, 61, 61);

        public frmDashBoardMesero()
        {
            InitializeComponent();
            
        }

        private void frmDashBoardMesero_Load(object sender, EventArgs e)
        {
            frmMesasMesero frmMesa = new frmMesasMesero();
            frmMesa.TopLevel = false;
            frmMesa.FormBorderStyle = FormBorderStyle.None;
            panelPrincipal.Controls.Add(frmMesa);
            frmMesa.Dock = DockStyle.Fill;
            frmMesa.Show();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            if(panelPrincipal.Controls.Count > 0)
            {
                panelPrincipal.Controls.Clear();
            }


        }

        private void LoadForms(Form form)
        {

        }
    }
}
