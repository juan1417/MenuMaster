using Entidades;
using LogicaNegocio;
using System.ComponentModel;
using System.Windows.Input;


internal class LoginModelView : INotifyPropertyChanged
{
    private string username;
    private string password;

    public string Username
    {
        get => username; set
        {
            if (username != value)
            {
                username = value;
                OnPropertyChanged(nameof(Username));
            }
        }
    }
    public string Password
    {
        get => password; set
        {
            if (password != value)
            {
                password = value;
                OnPropertyChanged(nameof(Password));
            }
        }
    }

    public ICommand LoginCommand { get; private set; }

    public LoginModelView()
    {
        LoginCommand = new RelayCommand(ExecuteLogin);
    }

    private void ExecuteLogin(object parametro)
    {
        var usuario = new ClsUsuario
        {
            User = Username,
            Password = Password
        };

        if (ValidarUsuario(usuario))
        {
            // Login correcto
        }
        else
        {
            string mensajeError = "Usuario o contraseña incorrectos.";
        }
    }

    private bool ValidarUsuario(ClsUsuario usuario)
    {
        var usuarioln = new ClsUsuariosLn();
        usuarioln.ValidarUsuario(ref usuario);
        return usuario.DtResultado != null && usuario.DtResultado.Rows.Count > 0;
    }


    public event PropertyChangedEventHandler PropertyChanged;
    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

