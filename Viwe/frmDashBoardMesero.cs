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
            this.FormClosing += frmClosing;

        }

        private void frmDashBoardMesero_Load(object sender, EventArgs e)
        {
            LoadForms(new frmMesasMesero());
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {

            LoadForms(new frmMenuMesero());

        }

        private void btnFactura_Click(object sender, EventArgs e)
        {
            LoadForms(new frmFacturaMesero());
        }

        private void btnMesas_Click(object sender, EventArgs e)
        {
            LoadForms(new frmMesasMesero());
        }

        private void LoadForms(Form form)
        {
            if (panelPrincipal.Controls.Count > 0)
            {
                panelPrincipal.Controls.Clear();
            }
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelPrincipal.Controls.Add(form);
            form.Show();
        }
        private void frmClosing(object sender, FormClosingEventArgs e)
        {

            DialogResult resultado = MessageBox.Show("¿Estás seguro de que quieres salir?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado != DialogResult.No)
            {
                Application.Exit();
            }
            
        }
    }
}
