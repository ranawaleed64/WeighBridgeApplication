using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WBA.BEntities;
using System.Data;
using System.Data.SqlClient;

namespace WBS.DAL
{
    public class WBSetupDBHandler
    {
        private SqlConnection conn;
        public WBSetupDBHandler()
        {
            try
            {
                conn = ConnectionFactory.getSqlConnection();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsertWBSetup(clsWBSetupDO ObjWB)
        {
            //SqlTransaction tr;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"USP_INSERTWBMACHINESETUP";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@WBLOCID", SqlDbType.VarChar, 5)).Value = ObjWB.WBLocation;
                cmd.Parameters.Add(new SqlParameter("@WBLOCNAME", SqlDbType.VarChar, 30)).Value = ObjWB.WBLocName;
                cmd.Parameters.Add(new SqlParameter("@SCALE1", SqlDbType.Int, 3)).Value = ObjWB.Scale1;
                cmd.Parameters.Add(new SqlParameter("@SCALE2", SqlDbType.Int, 3)).Value = ObjWB.Scale2;
                cmd.Parameters.Add(new SqlParameter("@PORTNAME1", SqlDbType.VarChar, 6)).Value = ObjWB.PortName1;
                cmd.Parameters.Add(new SqlParameter("@PORTNAME2", SqlDbType.VarChar, 6)).Value = ObjWB.PortName2;
                cmd.Parameters.Add(new SqlParameter("@MLENGTH", SqlDbType.Int, 9)).Value = ObjWB.vLength;
                cmd.Parameters.Add(new SqlParameter("@STARTCHAR", SqlDbType.VarChar, 1)).Value = ObjWB.StartChar;
                cmd.Parameters.Add(new SqlParameter("@DATABITS", SqlDbType.Int, 9)).Value = ObjWB.DataBits;
                cmd.Parameters.Add(new SqlParameter("@BAUDRATE", SqlDbType.Int, 9)).Value = ObjWB.BaudRate;
                cmd.Parameters.Add(new SqlParameter("@STOPBITS", SqlDbType.Int, 9)).Value = ObjWB.StopBits;
                cmd.Parameters.Add(new SqlParameter("@PARITY", SqlDbType.VarChar, 10)).Value = ObjWB.Parity;
                cmd.Parameters.Add(new SqlParameter("@USERCODE", SqlDbType.Int, 11)).Value = ObjWB.UserCode;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.VarChar, 50)).Value = ObjWB.AddUser;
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

        public void UpdateUserRight(string user_Code, List<clsRights> lst)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"USP_UPDATEWBAUSERRIGHTS";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@USER_CODE", SqlDbType.VarChar, 50)).Value = user_Code;
                SqlParameter pFormName = new SqlParameter("@FORMNAME", SqlDbType.VarChar, 100);
                cmd.Parameters.Add(pFormName);
                SqlParameter pAuthType = new SqlParameter("@AUTHTYPE", SqlDbType.VarChar, 50);
                cmd.Parameters.Add(pAuthType);
                foreach (clsRights r in lst)
                {
                    pFormName.Value = r.FormName;
                    pAuthType.Value = r.AuthType;
                    cmd.ExecuteNonQuery();
                }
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

        public void DeleteReport(string reportName)
        {
            SqlTransaction tr = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                tr = conn.BeginTransaction();
                cmd.Transaction = tr;                
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.CommandText = "DELETE FROM WBSREPORTNAMES WHERE reportname = '" + reportName + "'";
                cmd.ExecuteNonQuery();
                tr.Commit();
            }
            catch (Exception ex)
            {
                tr.Rollback();
                throw ex;
            }
            finally
            {
                conn.Close();
            }

        }

