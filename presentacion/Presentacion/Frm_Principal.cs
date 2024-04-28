using LogicaNegocio;
using System;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class Frm_Principal : Form
    {
        public Frm_Principal()
        {
            InitializeComponent();
            
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ClsFormsLn.abrirFormHijo(new Frm_Login(), PanelPrincipal);
        }
        
    }
}
