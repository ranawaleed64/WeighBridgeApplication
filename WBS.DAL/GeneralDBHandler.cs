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
    public class GeneralDBHandler
    {
        private SqlConnection conn;

        public GeneralDBHandler()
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
        public DataTable GetBPData(string BPType, string search, string searchBy)
        {
            try
            {
                string query;
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                if (BPType == "Vendor")
                    query = @"SELECT DISTINCT CARDCODE,CARDNAME FROM VW_WBAGRPODATA Where UPPER(" + searchBy + ") LIKE UPPER('%" + search + "%') ORDER BY CARDCODE";
                else
                    query = @"SELECT DISTINCT CARDCODE,CARDNAME FROM VW_WBADELIVERYDATA Where UPPER(" + searchBy + ") LIKE UPPER('%" + search + "%') ORDER BY CARDCODE";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("BPDATA");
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

        public DataTable GeAlltShifts()
        {
            try
            {
                string query;
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                query = @"SELECT * FROM VW_WBSSHIFT";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("Shift");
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
        public decimal GetTolerance(string ItemGroup)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT ISNULL(MAX(TRATE),0) FROM VW_WBATOLERANCE WHERE TNAME = @ITEMGROUP";
                cmd.CommandText = query;
                cmd.Parameters.Add(new SqlParameter("@ITEMGROUP", SqlDbType.NVarChar, 50)).Value = ItemGroup;
                return Convert.ToDecimal(cmd.ExecuteScalar());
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
        public DataTable GetYardsDetail()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT  * FROM VW_WBAYARDSDETAIL";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("dtYards");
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
        public DataTable GetTransporterDetail()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT  * FROM VW_WBATRANSPORTERDETAIL";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("dtTransDetail");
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

        public DataTable GetDestinationDetail()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT  * FROM VW_WBADESTINATIONDETAIL";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("dtDestDetail");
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
        public DataTable GetBargeVesselDetail()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT  * FROM VW_WBABARGEVESSELDETAIL";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("dtBarge");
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

        public void InsertToleranceData(string Id, string productName, decimal TRate, string Remarks)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"dbo.USP_INSERTTOLERANCEDATA";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                SqlParameter pId = new SqlParameter("@ID", SqlDbType.Int, 11);
                pId.Direction = System.Data.ParameterDirection.InputOutput;
                pId.Value = Id;
                cmd.Parameters.Add(pId);
                cmd.Parameters.Add(new SqlParameter("@TNAME", SqlDbType.NVarChar, 100)).Value = productName;
                cmd.Parameters.Add(new SqlParameter("@TRATE", SqlDbType.Decimal, 9)).Value = TRate;
                cmd.Parameters.Add(new SqlParameter("@REMARKS", SqlDbType.NVarChar, 200)).Value = Remarks;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.NVarChar, 25)).Value = UserAuthorization.AddUser;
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

        public void InsertYardTypeData(string Id, string Code, string Name, string Remarks)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"dbo.USP_INSERTYARDTYPEDATA";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                SqlParameter pId = new SqlParameter("@ID", SqlDbType.Int, 11);
                pId.Direction = System.Data.ParameterDirection.InputOutput;
                pId.Value = Id;
                cmd.Parameters.Add(pId);
                cmd.Parameters.Add(new SqlParameter("@CODE", SqlDbType.NVarChar, 100)).Value = Code;
                cmd.Parameters.Add(new SqlParameter("@NAME", SqlDbType.NVarChar, 100)).Value = Name;
                cmd.Parameters.Add(new SqlParameter("@REMARKS", SqlDbType.NVarChar, 200)).Value = Remarks;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.NVarChar, 25)).Value = UserAuthorization.AddUser;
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

        public void InsertTransportTypeData(string Id, string Code, string Name, decimal WeightFrom, decimal WeightTo, string Remarks, string Status)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"dbo.USP_INSERTTRANSPORTTYPEDATA";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                SqlParameter pId = new SqlParameter("@ID", SqlDbType.Int, 11);
                pId.Direction = System.Data.ParameterDirection.InputOutput;
                pId.Value = Id;
                cmd.Parameters.Add(pId);
                cmd.Parameters.Add(new SqlParameter("@CODE", SqlDbType.NVarChar, 100)).Value = Code;
                cmd.Parameters.Add(new SqlParameter("@NAME", SqlDbType.NVarChar, 100)).Value = Name;
                cmd.Parameters.Add(new SqlParameter("@WeightFrom", SqlDbType.Decimal, 9)).Value = WeightFrom;
                cmd.Parameters.Add(new SqlParameter("@WeightTo", SqlDbType.Decimal, 9)).Value = WeightTo;
                cmd.Parameters.Add(new SqlParameter("@REMARKS", SqlDbType.NVarChar, 200)).Value = Remarks;
                cmd.Parameters.Add(new SqlParameter("@STATUS", SqlDbType.NVarChar, 10)).Value = Status;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.NVarChar, 25)).Value = UserAuthorization.AddUser;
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

        public void InsertPackerData(string Id, string Code, string Name, string Remarks)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"dbo.USP_INSERTPACKERDATA";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                SqlParameter pId = new SqlParameter("@ID", SqlDbType.Int, 11);
                pId.Direction = System.Data.ParameterDirection.InputOutput;
                pId.Value = Id;
                cmd.Parameters.Add(pId);
                cmd.Parameters.Add(new SqlParameter("@CODE", SqlDbType.NVarChar, 100)).Value = Code;
                cmd.Parameters.Add(new SqlParameter("@NAME", SqlDbType.NVarChar, 100)).Value = Name;
                cmd.Parameters.Add(new SqlParameter("@REMARKS", SqlDbType.NVarChar, 200)).Value = Remarks;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.NVarChar, 25)).Value = UserAuthorization.AddUser;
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

        public void InsertDestinationData(string Id, string Code, string Name, string Remarks)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"dbo.USP_INSERTDESTINATIONDATA";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                SqlParameter pId = new SqlParameter("@ID", SqlDbType.Int, 11);
                pId.Direction = System.Data.ParameterDirection.InputOutput;
                pId.Value = Id;
                cmd.Parameters.Add(pId);
                cmd.Parameters.Add(new SqlParameter("@CODE", SqlDbType.NVarChar, 100)).Value = Code;
                cmd.Parameters.Add(new SqlParameter("@NAME", SqlDbType.NVarChar, 100)).Value = Name;
                cmd.Parameters.Add(new SqlParameter("@REMARKS", SqlDbType.NVarChar, 200)).Value = Remarks;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.NVarChar, 25)).Value = UserAuthorization.AddUser;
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

        public DataTable GetBargeTransporterFromLastDoc(string DocType,string DocNo, string PONO, string CardCode, string ItemCode)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT TOP 1 BARGEID,TRANSCODE FROM WBAOPDN m INNER JOIN WBAPDN1 d ON m.DOCNO = d.DOCNO
                                 WHERE BARGEID != -1 AND TRANSCODE != '' AND CAST(m.DOCNO AS VARCHAR) <> '"+DocNo+"' AND d.PONO = "+PONO+" AND CardCode = '"+CardCode+@"' 
                                 AND d.ItemCode = '"+ItemCode+"' ORDER BY m.DOCNO DESC";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("dtBarge");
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

        public DataTable GetPOSFromLastDoc(string DocNo, string CardCode, string ItemCode)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT dd.PONO FROM WBAPDN1 dd WHERE dd.DOCNO IN (SELECT MAX(m.DOCNO) FROM WBAOPDN m INNER JOIN WBAPDN1 d ON m.DOCNO = d.DOCNO
                                 WHERE CAST(m.DOCNO AS VARCHAR) <> '" + DocNo + "' AND CardCode = '" + CardCode + @"' 
                                 AND d.ItemCode = '" + ItemCode + "' AND RECEIVEDQTY > 0 ) ORDER BY dd.PONO";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("dtPOS");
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


        public DataTable GetPackerDetail()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT  * FROM VW_WBAPACKERDETAIL";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("dtBarge");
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
        public void CreateDatabaseObjects()
        {
            try
            {
                conn.Open();
                //tr = conn.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                string query = @"CREATE ROW TABLE WBAOPDN (DOCNO INT CS_INT,
                                 DOCDATE DAYDATE CS_DAYDATE,
                                 SCALE VARCHAR(10) CS_STRING,
                                 CARDCODE VARCHAR(50) CS_STRING,
                                 STATUS VARCHAR(20) CS_STRING,
                                 VEHICLENO VARCHAR(50) CS_STRING,
                                 DRIVERNAME VARCHAR(50) CS_STRING,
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
                                 POSTSTATUS VARCHAR(500) CS_STRING)";
                cmd.ExecuteNonQuery();
                //cmd.Transaction = tr;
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

        public void DeleteYardType(string id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"DELETE FROM WBAYARDTYPE WHERE ID = @ID";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int, 11)).Value = id;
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

        public void DeleteTolerance(string id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"DELETE FROM WBATOLERANCE WHERE ID = @ID";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int, 11)).Value = id;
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

        public void DeleteTransportType(string id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"DELETE FROM WBATRANSPORTTYPE WHERE ID = @ID";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int, 11)).Value = id;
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
        public void DeletePacker(string id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"DELETE FROM WBAPACKER WHERE ID = @ID";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int, 11)).Value = id;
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

        public void DeleteDestination(string id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"DELETE FROM WBADESTINATION WHERE ID = @ID";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int, 11)).Value = id;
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

        public DataTable GetDocumentChangeLogDetail(string vDocType, string vDocNum, string vInstance1, string vInstance2)
        {
            try
            {
                string query = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                if (vDocType == "GRPO")
                    query = @"SELECT * FROM VW_WBAGRPODATAHIST 
                          WHERE DOCNO = " + vDocNum + " AND AMENDNO IN (" + vInstance1 + "," + vInstance2 + ") ORDER BY AMENDNO";
                else if (vDocType == "GoodsReturn")
                    query = @"SELECT * FROM VW_WBAGOODSRETURNDATAHIST 
                          WHERE DOCNO = " + vDocNum + " AND AMENDNO IN (" + vInstance1 + "," + vInstance2 + ") ORDER BY AMENDNO";
                else if (vDocType == "GRPOManual")
                    query = @"SELECT * FROM VW_WBAGRPODATAMANHIST 
                          WHERE DOCNO = " + vDocNum + " AND AMENDNO IN (" + vInstance1 + "," + vInstance2 + ") ORDER BY AMENDNO";
                else if (vDocType == "QualityForm")
                    query = @"SELECT * FROM VW_WBAQUALITYDATAMHIST 
                          WHERE DOCNO = " + vDocNum + " AND AMENDNO IN (" + vInstance1 + "," + vInstance2 + ") ORDER BY AMENDNO";
                else if (vDocType == "Delivery")
                    query = @"SELECT * FROM VW_WBADELIVERYMDATAHIST 
                          WHERE DOCNO = " + vDocNum + " AND AMENDNO IN (" + vInstance1 + "," + vInstance2 + ") ORDER BY AMENDNO";
                else if (vDocType == "Return")
                    query = @"SELECT * FROM VW_WBARETURNMDATAHIST 
                          WHERE DOCNO = " + vDocNum + " AND AMENDNO IN (" + vInstance1 + "," + vInstance2 + ") ORDER BY AMENDNO";
                else if (vDocType == "GoodsReceipt")
                    query = @"SELECT * FROM VW_GOODSRECIEPTMDATAHIST 
                          WHERE DOCNO = " + vDocNum + " AND AMENDNO IN (" + vInstance1 + "," + vInstance2 + ") ORDER BY AMENDNO";
                else if (vDocType == "GoodsIssue")
                    query = @"SELECT * FROM VW_GOODSISSUEMDATAHIST 
                          WHERE DOCNO = " + vDocNum + " AND AMENDNO IN (" + vInstance1 + "," + vInstance2 + ") ORDER BY AMENDNO";
                else if (vDocType == "GoodsTransfer")
                    query = @"SELECT * FROM VW_GOODSTRANSFERMDATAHIST 
                          WHERE DOCNO = " + vDocNum + " AND AMENDNO IN (" + vInstance1 + "," + vInstance2 + ") ORDER BY AMENDNO";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("ChangeLog");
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

        public string GetDefaultLayout(string docType, string cardCode, string itemCode)
        {
            try
            {
                string query;
                string DefaultLayout = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                query = @"SELECT MIN(LAYOUTNAME) AS LAYOUTNAME FROM WBAUSERLAYOUTSET WHERE USERCODE = '"+UserAuthorization.UserCode+@"' 
                          AND FORMNAME = '"+docType+@"' AND CARDCODE = '"+cardCode+"' AND ITEMCODE IN ("+itemCode+")";
                cmd.CommandText = query;
                DefaultLayout = Convert.ToString(cmd.ExecuteScalar());
                if(string.IsNullOrEmpty(DefaultLayout))
                {
                    query = @"SELECT MIN(LAYOUTNAME) AS LAYOUTNAME FROM WBAUSERLAYOUTSET WHERE USERCODE = '" + UserAuthorization.AddUser + @"' 
                          AND FORMNAME = '" + docType + @"' AND CARDCODE = '" + cardCode + "'";
                    cmd.CommandText = query;
                    DefaultLayout = Convert.ToString(cmd.ExecuteScalar());
                    if (string.IsNullOrEmpty(DefaultLayout))
                    {
                        query = @"SELECT MIN(LAYOUTNAME) AS LAYOUTNAME FROM WBAUSERLAYOUTSET WHERE USERCODE = '" + UserAuthorization.AddUser + @"' 
                          AND FORMNAME = '" + docType + @"' AND ITEMCODE IN (" + itemCode + ")";
                        cmd.CommandText = query;
                        DefaultLayout = Convert.ToString(cmd.ExecuteScalar());
                        if (string.IsNullOrEmpty(DefaultLayout))
                        {
                            query = @"SELECT MIN(LAYOUTNAME) AS LAYOUTNAME FROM WBAUSERLAYOUTSET WHERE USERCODE = '" + UserAuthorization.AddUser + @"' 
                            AND FORMNAME = '" + docType + @"'";
                            cmd.CommandText = query;
                            DefaultLayout = Convert.ToString(cmd.ExecuteScalar());
                        }
                    }
                }

                return DefaultLayout;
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

        public DataTable GetDocumentChangeLogRowDetail(string vDocType, string vDocNum, string vInstance1, string vInstance2)
        {
            try
            {
                string query = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                if (vDocType == "QualityForm")
                    query = @"SELECT AMENDNO,DOCNO,""Parameter Code"",""Parameter Name"",""Actual"",""Result"",""Remarks"",IID_COL FROM VW_WBAQUALITYDATADHIST v WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN (" + vInstance1 + "," + vInstance2 + @") AND
                             EXISTS(SELECT * FROM VW_WBAQUALITYDATADHIST vv  WHERE vv.AMENDNO IN(" + vInstance1 + "," + vInstance2 + @") AND v.DOCNO = vv.DOCNO 
                             AND v.IID_COL = vv.IID_COL AND v.AMENDNO <> vv.AMENDNO) ORDER BY v.IID_COL,v.AMENDNO";
                else if (vDocType == "Delivery")
                    query = @"SELECT ""AMENDNO"",""DOCNO"",""Sales Order"",""SODOCENTRY"",""Line Num"",""SO Date"",""Item Code"",""Item Name"",""SO Qty"",
                              ""SO Bal Qty"",""Whs Code"",""Whs Name"",""Gross Weight(Kg)"",""Tare Weight(Kg)"",""Net Weight(Kg)"",""Sub Area"",
                              ""BAGSBULK"",""Uom Code"",""IID_COL"" FROM VW_WBADELIVERYDDATAHIST v 
                             WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN (" + vInstance1 + "," + vInstance2 + @") AND
                             EXISTS(SELECT * FROM VW_WBADELIVERYDDATAHIST vv  WHERE vv.AMENDNO IN(" + vInstance1 + "," + vInstance2 + @") AND v.DOCNO = vv.DOCNO 
                             AND v.IID_COL = vv.IID_COL AND v.AMENDNO <> vv.AMENDNO) ORDER BY v.IID_COL,v.AMENDNO";
                else if (vDocType == "Return")
                    query = @"SELECT ""AMENDNO"",""DOCNO"",""Delivery No"",""Del Doc No"",""Line Num"",""Delivery Date"",""Item Code"",""Item Name"",""Del Qty"",
                              ""Del Bal Qty"",""Whs Code"",""Whs Name"",""Gross Weight(Kg)"",""Tare Weight(Kg)"",""Net Weight(Kg)"",""MANBATCH"",""BATCHNO"",
                             ""Sub Area"",""BAGSBULK"",""Uom Code"",""IID_COL"" FROM VW_WBARETURNDDATAHIST v 
                             WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN (" + vInstance1 + "," + vInstance2 + @") AND
                             EXISTS(SELECT * FROM VW_WBARETURNDDATAHIST vv  WHERE vv.AMENDNO IN(" + vInstance1 + "," + vInstance2 + @") AND v.DOCNO = vv.DOCNO 
                             AND v.IID_COL = vv.IID_COL AND v.AMENDNO <> vv.AMENDNO) ORDER BY v.IID_COL,v.AMENDNO";
                else if (vDocType == "GoodsReceipt")
                    query = @"SELECT * FROM VW_GOODSRECIEPTDDATAHIST v 
                             WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN (" + vInstance1 + "," + vInstance2 + @") AND
                             EXISTS(SELECT * FROM VW_GOODSRECIEPTDDATAHIST vv  WHERE vv.AMENDNO IN(" + vInstance1 + "," + vInstance2 + @") AND v.DOCNO = vv.DOCNO 
                             AND v.IID_COL = vv.IID_COL AND v.AMENDNO <> vv.AMENDNO) ORDER BY v.IID_COL,v.AMENDNO";
                else if (vDocType == "GoodsIssue")
                    query = @"SELECT * FROM VW_GOODSISSUEDDATAHIST v 
                             WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN (" + vInstance1 + "," + vInstance2 + @") AND
                             EXISTS(SELECT * FROM VW_GOODSISSUEDDATAHIST vv  WHERE vv.AMENDNO IN(" + vInstance1 + "," + vInstance2 + @") AND v.DOCNO = vv.DOCNO 
                             AND v.IID_COL = vv.IID_COL AND v.AMENDNO <> vv.AMENDNO) ORDER BY v.IID_COL,v.AMENDNO";
                else if (vDocType == "GoodsTransfer")
                    query = @"SELECT * FROM VW_GOODSTRANSFERDDATAHIST v 
                             WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN (" + vInstance1 + "," + vInstance2 + @") AND
                             EXISTS(SELECT * FROM VW_GOODSTRANSFERDDATAHIST vv  WHERE vv.AMENDNO IN(" + vInstance1 + "," + vInstance2 + @") AND v.DOCNO = vv.DOCNO 
                             AND v.IID_COL = vv.IID_COL AND v.AMENDNO <> vv.AMENDNO) ORDER BY v.IID_COL,v.AMENDNO";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("ChangeLog");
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

        public DataTable GetDocumentChangeLogRowDetailAddDed(string vDocType, string vDocNum, string vInstance1, string vInstance2)
        {
            try
            {
                string query = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                if (vDocType == "QualityForm")
                    query = @"SELECT 'Row Deleted' AS ""Action"", AMENDNO,DOCNO,""Parameter Code"",""Parameter Name"",""Actual"",""Result"",""Remarks"",IID_COL 
                              FROM VW_WBAQUALITYDATADHIST v WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN (" + vInstance1 + @")
                              AND NOT EXISTS(SELECT * FROM VW_WBAQUALITYDATADHIST vv  WHERE vv.AMENDNO IN(" + vInstance2 + @") AND v.DOCNO = vv.DOCNO
                              AND v.IID_COL = vv.IID_COL)
                              UNION ALL
                              SELECT 'New Row Added' AS ""Action"", AMENDNO,DOCNO,""Parameter Code"",""Parameter Name"",""Actual"",""Result"",""Remarks"", IID_COL
                              FROM VW_WBAQUALITYDATADHIST v WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN(" + vInstance2 + @")
                              AND NOT EXISTS(SELECT * FROM VW_WBAQUALITYDATADHIST vv  WHERE vv.AMENDNO IN(" + vInstance1 + @") AND v.DOCNO = vv.DOCNO
                              AND v.IID_COL = vv.IID_COL) ORDER BY v.IID_COL, v.AMENDNO";
                else if (vDocType == "Delivery")
                    query = @"SELECT 'Row Deleted' AS ""Action"", ""AMENDNO"",""DOCNO"",""Sales Order"",""SODOCENTRY"",""Line Num"",""SO Date"",""Item Code"",""Item Name"",""SO Qty"",
                              ""SO Bal Qty"",""Whs Code"",""Whs Name"",""Gross Weight(Kg)"",""Tare Weight(Kg)"",""Net Weight(Kg)"",""Sub Area"",
                              ""BAGSBULK"",""Uom Code"",""IID_COL"" 
                              FROM VW_WBADELIVERYDDATAHIST v WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN (" + vInstance1 + @")
                              AND NOT EXISTS(SELECT * FROM VW_WBADELIVERYDDATAHIST vv  WHERE vv.AMENDNO IN(" + vInstance2 + @") AND v.DOCNO = vv.DOCNO
                              AND v.IID_COL = vv.IID_COL)
                              UNION ALL
                              SELECT 'New Row Added' AS ""Action"", ""AMENDNO"",""DOCNO"",""Sales Order"",""SODOCENTRY"",""Line Num"",""SO Date"",""Item Code"",""Item Name"",""SO Qty"",
                              ""SO Bal Qty"",""Whs Code"",""Whs Name"",""Gross Weight(Kg)"",""Tare Weight(Kg)"",""Net Weight(Kg)"",""Sub Area"",
                              ""BAGSBULK"",""Uom Code"",""IID_COL""
                              FROM VW_WBADELIVERYDDATAHIST v WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN(" + vInstance2 + @")
                              AND NOT EXISTS(SELECT * FROM VW_WBADELIVERYDDATAHIST vv  WHERE vv.AMENDNO IN(" + vInstance1 + @") AND v.DOCNO = vv.DOCNO
                              AND v.IID_COL = vv.IID_COL) ORDER BY v.IID_COL, v.AMENDNO";
                else if (vDocType == "Return")
                    query = @"SELECT 'Row Deleted' AS ""Action"", ""AMENDNO"",""DOCNO"",""Delivery No"",""Del Doc No"",""Line Num"",""Delivery Date"",""Item Code"",""Item Name"",""Del Qty"",
                              ""Del Bal Qty"",""Whs Code"",""Whs Name"",""Gross Weight(Kg)"",""Tare Weight(Kg)"",""Net Weight(Kg)"",""MANBATCH"",""BATCHNO"",
                             ""Sub Area"",""BAGSBULK"",""Uom Code"",""IID_COL"" 
                              FROM VW_WBARETURNDDATAHIST v WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN (" + vInstance1 + @")
                              AND NOT EXISTS(SELECT * FROM VW_WBARETURNDDATAHIST vv  WHERE vv.AMENDNO IN(" + vInstance2 + @") AND v.DOCNO = vv.DOCNO
                              AND v.IID_COL = vv.IID_COL)
                              UNION ALL
                              SELECT 'New Row Added' AS ""Action"", ""AMENDNO"",""DOCNO"",""Delivery No"",""Del Doc No"",""Line Num"",""Delivery Date"",""Item Code"",""Item Name"",""Del Qty"",
                              ""Del Bal Qty"",""Whs Code"",""Whs Name"",""Gross Weight(Kg)"",""Tare Weight(Kg)"",""Net Weight(Kg)"",""MANBATCH"",""BATCHNO"",
                             ""Sub Area"",""BAGSBULK"",""Uom Code"",""IID_COL""
                              FROM VW_WBARETURNDDATAHIST v WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN(" + vInstance2 + @")
                              AND NOT EXISTS(SELECT * FROM VW_WBARETURNDDATAHIST vv  WHERE vv.AMENDNO IN(" + vInstance1 + @") AND v.DOCNO = vv.DOCNO
                              AND v.IID_COL = vv.IID_COL) ORDER BY v.IID_COL, v.AMENDNO";
                else if (vDocType == "GoodsReceipt")
                    query = @"SELECT 'Row Deleted' AS ""Action"", v.* 
                              FROM VW_GOODSRECIEPTDDATAHIST v WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN (" + vInstance1 + @")
                              AND NOT EXISTS(SELECT * FROM VW_GOODSRECIEPTDDATAHIST vv  WHERE vv.AMENDNO IN(" + vInstance2 + @") AND v.DOCNO = vv.DOCNO
                              AND v.IID_COL = vv.IID_COL)
                              UNION ALL
                              SELECT 'New Row Added' AS ""Action"", v.*
                              FROM VW_GOODSRECIEPTDDATAHIST v WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN(" + vInstance2 + @")
                              AND NOT EXISTS(SELECT * FROM VW_GOODSRECIEPTDDATAHIST vv  WHERE vv.AMENDNO IN(" + vInstance1 + @") AND v.DOCNO = vv.DOCNO
                              AND v.IID_COL = vv.IID_COL) ORDER BY v.IID_COL, v.AMENDNO";
                else if (vDocType == "GoodsIssue")
                    query = @"SELECT 'Row Deleted' AS ""Action"", v.* 
                              FROM VW_GOODSISSUEDDATAHIST v WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN (" + vInstance1 + @")
                              AND NOT EXISTS(SELECT * FROM VW_GOODSISSUEDDATAHIST vv  WHERE vv.AMENDNO IN(" + vInstance2 + @") AND v.DOCNO = vv.DOCNO
                              AND v.IID_COL = vv.IID_COL)
                              UNION ALL
                              SELECT 'New Row Added' AS ""Action"", v.*
                              FROM VW_GOODSISSUEDDATAHIST v WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN(" + vInstance2 + @")
                              AND NOT EXISTS(SELECT * FROM VW_GOODSISSUEDDATAHIST vv  WHERE vv.AMENDNO IN(" + vInstance1 + @") AND v.DOCNO = vv.DOCNO
                              AND v.IID_COL = vv.IID_COL) ORDER BY v.IID_COL, v.AMENDNO";
                else if (vDocType == "GoodsTransfer")
                    query = @"SELECT 'Row Deleted' AS ""Action"", v.* 
                              FROM VW_GOODSTRANSFERDDATAHIST v WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN (" + vInstance1 + @")
                              AND NOT EXISTS(SELECT * FROM VW_GOODSTRANSFERDDATAHIST vv  WHERE vv.AMENDNO IN(" + vInstance2 + @") AND v.DOCNO = vv.DOCNO
                              AND v.IID_COL = vv.IID_COL)
                              UNION ALL
                              SELECT 'New Row Added' AS ""Action"", v.*
                              FROM VW_GOODSTRANSFERDDATAHIST v WHERE v.DOCNO = " + vDocNum + @" AND v.AMENDNO IN(" + vInstance2 + @")
                              AND NOT EXISTS(SELECT * FROM VW_GOODSTRANSFERDDATAHIST vv  WHERE vv.AMENDNO IN(" + vInstance1 + @") AND v.DOCNO = vv.DOCNO
                              AND v.IID_COL = vv.IID_COL) ORDER BY v.IID_COL, v.AMENDNO";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("ChangeLog");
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

        public List<string> GetLayoutNames(string formName)
        {
            try
            {
                List<string> lst = new List<string>();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"SELECT ""Name"" FROM ""@OWPR"" WHERE ""U_Document"" = '"+formName+@"' ORDER BY ""Code""";
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lst.Add(Convert.ToString(reader["Name"]));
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

        public DataTable GetAllBranches()
        {
            try
            {
                string query;
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                query = @"SELECT ""BPLId"",""BPLName"" FROM OBPL ORDER BY ""BPLId""";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("Branches");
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

        public DataTable GetUserBranches()
        {
            try
            {
                string query;
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                query = @"SELECT ""BPLId"",""BPLName"" FROM OBPL WHERE ""BPLId"" IN (" + UserAuthorization.UserBranches + @") ORDER BY ""BPLId""";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("Branches");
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
        public DataTable GetDocumentChangeLog(string DocType, string DocNum)
        {
            try
            {
                string query;
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                query = @"SELECT AMENDNO,ADDUSER,ADDDATE,ADDTIME,UPDATEUSER,UPDATEDATE,UPDATETIME FROM VW_DOCUMENTCHANGELOG 
                          WHERE DOCTYPE = '" +DocType+ @"' AND DOCNO = " + DocNum + " ORDER BY AMENDNO";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("ChangeLog");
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

        public clsLabResults GetLabResults(string itemCode, DateTime DocDate)
        {
            try
            {
                clsLabResults objLabReault = new clsLabResults();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT ISNULL(o.STDENSITY,0) AS STDENSITY  FROM VW_WBALABRESULTS o
                                 WHERE o.ItemCode = '" + itemCode + "' AND RDATE = '" +DocDate.ToString("yyyy-MM-dd")+"'";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows == true)
                {
                    dr.Read();
                    objLabReault.STDensity = Convert.ToDecimal(dr["STDENSITY"]);
                }
                else
                {
                    objLabReault.STDensity = 0;
                }
                return objLabReault;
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

        public string GetInventoryUOM(string itemCode)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT ISNULL(o.""InvntryUom"",'') FROM OITM o
                                 WHERE o.""ItemCode"" = '" + itemCode + "'";
                cmd.Connection = conn;
                cmd.CommandText = query;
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

        public DataTable GetVehicleNOData(string BPType)
        {
            try
            {
                //UNION SELECT DISTINCT VEHICLENO FROM VW_WBAGRPODATAMAN 
                string query;
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                if (BPType == "Vendor")
                {
                    query = @"SELECT * FROM (SELECT DISTINCT VEHICLENO FROM VW_WBAGRPODATA 
                              ) x ORDER BY VEHICLENO";
                }
                else if (BPType == "GoodsReceipt")
                    query = @"SELECT DISTINCT VEHICLENO FROM VW_GOODSRECIEPTDATA ORDER BY VEHICLENO";
                else if (BPType == "GoodsIssue")
                    query = @"SELECT DISTINCT VEHICLENO FROM VW_GOODSISSUEDATA ORDER BY VEHICLENO";
                else if (BPType == "GoodsTransfer")
                    query = @"SELECT DISTINCT VEHICLENO FROM VW_GOODSTRANSFERDATA ORDER BY VEHICLENO";
                else
                    query = @"SELECT DISTINCT VEHICLENO FROM VW_WBADELIVERYMDATA  ORDER BY VEHICLENO";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("VEHICLENODATA");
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


        public DataTable GetDriverData(string BPType)
        {
            try
            {
                string query;
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                if (BPType == "Vendor")
                    query = @"SELECT DISTINCT DRIVERNAME FROM VW_WBAGRPODATA ORDER BY DRIVERNAME";
                else
                    query = @"SELECT DISTINCT DRIVERNAME FROM VW_WBADELIVERYDATA  ORDER BY DRIVERNAME";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("DRIVERDATA");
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

        public DataTable GetDriverDetailByVehicleNo(string Form,string VehicleNo)
        {
            try
            {
                string query = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                if (Form == "GRPO")
                    query = @"SELECT TOP 1 DRIVERNAME,DRIVERCNIC,DRIVERTEL,DRIVERADD FROM (
                              SELECT VEHICLENO,DRIVERNAME,DRIVERCNIC,DRIVERTEL,DRIVERADD FROM WBAOPDN
                              UNION
                              SELECT VEHICLENO,DRIVERNAME,DRIVERCNIC,DRIVERTEL,DRIVERADD FROM WBAOPDNMAN
                              UNION SELECT VEHICLENO,DRIVERNAME,DRIVERCNIC,DRIVERTEL,DRIVERADD FROM WBAODLN
                              ) x WHERE UPPER(VEHICLENO) = '" + VehicleNo+"' ";
                else if (Form == "DELIVERY")
                    query = @"SELECT TOP 1 DRIVERNAME,DRIVERCNIC,DRIVERTEL,DRIVERADD FROM WBAODLN WHERE UPPER(VEHICLENO) = '" + VehicleNo + "' ORDER BY DOCNO DESC";                
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("VEHICLENODATA");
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

        public DataTable GetAllYardType()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT ID,CODE,NAME,REMARKS,(SELECT COUNT(*) FROM WBAOPDN d WHERE d.YARDTYPEID = m.ID) AS CNT FROM WBAYARDTYPE m ORDER BY m.ID";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("dtYardType");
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

        public DataTable GetAllTolerance()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT ID,TNAME,TRATE,REMARKS,0 AS CNT FROM WBATOLERANCE m ORDER BY m.ID";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("dtTolerance");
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
        public DataTable GetAllPacker()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT ID,CODE,NAME,REMARKS,(SELECT COUNT(*) FROM WBAODLN d WHERE d.PACKERID = m.ID) AS CNT FROM WBAPACKER m ORDER BY m.ID";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("dtPacker");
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
        public DataTable GetAllDestination()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT ID,CODE,NAME,REMARKS,(SELECT COUNT(*) FROM WBAODLN d WHERE d.DRIVERCNIC = CAST(m.ID AS VARCHAR)) AS CNT FROM WBADESTINATION m ORDER BY m.ID";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("dtPacker");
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

        public DataTable GetAllTransportType()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT ID,CODE,NAME,WEIGHTFROM,WEIGHTTO,REMARKS,TSTATUS,(SELECT COUNT(*) FROM WBAOPDN d WHERE d.bargEid = m.ID) AS CNT FROM WBATRANSPORTTYPE m ORDER BY m.ID";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("dtYardType");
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