        public void UpdateUserLayoutSetting(string AddUser,string user_Code, List<clsUserLayoutSetting> lst)
        {
            SqlTransaction tr = null;
            try
            {
                string deleteditems = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                tr = conn.BeginTransaction();
                cmd.Transaction = tr;
                cmd.CommandText = @"USP_UPDATEUSERLAYOUTSETTING";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.VarChar, 50)).Value = AddUser;
                cmd.Parameters.Add(new SqlParameter("@USERCODE", SqlDbType.VarChar, 50)).Value = user_Code;
                SqlParameter pFormName = new SqlParameter("@FORMNAME", SqlDbType.VarChar, 100);
                cmd.Parameters.Add(pFormName);
                SqlParameter pLayoutName = new SqlParameter("@LAYOUTNAME", SqlDbType.VarChar, 100);
                cmd.Parameters.Add(pLayoutName);
                SqlParameter pItemCode = new SqlParameter("@ITEMCODE", SqlDbType.VarChar, 50);
                cmd.Parameters.Add(pItemCode);
                SqlParameter pCardCode = new SqlParameter("@CARDCODE", SqlDbType.VarChar, 50);
                cmd.Parameters.Add(pCardCode);
                SqlParameter pId_Col = new SqlParameter("@IID_Col", SqlDbType.Int, 11);
                pId_Col.Direction = ParameterDirection.InputOutput;
                cmd.Parameters.Add(pId_Col);
                foreach (clsUserLayoutSetting r in lst)
                {
                    pFormName.Value = r.FormName;
                    pLayoutName.Value = r.LayoutName;
                    pItemCode.Value = r.ItemCode;
                    pCardCode.Value = r.CardCode;
                    pId_Col.Value = r.Id_Col;
                    cmd.ExecuteNonQuery();
                    deleteditems = deleteditems + Convert.ToString(cmd.Parameters["@IID_Col"].Value) + ",";
                }
                deleteditems = deleteditems + "0";
                cmd.Parameters.Clear();
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.CommandText = "DELETE FROM WBAUSERLAYOUTSET WHERE USERCODE = '" + user_Code + "' AND IID_COL NOT IN (" + deleteditems + ")";
                cmd.ExecuteNonQuery();
                tr.Commit();
            }
            catch (Exception ex)
            {
                tr.Rollback();
                throw ex;
            }
            finally
            {
                conn.Close();
            }
        }

        public DataTable GetWBAUserLayoutSetting(string userCode)
        {
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT d.*,ISNULL(o.""ItemName"",'') ITEMNAME,ISNULL(c.""CardName"",'') CARDNAME FROM WBAUSERLAYOUTSET d 
                                 LEFT JOIN OITM o ON d.ITEMCODE = o.""ItemCode""
                                 LEFT JOIN OCRD c ON d.CARDCODE = c.""CardCode""
                                 WHERE d.USERCODE = '" + userCode + @"' ORDER BY d.IID_COL";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("dtLayout");
                hada.Fill(dt);
                return dt;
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

        public DataTable GetWBARights(string User_Code, string ModuleName, string Category, string FormName)
        {
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT m.MODULENAME,m.CATEGORY,m.FORMNAME,ISNULL((SELECT d.AUTHTYPE FROM WBAUSERAUTHORIZATION d 
                                 WHERE d.FORMNAME = m.FORMNAME AND d.USER_CODE = '"+User_Code+ @"'),'NA') AS AUTHTYPE FROM VW_WBAAUTHFORMS m 
                                 WHERE m.MODULENAME LIKE '%" + ModuleName+ @"%' AND m.CATEGORY LIKE '%" + Category + @"%'
                                 AND UPPER(FORMNAME) LIKE '%" + FormName + @"%' ORDER BY m.ID_COL";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("dtRights");
                hada.Fill(dt);
                return dt;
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

        public DataTable GetWBAUserList()
        {
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT USER_CODE,U_NAME FROM OUSR WHERE SUPERUSER = 'N' AND ISNULL(U_WBAPASSWD,'') <> '' ORDER BY U_NAME";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("dtUsers");
                hada.Fill(dt);
                return dt;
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

        public DataTable GetWBAAllUserList()
        {
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT USER_CODE,U_NAME FROM OUSR WHERE ISNULL(U_WBAPASSWD,'') <> '' ORDER BY U_NAME";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("dtUsers");
                hada.Fill(dt);
                return dt;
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
        public DataTable GetWBAFormsForPrintLayout()
        {
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT ""FldValue"",""Descr"" FROM UFD1 WHERE ""TableID"" = '@OWPR'
                                 AND ""FldValue"" IN(SELECT DISTINCT ""U_Document"" FROM ""@OWPR"")";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("dtForms");
                hada.Fill(dt);
                return dt;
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

        public DataTable GetWBALayoutForPrintLayout(string FormName)
        {
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT  ""Name"" FROM ""@OWPR"" WHERE ""U_Document"" = '"+ FormName + "'";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("dtLayouts");
                hada.Fill(dt);
                return dt;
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

        public DataTable GetReportNames()
        {
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT REPORTNAME FROM WBSREPORTNAMES ORDER BY REPORTNAME";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("REPORTDATA");
                hada.Fill(dt);
                return dt;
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

        public void InsertReportName(string reportName)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"USP_INSERTREPORTNAMES";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@REPORTNAME", SqlDbType.VarChar, 100)).Value = reportName;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.VarChar, 30)).Value = UserAuthorization.AddUser;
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

        public void InsertSAPDetail()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;                
                conn.Open();
                cmd.CommandText = @"USP_INSERTSAPDETAIL";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@COMPANY", SqlDbType.VarChar, 50)).Value = UserAuthorization.CompanyDB;
                cmd.Parameters.Add(new SqlParameter("@DBUSERCODE", SqlDbType.VarChar, 50)).Value = UserAuthorization.DbUserName;
                cmd.Parameters.Add(new SqlParameter("@DBPASSWORD", SqlDbType.VarChar, 50)).Value = UserAuthorization.DbPassword;
                cmd.Parameters.Add(new SqlParameter("@SAPUSERCODE", SqlDbType.VarChar, 50)).Value = UserAuthorization.SAPUserName;
                cmd.Parameters.Add(new SqlParameter("@SAPPASSWORD", SqlDbType.VarChar, 50)).Value = UserAuthorization.SAPPassword;
                cmd.Parameters.Add(new SqlParameter("@APPMODE", SqlDbType.VarChar, 30)).Value = UserAuthorization.AppMode;
                cmd.Parameters.Add(new SqlParameter("@SERVER", SqlDbType.VarChar, 50)).Value = UserAuthorization.Server;
                cmd.Parameters.Add(new SqlParameter("@SLDSERVER", SqlDbType.VarChar, 50)).Value = UserAuthorization.SLDServer;
                cmd.Parameters.Add(new SqlParameter("@LICSERVER", SqlDbType.VarChar, 50)).Value = UserAuthorization.LicenseServer;
                cmd.Parameters.Add(new SqlParameter("@IP", SqlDbType.VarChar, 50)).Value = UserAuthorization.IP;
                cmd.Parameters.Add(new SqlParameter("@ATTPATH", SqlDbType.VarChar, 500)).Value = UserAuthorization.ReportPath;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.VarChar, 50)).Value = UserAuthorization.AddUser;
                cmd.Parameters.Add(new SqlParameter("@POSTMETHOD", SqlDbType.VarChar, 30)).Value = UserAuthorization.PostMethod;
                cmd.Parameters.Add(new SqlParameter("@QCREQUIRED", SqlDbType.VarChar, 3)).Value = UserAuthorization.QCRequired;
                cmd.Parameters.Add(new SqlParameter("@SOTARGETDOC", SqlDbType.VarChar, 25)).Value = UserAuthorization.SOTargetDocument;
                cmd.Parameters.Add(new SqlParameter("@CHANGEQC", SqlDbType.VarChar, 3)).Value = UserAuthorization.ChangeQC;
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

        public DataTable checkWBLocID(string WBLID)
        {
            try
            {
                
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM WBAMS x WHERE MACHINELOCNAME='" + WBLID + "'";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("WBSETUPDATA");
                hada.Fill(dt);
                return dt;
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
        public DataTable GetSAPDetail()
        {
            try
            {                
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM SAPDETAIL";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("SAPDETAIL");
                hada.Fill(dt);
                return dt;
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

