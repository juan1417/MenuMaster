using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class ClsPedidos
    {

        #region Variables privadas

        private string _CodigoP;
        private int _IdM;
        private int _Cantidad;
        private double _PreicoTotal;
        private string _Estado;
        private string _mensajeError, _valorScalar;
        private DataTable _dtResultado;
        #endregion

        #region Variable publicas
        public string CodigoP { get => _CodigoP; set => _CodigoP = value; }
        public int IdM { get => _IdM; set => _IdM = value; }
        public int Cantidad { get => _Cantidad; set => _Cantidad = value; }
        public double PreicoTotal { get => _PreicoTotal; set => _PreicoTotal = value; }
        public string Estado { get => _Estado; set => _Estado = value; }
        public string MensajeError { get => _mensajeError; set => _mensajeError = value; }
        public string ValorScalar { get => _valorScalar; set => _valorScalar = value; }
        public DataTable DtResultado { get => _dtResultado; set => _dtResultado = value; }
        #endregion
    }
}
