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

namespace Presentacion
{
    public partial class Frm_Login : Form
    {
        private ClsUsuario usuario = null;
        private readonly ClsUsuariosLn OdjUsuariosLn = new ClsUsuariosLn();

        public Frm_Login()
        {
            InitializeComponent();
            CargarUsuario();
        }
        
        private void CargarUsuario()
        {
            usuario = new ClsUsuario();
            OdjUsuariosLn.Usuarios(ref usuario);
        }
        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            if (usuario != null)
            {
                   if (usuario.DtResultado.Rows.Count == 1)
                {
                    foreach (DataRow item in usuario.DtResultado.Rows)
                    {
                        //user: admin pass: 1234
                        if (txtUser.Text == item["UserU"].ToString() && txtPass.Text == item["Pass"].ToString())
                        {
                            if (item["TipoU"].ToString() == "admin")
                            {
                                ClsFormsLn.abrirFormHijo(new Frm_Admin(), this.ParentForm.Controls["PanelPrincipal"] as Panel);
                            }
                            else if (item["Tipo"].ToString() == "Cliente")
                            {
                                //ClsFormsLn.abrirFormHijo(new Frm_Usuario(), this.ParentForm.Controls["PanelPrincipal"] as Panel);
                            }
                            else if (item["Tipo"].ToString() == "Mesero")
                            {
                               // ClsFormsLn.abrirFormHijo(new Frm_Empleado(), this.ParentForm.Controls["PanelPrincipal"] as Panel);
                            }
                            else if (item["Tipo"].ToString() == "Cocinero")
                            {
                              //  ClsFormsLn.abrirFormHijo(new Frm_Empleado(), this.ParentForm.Controls["PanelPrincipal"] as Panel);
                            }
                            else if (item["Tipo"].ToString() == "Cajero")
                            {
                               // ClsFormsLn.abrirFormHijo(new Frm_Empleado(), this.ParentForm.Controls["PanelPrincipal"] as Panel);
                            }
                            else
                            {
                                MessageBox.Show("Usuario o contraseña incorrecta");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Usuario o contraseña incorrecta");
                        }
                    }
                }
            }
        }
    }
}
