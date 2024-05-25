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
    public partial class frmDashBoardAdmin : Form
    {
        public frmDashBoardAdmin()
        {
            InitializeComponent();
            this.MinimumSize = new System.Drawing.Size(1032, 528);
            this.FormClosing += closingForm;
            LoadForms(new frmUsuariosAdmin());
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            LoadForms(new frmUsuariosAdmin());
        }

        
        private void btnInventario_Click(object sender, EventArgs e)
        {
            LoadForms(new frmInventraioAdmin());
        }

        private void btnCompras_Click(object sender, EventArgs e)
        {
            LoadForms(new frmComprasAdmin());
        }

        private void LoadForms(Form form)
        {
            if (panelPrincipal.Controls.Count > 0)
                panelPrincipal.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelPrincipal.Controls.Add(form);
            form.Show();
        }

        private void closingForm(object sender, EventArgs e) 
        {
            Application.Exit();
        }
    }
}
