using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace ClsAccesoDatos
{
    public class ClsDataBase
    {
        #region variables privadas
        private  SqlConnection _connection;
        private  SqlCommand _command;
        private  SqlParameter _parameters;
        private SqlDataAdapter _adapter;
        private DataTable _dataTable;
        private DataSet _dataSet;
        private string _tableName, _SPName, _ErrorMgs, _ScalerValue, _DBName;
        private bool _Scaler;


        #endregion

        #region variables publicas

        public SqlConnection Connection { get => _connection; set => _connection = value; }
        public SqlCommand Command { get => _command; set => _command = value; }
        public SqlParameter Parameters { get => _parameters; set => _parameters = value; }
        public SqlDataAdapter Adapter { get => _adapter; set => _adapter = value; }
        public DataTable DataTable { get => _dataTable; set => _dataTable = value; }
        public DataSet DataSet { get => _dataSet; set => _dataSet = value; }
        public string TableName { get => _tableName; set => _tableName = value; }
        public string SPName { get => _SPName; set => _SPName = value; }
        public string ErrorMgs { get => _ErrorMgs; set => _ErrorMgs = value; }
        public string ScalerValue { get => _ScalerValue; set => _ScalerValue = value; }
        public bool Scaler { get => _Scaler; set => _Scaler = value; }
        public string DBName { get => _DBName; set => _DBName = value; }
        #endregion


        #region constructores
        public ClsDataBase() {

            DataTable = new DataTable("SP");
            DataTable.Columns.Add("Nombre");
            DataTable.Columns.Add("TipoDato");
            DataTable.Columns.Add("Valor");
            DBName = "DBMenuMaster";
        }
        

        #endregion

        #region Metodos privados
        private void CrearConexion(ref ClsDataBase ObjDataBase)
        {
            switch(ObjDataBase.DBName)
            {
                case "DBMenuMaster":
                    ObjDataBase.Connection = new SqlConnection(AccesoDatos.Properties.Settings.Default.StrConn);
                    break;
                default:
                    break;
            }
        }

        private void ValidarConexionDB(ref ClsDataBase objDataBase)
        {
            if (objDataBase.Connection.State == ConnectionState.Closed)
            {

                objDataBase.Connection.Open();
            }
            else
            {
                objDataBase.Connection.Close();
                objDataBase.Connection.Dispose();
            }

        }
        private void AgregarParametros(ref ClsDataBase ObjDataBase)
        {
            if (ObjDataBase.DataTable != null)
            {
                SqlDbType TipoDatoSQL = new SqlDbType();
                foreach (DataRow item in ObjDataBase.DataTable.Rows)
                {
                    switch (item[1])
                    {
                        case "1":
                            TipoDatoSQL = SqlDbType.Bit;
                            break;
                        case "2":
                            TipoDatoSQL = SqlDbType.TinyInt;
                            break;
                        case "3":
                            TipoDatoSQL = SqlDbType.SmallInt;
                            break;
                        case "4":
                            TipoDatoSQL = SqlDbType.Int;
                            break;
                        case "5":
                            TipoDatoSQL = SqlDbType.BigInt;
                            break;
                        case "6":
                            TipoDatoSQL = SqlDbType.Decimal;
                            break;
                        case "7":
                            TipoDatoSQL = SqlDbType.SmallMoney;
                            break;
                        case "8":
                            TipoDatoSQL = SqlDbType.Money;
                            break;
                        case "9":
                            TipoDatoSQL = SqlDbType.Float;
                            break;
                        case "10":
                            TipoDatoSQL = SqlDbType.Real;
                            break;
                        case "11":
                            TipoDatoSQL = SqlDbType.Date;
                            break;
                        case "12":
                            TipoDatoSQL = SqlDbType.Time;
                            break;
                        case "13":
                            TipoDatoSQL = SqlDbType.SmallDateTime;
                            break;
                        case "14":
                            TipoDatoSQL = SqlDbType.Char;
                            break;
                        case "15":
                            TipoDatoSQL = SqlDbType.VarChar;
                            break;
                        case "16":
                            TipoDatoSQL = SqlDbType.NVarChar;
                            break;
                        default:
                            break;
                    }
                    if (ObjDataBase.Scaler)
                    {
                        if (item[2].ToString().Equals(string.Empty))
                        {
                            ObjDataBase.Command.Parameters.Add(item[0].ToString(), TipoDatoSQL).Value = DBNull.Value;
                        }
                        else
                        {
                            ObjDataBase.Command.Parameters.Add(item[0].ToString(), TipoDatoSQL).Value = item[2].ToString();
                        }

                    }
                    else
                    {
                        if (item[2].ToString().Equals(string.Empty))
                        {
                            ObjDataBase.Adapter.SelectCommand.Parameters.Add(item[0].ToString(), TipoDatoSQL).Value = DBNull.Value;
                        }
                        else
                        {
                            ObjDataBase.Adapter.SelectCommand.Parameters.Add(item[0].ToString(), TipoDatoSQL).Value = item[2].ToString();
                        }
                    }
                }
            }
        }
        private void PrepararConexionDB(ref ClsDataBase objDataBase)
        {
            CrearConexion(ref objDataBase);
            ValidarConexionDB(ref objDataBase);

        }
        private void EjecutarDataAdapter(ref ClsDataBase objDataBase)
        {
            try
            {
                PrepararConexionDB(ref objDataBase);
                objDataBase.Adapter = new SqlDataAdapter(objDataBase.SPName, objDataBase.Connection);
                objDataBase.Adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                AgregarParametros(ref objDataBase);
                objDataBase.DataSet = new DataSet();
                objDataBase.Adapter.Fill(objDataBase.DataSet, objDataBase.TableName);

            }
            catch (Exception ex)
            {
                objDataBase.ErrorMgs = ex.Message.ToString();
            }
            finally
            {
                if (objDataBase.Connection.State == ConnectionState.Open)
                {
                    ValidarConexionDB(ref objDataBase);
                }
            }
        }
        private void EjecutarCommand(ref ClsDataBase ObjDataBase)
        {
            try
            {
                PrepararConexionDB(ref ObjDataBase);
                ObjDataBase.Command = new SqlCommand(ObjDataBase.SPName, ObjDataBase.Connection)
                {
                    CommandType = CommandType.StoredProcedure,
                };
                AgregarParametros(ref ObjDataBase);
                if (ObjDataBase.Scaler)
                {
                    ObjDataBase.ScalerValue = ObjDataBase.Command.ExecuteScalar().ToString().Trim();
                }
                else
                {
                    ObjDataBase.Command.ExecuteNonQuery().ToString().Trim();
                }
            }
            catch (Exception ex)
            {
                ObjDataBase.ErrorMgs = ex.Message.ToString();
            }
            finally
            {
                if (ObjDataBase.Connection.State == ConnectionState.Open)
                {
                    ValidarConexionDB(ref ObjDataBase);
                }
            }
        }
        #endregion

        #region Metodos Publicos    
        public void CRUD(ref ClsDataBase ObjDataBase)
        {
            if (ObjDataBase.Scaler)
            {
                EjecutarCommand(ref ObjDataBase);
            }
            else
            {
                EjecutarDataAdapter(ref ObjDataBase);
            }

        }
        #endregion
    }
}
