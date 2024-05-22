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
    public class ClsMenuLn
    {
        private ClsDataBase ObjDataBase = null;

        public void IndexMenu(ref ClsMenus objMenu)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "Menus",
                SPName = "[dbo].[SP_IndexMenu]",
                Scaler = false,
            };
            Ejecutar(ref objMenu);
        }

        private void Ejecutar(ref ClsMenus objMenu)
        {
            ObjDataBase.CRUD(ref ObjDataBase);
            if (ObjDataBase.ErrorMgs == null) //Si es null no hay error
            {
                if (ObjDataBase.Scaler)
                {
                    objMenu.ValorScalar = ObjDataBase.ScalerValue; //Tipo valor escalar
                }
                else
                {
                    objMenu.DtResultado = ObjDataBase.DataSet.Tables[0];
                    //Validar si la tabla tiene un solo registro
                    if (objMenu.DtResultado.Rows.Count == 1)
                    {
                        foreach (DataRow item in objMenu.DtResultado.Rows)
                        {

                            objMenu.NombreM = item["NombreM"].ToString();
                            objMenu.Descripcion = item["Descripcion"].ToString();
                            objMenu.Precio = double.Parse(item["Precio"].ToString());
                            objMenu.Categoria = item["Categoria"].ToString();
                            objMenu.ImgM = item["ImgM"].ToString();
                        }
                    }
                }
            }
            else
            {
                objMenu.MensajeError = ObjDataBase.ErrorMgs;
            }
        }
    }
}