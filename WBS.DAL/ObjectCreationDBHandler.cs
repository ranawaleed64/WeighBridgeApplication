using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WBA.BEntities;

namespace WBS.DAL
{
    public class ObjectCreationDBHandler
    {
        private SqlConnection conn;
        private string vTableDefination;
        public ObjectCreationDBHandler()
        {
            try
            {
                conn = ConnectionFactory.getSqlConnection();
                CreateWBAMSTable();
                CreateSAPDetailTable();
                CreateSAPDetailHistTable();
                CreateWBAOPDNTable();
                CreateWBAPDN1Table();
                CreateWBAPARAMSETUPTable();
                CreateWBAPARAMSETUPHISTTable();
                CreateWBAPARAMMASTERMTable();
                CreateWBAPARAMMASTERMHISTTable();
                CreateWBAPARAMMASTERDTable();
                CreateWBAPARAMMASTERDHISTTable();
                CreateWBAQUALITYDATAMTable();
                CreateWBAQUALITYDATADTable();
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private bool CheckTableExists(string TableName)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT COUNT(*) FROM PUBLIC.M_TABLES WHERE SCHEMA_NAME = '" + UserAuthorization.CompanyDB + "' AND TABLE_NAME = '" + TableName + "'";
                cmd.Connection = conn;
                cmd.CommandText = query;
                if (Convert.ToInt16(cmd.ExecuteScalar()) == 0)
                    return false;
                else
                    return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
        }
        private void CreateTable(string TableDefination)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = TableDefination;
                cmd.Connection = conn;
                cmd.CommandText = query;
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }

        }
        #region Start Code for WBAMS
        private void CreateWBAMSTable()
        {
            try
            {
                if (CheckTableExists("WBAMS") == false)
                {
                    vTableDefination = @"CREATE ROW TABLE WBAMS( MACHINELOCID VARCHAR(5) CS_STRING,
                     MACHINELOCNAME VARCHAR(30) CS_STRING,
                     SCALE1 INT CS_INT,
     SCALE2 INT CS_INT,
     PORTNAME1 VARCHAR(7) CS_STRING,
     PORTNAME2 VARCHAR(7) CS_STRING,
     MLENGTH INT CS_INT,
     STARTCHAR VARCHAR CS_STRING,
     DATABITS INT CS_INT,
     BAUDRATE INT CS_INT,
     STOPBITS INT CS_INT,
     PARITY VARCHAR(10) CS_STRING,
     USERCODE INT CS_INT,
     ADDUSER VARCHAR(50) CS_STRING,
     ADDDATE DAYDATE CS_DAYDATE,
     ADDTIME SECONDTIME CS_SECONDTIME )";

                    CreateTable(vTableDefination);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion  End Code for WBAMS
        #region Start Code for SAPDETAIL
        private void CreateSAPDetailTable()
        {
            try
            {
                if (CheckTableExists("SAPDETAIL") == false)
                {
                    vTableDefination = @"CREATE ROW TABLE SAPDETAIL ( COMPANY VARCHAR(50) CS_STRING,
	 DBUSERCODE VARCHAR(50) CS_STRING,
	 DBPASSWORD VARCHAR(50) CS_STRING,
	 SAPUSERCODE VARCHAR(50) CS_STRING,
	 SAPPASSWORD VARCHAR(50) CS_STRING,
	 APPMODE VARCHAR(30) CS_STRING DEFAULT 'Single Item',
	 SERVER VARCHAR(50) CS_STRING,
	 SDLSERVER VARCHAR(50) CS_STRING,
	 LICSERVER VARCHAR(50) CS_STRING,
	 IP VARCHAR(50) CS_STRING,
	 ATTPATH VARCHAR(500) CS_STRING,
	 ADDUSER VARCHAR(50) CS_STRING,
	 ADDDATE DAYDATE CS_DAYDATE DEFAULT CURRENT_DATE,
	 ADDTIME SECONDTIME CS_SECONDTIME DEFAULT CURRENT_TIME,
	 POSTMETHOD VARCHAR(25) CS_STRING DEFAULT 'ServiceLayer' )";

                    CreateTable(vTableDefination);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion  End Code for SapDetail
        #region Start Code for SAPDetailLHist
        private void CreateSAPDetailHistTable()
        {
            try
            {
                if (CheckTableExists("SAPDETAILHIST") == false)
                {
                    vTableDefination = @"CREATE COLUMN TABLE SAPDETAILHIST (COMPANY VARCHAR(50),
	 DBUSERCODE VARCHAR(50),
	 DBPASSWORD VARCHAR(50),
	 SAPUSERCODE VARCHAR(50),
	 SAPPASSWORD VARCHAR(50),
	 APPMODE VARCHAR(30) DEFAULT 'Single Item',
	 SERVER VARCHAR(50),
	 SDLSERVER VARCHAR(50),
	 LICSERVER VARCHAR(50),
	 IP VARCHAR(50),
	 ATTPATH VARCHAR(50),
	 ADDUSER VARCHAR(50),
	 ADDDATE DATE CS_DAYDATE DEFAULT CURRENT_DATE,
	 ADDTIME TIME CS_SECONDTIME DEFAULT CURRENT_TIME,
	 ID_COL INTEGER CS_INT GENERATED BY DEFAULT AS IDENTITY,
	 POSTMETHOD VARCHAR(25) DEFAULT 'ServiceLayer')";

                    CreateTable(vTableDefination);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion  End Code for SapDetailHist
        #region Start Code for WBAOPDN
        private void CreateWBAOPDNTable()
        {
            try
            {
                if (CheckTableExists("WBAOPDN") == false)
                {
                    vTableDefination = @"CREATE ROW TABLE WBAOPDN ( DOCNO INT CS_INT,
	 DOCDATE DAYDATE CS_DAYDATE,
	 SCALE VARCHAR(10) CS_STRING,
	 CARDCODE VARCHAR(50) CS_STRING,
	 STATUS VARCHAR(20) CS_STRING,
	 VEHICLENO VARCHAR(50) CS_STRING,
	 DRIVERNAME VARCHAR(50) CS_STRING,
     DRIVERCNIC VARCHAR(20) CS_STRING,
     DRIVERTEL VARCHAR(20) CS_STRING,
	 DRIVERADD VARCHAR(100) CS_STRING,
	 FARMERISDRIVER VARCHAR(10) CS_STRING,
	 EXP2WEIGHT DECIMAL(12, 3) CS_FIXED,
	 MANIFESTNO VARCHAR(15) CS_STRING,
	 PERTONLOG DECIMAL(12, 3) CS_FIXED,
	 TOTALLOG DECIMAL(12,  3) CS_FIXED,
	 WHEATLOADEDTON DECIMAL(12, 3) CS_FIXED,
	 CUSTOMFEE DECIMAL(12, 3) CS_FIXED,
	 TESTFEE DECIMAL(12, 3) CS_FIXED,
	 TESTINVNO VARCHAR(15) CS_STRING,
	 VEHICLEARRDATE DAYDATE CS_DAYDATE,
	 VEHICLEARRTIME SECONDTIME CS_SECONDTIME,
	 VEHICLEDISCHDATE DAYDATE CS_DAYDATE,
	 VEHICLEDISCHTIME SECONDTIME CS_SECONDTIME,
	 REMARKS1 VARCHAR(500) CS_STRING,
	 REMARKS2 VARCHAR(500) CS_STRING,
	 STATUSREMARKS VARCHAR(500) CS_STRING,
	 USERCODE INT CS_INT,
	 ADDUSER VARCHAR(50) CS_STRING,
	 ADDDATE DAYDATE CS_DAYDATE,
	 ADDTIME SECONDTIME CS_SECONDTIME,
	 UPDATEUSER VARCHAR(50) CS_STRING,
	 UPDATEDATE DAYDATE CS_DAYDATE,
	 UPDATETIME SECONDTIME CS_SECONDTIME,
	 POSTSTATUS VARCHAR(500) CS_STRING,
	 STATION VARCHAR(20) CS_STRING DEFAULT '',
	 PRIMARY KEY ( DOCNO ) ) ";

                    CreateTable(vTableDefination);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion  End Code for WBAOPDN
        #region Start Code for WBAPDN1
        private void CreateWBAPDN1Table()
        {
            try
            {
                if (CheckTableExists("WBAPDN1") == false)
                {
                    vTableDefination = @"CREATE ROW TABLE WBAPDN1 ( DOCNO INT CS_INT,
	 PONO INT CS_INT,
	 PODOCENTRY INT CS_INT,
	 LINENUM INT CS_INT,
	 ITEMCODE VARCHAR(50) CS_STRING,
	 WHSCODE VARCHAR(50) CS_STRING,
	 POQTY DECIMAL(15,6) CS_FIXED,
	 POBALQTY DECIMAL(15,6) CS_FIXED,
	 VENDORQTY DECIMAL(15,6) CS_FIXED,
	 VENDORDATE DAYDATE CS_DAYDATE,
	 GROSSWEIGHT DECIMAL(15,6) CS_FIXED,
	 TAREWEIGHT DECIMAL(15,6) CS_FIXED,
	 NETWEIGHT DECIMAL(15,6) CS_FIXED,
	 ID_COL INT CS_INT,
	 BATCHNO VARCHAR(50) CS_STRING DEFAULT '' ) ";

                    CreateTable(vTableDefination);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion  End Code for WBAPDN1
        #region Start Code for WBAPARAMSETUP
        private void CreateWBAPARAMSETUPTable()
        {
            try
            {
                if (CheckTableExists("WBAPARAMSETUP") == false)
                {
                    vTableDefination = @"CREATE COLUMN TABLE WBAPARAMSETUP
(
PARAMCODE VARCHAR(50),
PARAMNAME VARCHAR(100),
ID_COL INT generated by default as identity,
ADDUSER VARCHAR(25),
ADDDATE DATE,
ADDTIME TIME
)";

                    CreateTable(vTableDefination);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion  End Code for WBAPARAMSETUP
        #region Start Code for WBAPARAMSETUPHIST
        private void CreateWBAPARAMSETUPHISTTable()
        {
            try
            {
                if (CheckTableExists("WBAPARAMSETUPHIST") == false)
                {
                    vTableDefination = @"CREATE COLUMN TABLE WBAPARAMSETUPHIST
(
AMENDNO INT,
PARAMCODE VARCHAR(50),
PARAMNAME VARCHAR(100),
ID_COL INT,
ADDUSER VARCHAR(25),
ADDDATE DATE,
ADDTIME TIME
)";

                    CreateTable(vTableDefination);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion  End Code for WBAPARAMSETUPHIST
        #region Start Code for WBAPARAMMASTERM
        private void CreateWBAPARAMMASTERMTable()
        {
            try
            {
                if (CheckTableExists("WBAPARAMMASTERM") == false)
                {
                    vTableDefination = @"CREATE COLUMN TABLE WBAPARAMMASTERM
(
ITEMCODE VARCHAR(50),
REMARKS VARCHAR(1000),
ID_COL INT generated by default as identity,
ADDUSER VARCHAR(25),
ADDDATE DATE,
ADDTIME TIME
)";

                    CreateTable(vTableDefination);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion  End Code for WBAPARAMMASTERM
        #region Start Code for WBAPARAMMASTERMHIST
        private void CreateWBAPARAMMASTERMHISTTable()
        {
            try
            {
                if (CheckTableExists("WBAPARAMMASTERMHIST") == false)
                {
                    vTableDefination = @"CREATE TABLE WBAPARAMMASTERMHIST
(
AMENDNO INT,
ITEMCODE VARCHAR(50),
REMARKS VARCHAR(1000),
ID_COL INT,
ADDUSER VARCHAR(25),
ADDDATE DATE,
ADDTIME TIME
)";

                    CreateTable(vTableDefination);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion  End Code for WBAPARAMMASTERMHIST
        #region Start Code for WBAPARAMMASTERD
        private void CreateWBAPARAMMASTERDTable()
        {
            try
            {
                if (CheckTableExists("WBAPARAMMASTERD") == false)
                {
                    vTableDefination = @"CREATE COLUMN TABLE WBAPARAMMASTERD
(
AMENDNO INT,
ITEMCODE VARCHAR(50),
PARAMCODE VARCHAR(50),
MINVALUE VARCHAR(100),
MAXVALUE VARCHAR(100),
STDVALUE VARCHAR(100),
ID_COL INT generated by default as identity
) ";

                    CreateTable(vTableDefination);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion  End Code for WBAPARAMMASTERD
        #region Start Code for WBAPARAMMASTERDHIST
        private void CreateWBAPARAMMASTERDHISTTable()
        {
            try
            {
                if (CheckTableExists("WBAPARAMMASTERDHIST") == false)
                {
                    vTableDefination = @"CREATE TABLE WBAPARAMMASTERDHIST
(
AMENDNO INT,
ITEMCODE VARCHAR(50),
PARAMCODE VARCHAR(50),
MINVALUE VARCHAR(100),
MAXVALUE VARCHAR(100),
STDVALUE VARCHAR(100),
ID_COL INT
)";

                    CreateTable(vTableDefination);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion  End Code for WBAPARAMMASTERDHIST
        #region Start Code for WBAQUALITYDATAM
        private void CreateWBAQUALITYDATAMTable()
        {
            try
            {
                if (CheckTableExists("WBAQUALITYDATAM") == false)
                {
                    vTableDefination = @"CREATE COLUMN TABLE WBAQUALITYDATAM
(
DOCNO INT,
DOCDATE DATE,
ITEMCODE VARCHAR(50),
SAMPLEQTY DECIMAL(15,6),
FIRSTWEIGHT DECIMAL(15,6),
EXP2NDWEIGHT DECIMAL(15,6),
NETWEIGHT DECIMAL(15,6),
REMARKS VARCHAR(1000),
STATUS VARCHAR(20),
ADDUSER VARCHAR(25),
ADDDATE DATE,
ADDTIME TIME,
UPDATEUSER VARCHAR(25),
UPDATEDATE DATE,
UPDATETIME TIME,
ID_COL INT generated by default as identity
)";

                    CreateTable(vTableDefination);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion  End Code for WBAQUALITYDATAM
        #region Start Code for WBAQUALITYDATAD
        private void CreateWBAQUALITYDATADTable()
        {
            try
            {
                if (CheckTableExists("WBAQUALITYDATAD") == false)
                {
                    vTableDefination = @"CREATE TABLE WBAQUALITYDATAD
(
DOCNO INT,
PARAMCODE VARCHAR(50),
MINVALUE VARCHAR(100),
MAXVALUE VARCHAR(100),
STDVALUE VARCHAR(100),
Result VARCHAR(100),
ID_COL INT
)";

                    CreateTable(vTableDefination);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion  End Code for WBAQUALITYDATAD



        private bool CheckViewExists(string ViewName)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT COUNT(*) FROM SYS.OBJECTS WHERE OBJECT_TYPE = 'PROCEDURE' AND SCHEMA_NAME = '" + UserAuthorization.CompanyDB + "' AND OBJECT_NAME = '" + ViewName + "'";
                cmd.Connection = conn;
                cmd.CommandText = query;
                if (Convert.ToInt16(cmd.ExecuteScalar()) == 0)
                    return false;
                else
                    return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
        }
    }
}
