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
        ClsDataBase ObjDataBase = null;

        private void Ejecutar(ref ClsUsuario objUsuario)
        {
            ObjDataBase.CRUD(ref ObjDataBase);
            if (ObjDataBase.ErrorMgs == null) //Si es null no hay error
            {
                if (ObjDataBase.Scaler)
                {
                    objUsuario.ValorScalar = ObjDataBase.ScalerValue; //Tipo valor escalar
                }
                else
                {
                    objUsuario.DtResultado = ObjDataBase.DataSet.Tables[0];
                    //Validar si la tabla tiene un solo registro
                    if (objUsuario.DtResultado.Rows.Count == 1)
                    {
                        foreach (DataRow item in objUsuario.DtResultado.Rows)
                        {

                            objUsuario.Nombre = item["NombreU"].ToString();
                            objUsuario.User = item["UserU"].ToString();
                            objUsuario.Password = item["Pass"].ToString();
                            objUsuario.Email = item["Email"].ToString();
                            objUsuario.TipoUsuario = item["TipoU"].ToString();

                        }
                    }
                }
            }
            else
            {
                objUsuario.MensajeError = ObjDataBase.ErrorMgs;
            }
        }

    }
}
