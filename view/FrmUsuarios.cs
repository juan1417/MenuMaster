using System;
using System.Data;
using System.Windows.Forms;
using MaterialSkin.Controls;
using Entidades;
using LogicaNegocio;

namespace View
{
    public partial class FrmUsuarios : MaterialForm
    {
        private ClsUsuariosLn _usuarioLn;
        private ClsUsuario _usuario;

        public FrmUsuarios()
        {
            InitializeComponent();
            _usuarioLn = new ClsUsuariosLn();
            _usuario = new ClsUsuario();
            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            _usuario = new ClsUsuario();
            _usuarioLn.Usuarios(ref _usuario);
            
            if (_usuario.DtResultado != null && _usuario.DtResultado.Rows.Count > 0)
            {
                dgvUsuarios.DataSource = _usuario.DtResultado;
            }
            else
            {
                MessageBox.Show("No hay usuarios registrados o ocurrió un error.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtUser.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Por favor complete los campos obligatorios.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _usuario = new ClsUsuario
            {
                Nombre = txtNombre.Text,
                User = txtUser.Text,
                Password = txtPassword.Text,
                Email = txtEmail.Text,
                TipoUsuario = cmbTipoUsuario.Text
            };

            _usuarioLn.CrearUsurios(ref _usuario);

            if (string.IsNullOrEmpty(_usuario.MensajeError))
            {
                MessageBox.Show("Usuario creado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarUsuarios();
            }
            else
            {
                MessageBox.Show(_usuario.MensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBuscar.Text))
            {
                MessageBox.Show("Ingrese el nombre de usuario a buscar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _usuario = new ClsUsuario { User = txtBuscar.Text };
            _usuarioLn.Buscar(ref _usuario);

            if (_usuario.DtResultado != null && _usuario.DtResultado.Rows.Count > 0)
            {
                DataRow row = _usuario.DtResultado.Rows[0];
                txtNombre.Text = row["NombreU"].ToString();
                txtUser.Text = row["UserU"].ToString();
                txtPassword.Text = row["Pass"].ToString();
                txtEmail.Text = row["Email"].ToString();
                cmbTipoUsuario.Text = row["TipoU"].ToString();
            }
            else
            {
                MessageBox.Show("Usuario no encontrado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtUser.Text))
            {
                MessageBox.Show("Seleccione un usuario para editar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _usuario = new ClsUsuario
            {
                IdUsuario = int.Parse(txtIdUsuario.Text),
                Nombre = txtNombre.Text,
                User = txtUser.Text,
                Password = txtPassword.Text,
                Email = txtEmail.Text,
                TipoUsuario = cmbTipoUsuario.Text
            };

            _usuarioLn.editarUsuario(ref _usuario);

            if (string.IsNullOrEmpty(_usuario.MensajeError))
            {
                MessageBox.Show("Usuario actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarUsuarios();
            }
            else
            {
                MessageBox.Show(_usuario.MensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUser.Text))
            {
                MessageBox.Show("Seleccione un usuario para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("¿Está seguro de eliminar este usuario?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _usuario = new ClsUsuario
                {
                    Nombre = txtNombre.Text,
                    User = txtUser.Text
                };

                _usuarioLn.BorrarUsuarios(ref _usuario);

                if (string.IsNullOrEmpty(_usuario.MensajeError))
                {
                    MessageBox.Show("Usuario eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarUsuarios();
                }
                else
                {
                    MessageBox.Show(_usuario.MensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LimpiarCampos()
        {
            txtIdUsuario.Clear();
            txtNombre.Clear();
            txtUser.Clear();
            txtPassword.Clear();
            txtEmail.Clear();
            cmbTipoUsuario.SelectedIndex = -1;
            txtBuscar.Clear();
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsuarios.Rows[e.RowIndex];
                txtIdUsuario.Text = row.Cells["IdU"].Value.ToString();
                txtNombre.Text = row.Cells["NombreU"].Value.ToString();
                txtUser.Text = row.Cells["UserU"].Value.ToString();
                txtPassword.Text = row.Cells["Pass"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                cmbTipoUsuario.Text = row.Cells["TipoU"].Value.ToString();
            }
        }
    }
}
