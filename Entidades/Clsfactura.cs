using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Clsfactura
    {

        #region privadas
        private int _IdF;
        private int _IdU;
        private string _CodigoP;
        private string _Fech;
        private double _Total;
        private string _Estado;
        private string _mensajeError, _valorScalar;
        private DataTable _dtResultado;
        #endregion

        #region publicas
        public int IdF { get => _IdF; set => _IdF = value; }
        public int IdU { get => _IdU; set => _IdU = value; }
        public string CodigoP { get => _CodigoP; set => _CodigoP = value; }
        public string Fech { get => _Fech; set => _Fech = value; }
        public double Total { get => _Total; set => _Total = value; }
        public string Estado { get => _Estado; set => _Estado = value; }
        public string MensajeError { get => _mensajeError; set => _mensajeError = value; }
        public string ValorScalar { get => _valorScalar; set => _valorScalar = value; }
        public DataTable DtResultado { get => _dtResultado; set => _dtResultado = value; }
        #endregion

    }
}
