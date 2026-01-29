using ClsAccesoDatos;
using Entidades;
using System.Data;

namespace LogicaNegocio
{
    public class ClsCompraLn
    {
        private ClsDataBase ObjDataBase = null;

        public void Compras(ref ClsCompra objCompra)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "IndexCompras",
                SPName = "[dbo].[SP_IndexCompras]",
                Scaler = false
            };
            Ejecutar(ref objCompra);
        }

        public void LeerCompra(ref ClsCompra objCompra)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "ReadCompras",
                SPName = "[dbo].[SP_ReadCompras]",
                Scaler = false
            };
            ObjDataBase.DataTable.Rows.Add("@Codigo", "15", objCompra.CodigoF);
            Ejecutar(ref objCompra);
        }

        public void PagarCompra(ref ClsCompra objCompra)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "PagarCompras",
                SPName = "[dbo].[SP_PagarCompras]",
                Scaler = false
            };
            ObjDataBase.DataTable.Rows.Add("@Codigo", "15", objCompra.CodigoF);
            Ejecutar(ref objCompra);
        }

        private void Ejecutar(ref ClsCompra objCompra)
        {
            ObjDataBase.CRUD(ref ObjDataBase);
            if (ObjDataBase.ErrorMgs == null) //Si es null no hay error
            {
                if (ObjDataBase.Scaler)
                {
                    objCompra.ValorScalar = ObjDataBase.ScalerValue; //Tipo valor escalar
                }
                else
                {
                    objCompra.DtResultado = ObjDataBase.DataSet.Tables[0];
                    //Validar si la tabla tiene un solo registro
                    if (objCompra.DtResultado.Rows.Count == 1)
                    {
                        foreach (DataRow item in objCompra.DtResultado.Rows)
                        {
                            objCompra.CodigoF = item["CodigoF"].ToString();
                            objCompra.Estado = item["Estado"].ToString();
                            objCompra.Total = int.Parse(item["Total"].ToString());
                            objCompra.Fecha = item["Fecha"].ToString();
                        }
                    }
                }
            }
            else
            {
                objCompra.MensajeError = ObjDataBase.ErrorMgs;
            }
        }
    }
}