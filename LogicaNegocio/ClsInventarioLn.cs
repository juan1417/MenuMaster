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
    public class ClsInventarioLn
    {
        private ClsDataBase ObjDataBase = null;

        public void IndexInventario(ref ClsInventario objInventario)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "InventarioProductos",
                SPName = "[dbo].[SP_indexInventario]",
                Scaler = false
            };
            Ejecutar(ref objInventario);
        }

        public void EditarInventario(ref ClsInventario objInventario)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "InventarioProductos",
                SPName = "[dbo].[SP_editarInventario]",
                Scaler = true
            };
            ObjDataBase.DataTable.Rows.Add(@"@Nombre", "15", objInventario.NombreP);
            ObjDataBase.DataTable.Rows.Add(@"@descripcion", "15", objInventario.Descripcion);
            ObjDataBase.DataTable.Rows.Add(@"cantidad", "4", objInventario.Cantidad);
            Ejecutar(ref objInventario);
        }

        public void BuscarInventario(ref ClsInventario objInventario)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "InventarioProductos",
                SPName = "[dbo].[SP_buscarInventario]",
                Scaler = true
            };
            ObjDataBase.DataTable.Rows.Add(@"@Nombre", "15", objInventario.NombreP);
            Ejecutar(ref objInventario);
        }

        public void BorrarInventario(ref ClsInventario objInventario)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "InventarioProductos",
                SPName = "[dbo].[SP_deleteInventario]",
                Scaler = true
            };
            ObjDataBase.DataTable.Rows.Add(@"@Nombre", "15", objInventario.NombreP);
            Ejecutar(ref objInventario);
        }

        private void Ejecutar(ref ClsInventario objInventario)
        {
            ObjDataBase.CRUD(ref ObjDataBase);
            if (ObjDataBase.ErrorMgs == null) //Si es null no hay error
            {
                if (ObjDataBase.Scaler)
                {
                    objInventario.ValorScalar = ObjDataBase.ScalerValue; //Tipo valor escalar
                }
                else
                {
                    objInventario.DtResultado = ObjDataBase.DataSet.Tables[0];
                    //Validar si la tabla tiene un solo registro
                    if (objInventario.DtResultado.Rows.Count == 1)
                    {
                        foreach (DataRow item in objInventario.DtResultado.Rows)
                        {

                            objInventario.NombreP = item["NombreP"].ToString();
                            objInventario.Descripcion = item["Descripcion"].ToString();
                            objInventario.Cantidad = int.Parse(item["cantidad"].ToString());

                        }
                    }
                }
            }
            else
            {
                objInventario.MensajeError = ObjDataBase.ErrorMgs;
            }

        }
    }
}