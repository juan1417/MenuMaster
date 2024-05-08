using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entidades;
using LogicaNegocio;

namespace Viwe
{
    public partial class FrmLogin : Form
    {

        private Color Blanco = Color.FromArgb(242, 242, 242);
        private Color GrisOscuro = Color.FromArgb(61, 61, 61);
        private Color Amarillo = Color.FromArgb(255, 215, 0);
        private Color Naranja = Color.FromArgb(255, 99, 71);
        private ClsUsuariosLn userLn = new ClsUsuariosLn();

        public FrmLogin()
        {
            InitializeComponent();
            this.FormClosing += frmClosing;

            BackColor = Blanco;
            CrdLogin.BackColor = GrisOscuro;
            lbUsuario.ForeColor = Blanco;
            txtUser.BackColor = Amarillo;
            txtUser.ForeColor = Blanco;
            lbPass.ForeColor = Blanco;
            txtPass.ForeColor = Blanco;
            txtPass.BackColor = Amarillo;
            btnIngresar.BackColor = Naranja;
            btnIngresar.ForeColor = Blanco;
        }

        private void frmClosing(object sender, FormClosingEventArgs e)
        {

            DialogResult resultado = MessageBox.Show("¿Estás seguro de que quieres salir?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado != DialogResult.Yes)
            {
                Application.Exit();
            }
        }



        private void btnIngresar_Click(object sender, EventArgs e)
        {
            ClsUsuario user = new ClsUsuario() {
                User = txtUser.Texts.ToString(),
                Password = txtPass.Texts.ToString(),
            };
            userLn.ValidarUsuario(ref user);
            frmDashBoardChef frmChef = null;
            frmDashBoardMesero frmMesero = null;
            frmDashBordAdmin frmAdmin = null;
            if (user.MensajeError == null)
            {
                if (user.DtResultado.Rows.Count > 0)
                {
                    switch (user.TipoUsuario)
                    {
                        case "admin":
                            frmAdmin = new frmDashBordAdmin();
                            frmAdmin.Show();
                            this.Hide();
                            break;
                        case "mesero":
                            frmMesero = new frmDashBoardMesero();
                            frmMesero.Show();
                            this.Hide();
                            break;
                        case "chef":
                            frmChef = new frmDashBoardChef();
                            frmChef.Show();
                            this.Hide();
                            break;
                        default:
                            MessageBox.Show("Usuario invalido");
                            break;

                    }
                }
            }
            else{ 
                MessageBox.Show("usuario invalido");
            }
        }
    }
}
