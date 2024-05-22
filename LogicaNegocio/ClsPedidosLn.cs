using ClsAccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio
{
    public class ClsPedidosLn
    {
        private ClsDataBase ObjDataBase = null;

        public void IndexPedidos(ref ClsPedidos objPedido)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "Pedidos",
                SPName = "[dbo].[SP_IndexPedidos]",
                Scaler = false
            };
            Ejecutar(ref objPedido);
        }

        public void EnviarPedidos(ref ClsPedidos objPedido)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "Pedidos",
                SPName = "[dbo].[SP_EnviarPedido]",
                Scaler = true
            };
            ObjDataBase.DataTable.Rows.Add(@"@idMenu", "4", objPedido.IdM);
            ObjDataBase.DataTable.Rows.Add(@"@cantidad", "4", objPedido.Cantidad);
            ObjDataBase.DataTable.Rows.Add(@"@Precio", "8", objPedido.PreicoTotal);
            Ejecutar(ref objPedido);
        }

        public void RealizarPedido(ref ClsPedidos objPedido)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "Pedidos",
                SPName = "[dbo].[SP_RealizarPedidos]",
                Scaler = true
            };
            ObjDataBase.DataTable.Rows.Add(@"@CodigoP", "15", objPedido.CodigoP);
            Ejecutar(ref objPedido);
        }

        public void EntregarPedido(ref ClsPedidos objPedido) 
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "Pedidos",
                SPName = "[dbo].[SP_EntregarPedidos]",
                Scaler = true
            };
            ObjDataBase.DataTable.Rows.Add(@"@CodigoP", "15", objPedido.CodigoP);
            Ejecutar(ref objPedido);
        }

        private void Ejecutar(ref ClsPedidos objPedido)
        {
            ObjDataBase.CRUD(ref ObjDataBase);
            if (ObjDataBase.ErrorMgs == null) //Si es null no hay error
            {
                if (ObjDataBase.Scaler)
                {
                    objPedido.ValorScalar = ObjDataBase.ScalerValue; //Tipo valor escalar
                }
                else
                {
                    objPedido.DtResultado = ObjDataBase.DataSet.Tables[0];
                    //Validar si la tabla tiene un solo registro
                    if (objPedido.DtResultado.Rows.Count == 1)
                    {
                        foreach (DataRow item in objPedido.DtResultado.Rows)
                        {

                            objPedido.CodigoP = item["CodigoP"].ToString();
                            objPedido.IdM = int.Parse(item["IDM"].ToString());
                            objPedido.Cantidad = int.Parse(item["Cantidad"].ToString());
                            objPedido.PreicoTotal = double.Parse(item["PrecioTotal"].ToString());
                            objPedido.Estado = item["Estado"].ToString();

                        }
                    }
                }
            }
            else
            {
                objPedido.MensajeError = ObjDataBase.ErrorMgs;
            }
        }
    }
}
