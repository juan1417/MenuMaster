using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class ClsHistorialCompras
    {
        private int _IdH;
        private string _CodigoF;
        private string _Fecha;
        private string _mensajeError, _valorScalar;
        private DataTable _dtResultado;

        public int IdH { get => _IdH; set => _IdH = value; }
        public string CodigoF { get => _CodigoF; set => _CodigoF = value; }
        public string Fecha { get => _Fecha; set => _Fecha = value; }
        public string MensajeError { get => _mensajeError; set => _mensajeError = value; }
        public string ValorScalar { get => _valorScalar; set => _valorScalar = value; }
        public DataTable DtResultado { get => _dtResultado; set => _dtResultado = value; }
    }
}
