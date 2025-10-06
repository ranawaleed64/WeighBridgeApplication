using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WBA.BEntities;

namespace WBS.DAL
{
    public class AuthenticationDBHandler
    {
        private SqlConnection conn;
        public AuthenticationDBHandler()
        {
            conn = ConnectionFactory.getSqlConnection();
        }

        public int IsAuthenticated(string userCode, string password)
        {
            try
            {
                conn = ConnectionFactory.getSqlConnection();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"SELECT COUNT(*) FROM OUSR WHERE USER_CODE = @UserCode AND U_WBAPASSWD = @Password";
                cmd.Parameters.Add(new SqlParameter("@UserCode", SqlDbType.VarChar, 50)).Value = userCode;
                cmd.Parameters.Add(new SqlParameter("@Password", SqlDbType.VarChar, 20)).Value = password;
                int UserCode = Convert.ToInt16(cmd.ExecuteScalar());
                return UserCode;                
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

        public void UpdateLicenseKey(string sLicKey)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"UPDATE XSLK SET ""XSKEY""=@XxkeyId WHERE XSAID = @XAId";

                cmd.Parameters.Add(new SqlParameter("@XxkeyId", SqlDbType.VarChar,1000)).Value = sLicKey ;
                cmd.Parameters.Add(new SqlParameter("@XAId", SqlDbType.VarChar, 5)).Value = "WB";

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

        public string GetUserStation(string userCode)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"SELECT U_STATION FROM OUSR WHERE USER_CODE = @UserCode";
                cmd.Parameters.Add(new SqlParameter("@UserCode", SqlDbType.VarChar, 50)).Value = userCode;
                return Convert.ToString(cmd.ExecuteScalar());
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

        public int CheckActiveLicenseCount()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"SELECT COUNT(*) FROM WBAUL WHERE ""LoggedIn""=1";

                int vActiveLogCount = Convert.ToInt16(cmd.ExecuteScalar());
                return vActiveLogCount;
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

        public List<string> GetAllStation()
        {
            try
            {
                List<string> lst = new List<string>();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"SELECT d.""FldValue"" FROM CUFD m INNER JOIN UFD1 d ON m.""TableID"" = d.""TableID""
                                   AND m.""FieldID"" = d.""FieldID"" WHERE m.""TableID"" = 'OUSR' AND m.""AliasID"" = 'STATION' ORDER BY d.""FldValue""";
                SqlDataReader reader = cmd.ExecuteReader();
                while(reader.Read())
                {
                    lst.Add(Convert.ToString(reader["FldValue"]));
                }
                return lst;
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

        public void UpdateComapnyDB(string company)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"USP_UPDATECOMPANYDB";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Company", SqlDbType.VarChar, 100)).Value = company;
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

        public string GetAuthenticationType(string formName)
        {
            try
            {
                if (UserAuthorization.SuperUser == "Y")
                    return "FA";
                else
                {
                    try
                    {
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = conn;
                        conn.Open();
                        cmd.CommandText = @"SELECT ISNULL((SELECT MAX(d.AUTHTYPE) FROM WBAUSERAUTHORIZATION d WHERE d.FORMNAME = '"+formName+@"' AND d.USER_CODE = '"+UserAuthorization.AddUser+@"'),'NA') AS AUTHTYPE";
                        return Convert.ToString(cmd.ExecuteScalar());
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
            catch (Exception ex)
            {
                throw ex;
            }            
        }

        public string getHanaLicenseKey()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"SELECT HARDWARE_KEY FROM M_LICENSE";
                
                return Convert.ToString(cmd.ExecuteScalar());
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

        public string getAppProductKey(string vAppCode)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"SELECT XSKEY FROM XSLK WHERE XSAID = @APPID";
                cmd.Parameters.Add(new SqlParameter("@APPID", SqlDbType.VarChar, 30)).Value = vAppCode;
                return Convert.ToString(cmd.ExecuteScalar());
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
    

        public void UpdateLoginStatus(string userCode, int logStatus)
        {
            try
            {
                DateTime vCurrentDate = DateTime.Now;

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                if (logStatus == 1)
                    cmd.CommandText = @"UPDATE WBAUL SET ""LoggedIn""=@LogStat,""LogInDate""=@CDate,""LogInTime""=@CTime WHERE USER_CODE = @USERCODE";
                else
                    cmd.CommandText = @"UPDATE WBAUL SET ""LoggedIn""=@LogStat,""LogOutDate""=@CDate,""LogOutTime""=@CTime WHERE USER_CODE = @USERCODE";

                cmd.Parameters.Add(new SqlParameter("@LogStat", SqlDbType.Int)).Value = logStatus;
                cmd.Parameters.Add(new SqlParameter("@CDate", SqlDbType.Date)).Value = vCurrentDate;
                cmd.Parameters.Add(new SqlParameter("@CTime", SqlDbType.Time)).Value = vCurrentDate.ToString("hh:mm:ss");
                cmd.Parameters.Add(new SqlParameter("@USERCODE", SqlDbType.VarChar, 50)).Value = userCode;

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

        public void UnlockAllLockedRecords(string userCode)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"USP_UNLOCKALLLOCKRECORD";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@LCKUSER", SqlDbType.VarChar, 25)).Value = userCode;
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

        public void InsertNewUserinLog(string userName)
        {
            try
            {


                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"SELECT COUNT(*) FROM WBAUL WHERE ""USER_CODE""=@UserCode";
                cmd.Parameters.Add(new SqlParameter("@USERCODE", SqlDbType.NVarChar, 25)).Value = userName;

                int vUserExist = Convert.ToInt16(cmd.ExecuteScalar());
                if (vUserExist == 0)
                {
                    cmd.CommandText = @"Insert INTO WBAUL(USER_CODE) Values(?)";
                    cmd.Parameters.Add(new SqlParameter("@USERCODE", SqlDbType.NVarChar, 25)).Value = userName;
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

        public void GetSAPDetail(string station)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT SERVER,SDLSERVER,LICSERVER,IP,ATTPATH,COMPANY,DBUSERCODE,DBPASSWORD,
                                 SAPUSERCODE,SAPPASSWORD,APPMODE,POSTMETHOD,QCREQUIRED,SOTARGETDOC,CHANGEQC,
                                 ISNULL((SELECT MAX(w.PORTNAME1)  FROM WBAMS w WHERE MACHINELOCNAME = '" + station + "'),'') COMPORT1," +
                                 "ISNULL((SELECT MAX(w.PORTNAME2)  FROM WBAMS w WHERE MACHINELOCNAME = '" + station + @"'),'') COMPORT2,"+
                                 "ISNULL((SELECT MAX(w.MLENGTH)  FROM WBAMS w WHERE MACHINELOCNAME = '" + station + @"'),'') MLENGTH,"+
                                 "ISNULL((SELECT MAX(w.STARTCHAR)  FROM WBAMS w WHERE MACHINELOCNAME = '" + station + @"'),'') STARTCHAR," +
                                 "ISNULL((SELECT MAX(w.DATABITS)  FROM WBAMS w WHERE MACHINELOCNAME = '" + station + @"'),'') DATABITS," +
                                 "ISNULL((SELECT MAX(w.BAUDRATE)  FROM WBAMS w WHERE MACHINELOCNAME = '" + station + @"'),'') BAUDRATE," +
                                 "ISNULL((SELECT MAX(w.STOPBITS)  FROM WBAMS w WHERE MACHINELOCNAME = '" + station + @"'),'') STOPBITS," +
                                 "ISNULL((SELECT MAX(w.PARITY)  FROM WBAMS w WHERE MACHINELOCNAME = '" + station + @"'),'') PARITY,"+
                                  "ISNULL((SELECT MAX(w.U_SuperUser)  FROM OUSR w WHERE USER_CODE = '" + UserAuthorization.AddUser + @"'),'No') IsSupervisor
                                  FROM SAPDETAIL";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    dr.Read();
                    UserAuthorization.Server = Convert.ToString(dr["SERVER"]);
                    UserAuthorization.SLDServer = Convert.ToString(dr["SDLSERVER"]);
                    UserAuthorization.LicenseServer = Convert.ToString(dr["LICSERVER"]);
                    UserAuthorization.IP = Convert.ToString(dr["IP"]);
                    UserAuthorization.ReportPath = Convert.ToString(dr["ATTPATH"]);
                    UserAuthorization.CompanyDB = Convert.ToString(dr["COMPANY"]);
                    UserAuthorization.DbUserName = Convert.ToString(dr["DBUSERCODE"]);
                    UserAuthorization.DbPassword = Convert.ToString(dr["DBPASSWORD"]);
                    //UserAuthorization.SAPUserName = Convert.ToString(dr["SAPUSERCODE"]);
                    //UserAuthorization.SAPPassword = Convert.ToString(dr["SAPPASSWORD"]);
                    UserAuthorization.AppMode = Convert.ToString(dr["APPMODE"]);
                    UserAuthorization.PostMethod = Convert.ToString(dr["POSTMETHOD"]);
                    UserAuthorization.CommPort1 = Convert.ToString(dr["COMPORT1"]);
                    UserAuthorization.CommPort2 = Convert.ToString(dr["COMPORT2"]);
                    UserAuthorization.Length = Convert.ToInt16(dr["MLENGTH"]);
                    UserAuthorization.StartChar = Convert.ToString(dr["STARTCHAR"]);
                    UserAuthorization.DataBits = Convert.ToInt16(dr["DATABITS"]);
                    UserAuthorization.BaudRate = Convert.ToInt16(dr["BAUDRATE"]);
                    UserAuthorization.StopBits = Convert.ToInt16(dr["STOPBITS"]);
                    UserAuthorization.Parity = Convert.ToString(dr["PARITY"]);
                    UserAuthorization.QCRequired = Convert.ToString(dr["QCREQUIRED"]);
                    UserAuthorization.SOTargetDocument = Convert.ToString(dr["SOTARGETDOC"]);
                    UserAuthorization.ChangeQC = Convert.ToString(dr["CHANGEQC"]);
                    UserAuthorization.IsSupervisor = Convert.ToString(dr["IsSupervisor"]);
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

        public string IsSuperUser(string userCode)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"SELECT SUPERUSER FROM OUSR WHERE USER_CODE = @UserCode";
                cmd.Parameters.Add(new SqlParameter("@UserCode", SqlDbType.VarChar, 50)).Value = userCode;
                return Convert.ToString(cmd.ExecuteScalar());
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
        public string GetUserBranches(string userCode)
        {
            try
            {
                string UserBranches = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"SELECT ""BPLId"" FROM USR6 WHERE ""UserCode"" = @UserCode";
                cmd.Parameters.Add(new SqlParameter("@UserCode", SqlDbType.VarChar, 50)).Value = userCode;
                SqlDataReader dr = cmd.ExecuteReader();
                if(dr.HasRows == true)
                {
                    while(dr.Read())
                    {
                        UserBranches = UserBranches + Convert.ToString(dr["BPLID"]) + ",";
                    }
                    UserBranches = UserBranches + "0";
                }
                else
                {
                    UserBranches = "0";
                }
                return UserBranches;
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
