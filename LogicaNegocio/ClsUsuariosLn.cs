using ClsAccesoDatos;
using Entidades;
using System.Data;

namespace LogicaNegocio
{
    public class ClsUsuariosLn
    {
        #region Variables Privadas
        private ClsDataBase ObjDataBase = null;
        #endregion

        #region Metodos
        public void Usuarios(ref ClsUsuario objUsuario)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "Usuario",
                SPName = "[dbo].[SP_IndexUsuario]",
                Scaler = false,
            };
            Ejecutar(ref objUsuario);
        }
        public void Buscar(ref ClsUsuario objUsuario)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "Usuario",
                SPName = "[dbo].[SP_FindUser]",
                Scaler = false,
            };
            ObjDataBase.DataTable.Rows.Add(@"@User", "15", objUsuario.User);
            Ejecutar(ref objUsuario);
        }

        public void ValidarUsuario(ref ClsUsuario objUsuario)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "Usuario",
                SPName = "[dbo].[SP_ValidarUsuario]",
                Scaler = false,
            };
            ObjDataBase.DataTable.Rows.Add(@"@UserU", "15", objUsuario.User);
            ObjDataBase.DataTable.Rows.Add(@"@Pass", "15", objUsuario.Password);
            Ejecutar(ref objUsuario);
        }

        public void CrearUsurios(ref ClsUsuario objUsuario)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "Usuario",
                SPName = "[dbo].[SP_CrearUsuario]",
                Scaler = true,
            };
            ObjDataBase.DataTable.Rows.Add(@"@Nombre", "15", objUsuario.Nombre);
            ObjDataBase.DataTable.Rows.Add(@"@UserU", "15", objUsuario.User);
            ObjDataBase.DataTable.Rows.Add(@"@pass", "15", objUsuario.Password);
            ObjDataBase.DataTable.Rows.Add(@"@Email", "15", objUsuario.Email);
            ObjDataBase.DataTable.Rows.Add(@"@TipoU", "15", objUsuario.TipoUsuario);
            Ejecutar(ref objUsuario);
        }

        public void BorrarUsuarios(ref ClsUsuario objUsuario)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "Usuario",
                SPName = "[dbo].[SP_BorrarUsuario]",
                Scaler = true,
            };
            ObjDataBase.DataTable.Rows.Add(@"@Nombre", "15", objUsuario.Nombre);
            ObjDataBase.DataTable.Rows.Add(@"@UserU", "15", objUsuario.User);
            Ejecutar(ref objUsuario);
        }

        public void BuscarUsuario(ref ClsUsuario objUsuario)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "Usuario",
                SPName = "[dbo].[SP_ReadUsuario]",
                Scaler = false,
            };
            ObjDataBase.DataTable.Rows.Add(@"@Nombre", "15", objUsuario.Nombre);
            Ejecutar(ref objUsuario);
        }

        public void editarUsuario(ref ClsUsuario objUsuario)
        {
            ObjDataBase = new ClsDataBase()
            {
                TableName = "Usuario",
                SPName = "[dbo].[SP_UpdateUsuario]",
                Scaler = true,
            };
            ObjDataBase.DataTable.Rows.Add(@"@id", "4", objUsuario.IdUsuario);
            ObjDataBase.DataTable.Rows.Add(@"@Nombre", "15", objUsuario.Nombre);
            ObjDataBase.DataTable.Rows.Add(@"@UserU", "15", objUsuario.User);
            ObjDataBase.DataTable.Rows.Add(@"@pass", "15", objUsuario.Password);
            ObjDataBase.DataTable.Rows.Add(@"@Email", "15", objUsuario.Email);
            ObjDataBase.DataTable.Rows.Add(@"@TipoU", "15", objUsuario.TipoUsuario);
            Ejecutar(ref objUsuario);
        }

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

        #endregion
    }
}
