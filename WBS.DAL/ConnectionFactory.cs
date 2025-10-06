using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WBA.BEntities;

namespace WBS.DAL
{
    public class ConnectionFactory
    {
        public static SqlConnection getSqlConnection()
        {
            try
            {
                SqlConnection _connection = new SqlConnection();
                //_connection.ConnectionString = @"Data Source=192.168.20.3;Initial Catalog=TEST_AMC;UID=akbar;PWD=mabrooka@9211;";
                //_connection.ConnectionString = @"Data Source=WIN-97LBCNM27VT;Initial Catalog=TEST_AMC;UID=dev;PWD=Bl@2O24;";
                _connection.ConnectionString = @"Data Source="+UserAuthorization.AppServer+@";Initial Catalog="+UserAuthorization.AppCompanyDB+@";UID="+UserAuthorization.AppDbUserName+@";PWD="+UserAuthorization.AppDbPassword+@";";
                return _connection;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
