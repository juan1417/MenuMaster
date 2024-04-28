using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class ClsUsuario
    {
        
        
        #region Variables Privadas
        private int _idUsuario;
        private string _nombre;
        private string _User;
        private string _Password;
        private string _Email;
        private string _tipoUsuario;
        private string _Nit;
        private string _mensajeError, _valorScalar;
        private DataTable _dtResultado;

        #endregion


        #region Variables Publicas

        public int IdUsuario { get => _idUsuario; set => _idUsuario = value; }
        public string Nombre { get => _nombre; set => _nombre = value; }
        public string User { get => _User; set => _User = value; }
        public string Password { get => _Password; set => _Password = value; }
        public string Email { get => _Email; set => _Email = value; }
        public string TipoUsuario { get => _tipoUsuario; set => _tipoUsuario = value; }
        public string Nit { get => _Nit; set => _Nit = value; }
        public string MensajeError { get => _mensajeError; set => _mensajeError = value; }
        public string ValorScalar { get => _valorScalar; set => _valorScalar = value; }
        public DataTable DtResultado { get => _dtResultado; set => _dtResultado = value; }
        #endregion


    }
}
