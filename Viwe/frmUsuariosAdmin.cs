using Entidades;
using LogicaNegocio;
using System;
using System.Windows.Forms;

namespace Viwe
{
    public partial class frmUsuariosAdmin : Form
    {
        ClsUsuario usuario = new ClsUsuario();
        ClsUsuariosLn usuariosLn = new ClsUsuariosLn();
        public frmUsuariosAdmin()
        {
            InitializeComponent();
            mostrarLista();
        }
        private void mostrarLista()
        {
            usuariosLn.Usuarios(ref usuario);
            if (usuario.MensajeError == null)
            {
                this.dgvUsuarios.DataSource = usuario.DtResultado;
            }
            else
            {
                MessageBox.Show(usuario.MensajeError, "Mensaje de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvInventario_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvUsuarios.Columns[e.ColumnIndex].Name == "Editar")
                {
                    usuario = new ClsUsuario()
                    {
                        Nombre = dgvUsuarios.Rows[e.RowIndex].Cells["NombreU"].Value.ToString(),

                    };
                    usuariosLn.BuscarUsuario(ref usuario);
                    txtNombre.Texts = usuario.Nombre;
                    txtUsuario.Texts = usuario.User;
                    txtPass.Texts = usuario.Password;
                    txtTipo.Texts = usuario.TipoUsuario;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            usuario.Nombre = txtNombre.Texts.ToString();
            usuario.User = txtUsuario.Texts.ToString();
            usuario.Email = txtEmail.Texts.ToString();
            if (txtTipo.Texts.ToString().ToLower() == "admin")
            {
                usuario.TipoUsuario = txtTipo.Texts.ToString().ToLower();
            }
            else if (txtTipo.Texts.ToString().ToLower() == "mesero")
            {
                usuario.TipoUsuario = txtTipo.Texts.ToLower();
            }

            else if (txtTipo.Texts.ToString().ToLower() == "chef")
            {
                usuario.TipoUsuario = txtTipo.Texts.ToString().ToLower();
            }
            else
            {
                MessageBox.Show("Este rol no puede existir", "Error de rol", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            usuario.Password = txtPass.Texts.ToString();
            usuariosLn.CrearUsurios(ref usuario);
            mostrarLista();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {

            usuario.Nombre = txtNombre.Texts.ToString();
            usuariosLn.BuscarUsuario(ref usuario);
            txtNombre.Texts = usuario.Nombre.ToString();
            txtPass.Texts = usuario.Password.ToString();
            txtTipo.Texts = usuario.TipoUsuario.ToString();
            txtUsuario.Texts = usuario.User.ToString();
            mostrarLista();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            usuario.User = txtUsuario.Texts.ToString();
            usuario.Nombre = txtNombre.Texts.ToString();
            usuariosLn.BorrarUsuarios(ref usuario);
            mostrarLista();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            usuario.IdUsuario = int.Parse(dgvUsuarios.CurrentRow.Cells["IdU"].Value.ToString());
            usuario.Nombre = txtNombre.Texts.ToString();
            usuario.User = txtUsuario.Texts.ToString();
            usuario.Password = txtPass.Texts.ToString();
            usuario.Email = txtEmail.Texts.ToString();
            if (txtTipo.Texts.ToString().ToLower() == "admin")
            {
                usuario.TipoUsuario = txtTipo.Texts.ToString().ToLower();
            }
            else if (txtTipo.Texts.ToString().ToLower() == "mesero")
            { 
                usuario.TipoUsuario = txtTipo.Texts.ToLower(); 
            }

            else if (txtTipo.Texts.ToString().ToLower() == "chef")
            { 
                usuario.TipoUsuario = txtTipo.Texts.ToString().ToLower(); 
            }

            else
            {
                MessageBox.Show("Este rol no puede existir", "Error de rol", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            usuariosLn.editarUsuario(ref usuario);

            if (usuario.MensajeError == null)
            {
                MessageBox.Show("El loas datos ancido actializados", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mostrarLista();
            }
            else
                MessageBox.Show(usuario.MensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}