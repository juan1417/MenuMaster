using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class ClsInventario
    {
        #region Variables privadas
            private int _IdI;
            private string _NombreP;
            private string _Descripcion;
            private int _Cantidad;
        private string _mensajeError, _valorScalar;
        private DataTable _dtResultado;

        #endregion

        #region Variables Publicas
        public int IdI { get => _IdI; set => _IdI = value; }
            public string NombreP { get => _NombreP; set => _NombreP = value; }
            public string Descripcion { get => _Descripcion; set => _Descripcion = value; }
            public int Cantidad { get => _Cantidad; set => _Cantidad = value; }
        public string MensajeError { get => _mensajeError; set => _mensajeError = value; }
        public string ValorScalar { get => _valorScalar; set => _valorScalar = value; }
        public DataTable DtResultado { get => _dtResultado; set => _dtResultado = value; }
        #endregion

    }
}
