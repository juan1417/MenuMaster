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
    public partial class Frm_UsuariosAdmin : Form
    {

        private ClsUsuario usuario = null;
        private readonly ClsUsuariosLn OdjUsuariosLn = new ClsUsuariosLn();
        public Frm_UsuariosAdmin()
        {
            InitializeComponent();
        }

        private void Frm_UsuariosAdmin_Load(object sender, EventArgs e)
        {
            usuario = new ClsUsuario();
            OdjUsuariosLn.Usuarios(ref usuario);
            if (usuario != null)
            {
                if (usuario.DtResultado.Rows.Count > 0)
                {
                    DgvUsuarios.DataSource = usuario.DtResultado;
                }
                
            }else
            {
                MessageBox.Show("No se encontraron registros");
            }
        }
    }
}
