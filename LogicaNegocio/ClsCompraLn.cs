using Entidades;
using ClsAccesoDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
