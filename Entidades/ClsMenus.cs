

using System.Data;

namespace Entidades
{
    public class ClsMenus
    {
        #region Variables privadas
            private int _IdM;
            private int _IdI;
            private string _NombreM;
            private string _Descripcion;
            private double _Precio;
            private string _Categoria;
            private string _ImgM;
        private string _mensajeError, _valorScalar;
        private DataTable _dtResultado;

        #endregion

        #region Variable publicas
        public int IdM { get => _IdM; set => _IdM = value; }
            public int IdI { get => _IdI; set => _IdI = value; }
            public string NombreM { get => _NombreM; set => _NombreM = value; }
            public string Descripcion { get => _Descripcion; set => _Descripcion = value; }
            public double Precio { get => _Precio; set => _Precio = value; }
            public string Categoria { get => _Categoria; set => _Categoria = value; }
            public string ImgM { get => _ImgM; set => _ImgM = value; }
        public string MensajeError { get => _mensajeError; set => _mensajeError = value; }
        public string ValorScalar { get => _valorScalar; set => _valorScalar = value; }
        public DataTable DtResultado { get => _dtResultado; set => _dtResultado = value; }
        #endregion
    }
}
