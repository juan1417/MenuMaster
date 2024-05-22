using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class ClsFaturaDetallada
    {
        #region privada
        private string _CodigoF;
        private int _IdF;
        private string _mensajeError, _valorScalar;
        private DataTable _dtResultado;
        #endregion
        #region publicas
        public string CodigoF { get => _CodigoF; set => _CodigoF = value; }
        public int IdF { get => _IdF; set => _IdF = value; }
        public string MensajeError { get => _mensajeError; set => _mensajeError = value; }
        public string ValorScalar { get => _valorScalar; set => _valorScalar = value; }
        public DataTable DtResultado { get => _dtResultado; set => _dtResultado = value; }
        #endregion
    }
}
