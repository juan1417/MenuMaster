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
    public partial class frmDashBoardChef : Form
    {
        private Color Background = Color.FromArgb(217, 217, 217);
        private Color PanelColor = Color.FromArgb(242, 242, 242);
        private Color ButonColor = Color.FromArgb(255, 215, 0);
        private Color ForeButon = Color.FromArgb(0, 128, 0);
        private Color SeccionColor = Color.FromArgb(255, 99, 71);
        private Color ForeSeccion = Color.FromArgb(61, 61, 61);
        public frmDashBoardChef()
        {
            this.MinimumSize = new System.Drawing.Size(1032, 528);
            InitializeComponent();
            BackColor = Background;
            btnInventario.BackColor = ButonColor;
            btnInventario.ForeColor = ForeButon;
            btnPedidos.ForeColor = ForeButon;
            btnPedidos.BackColor = ButonColor;
            btnLeave.BackColor = SeccionColor;
            btnLeave.ForeColor = ForeSeccion;
        }
    }
}
