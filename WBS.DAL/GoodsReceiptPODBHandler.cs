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
    public class GoodsReceiptPODBHandler
    {
        private SqlConnection conn;
        public GoodsReceiptPODBHandler()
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
        public string InsertGRPOData(clsHeaderInfo objHeaderInfo)
        {
            SqlTransaction tr = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                tr = conn.BeginTransaction();
                cmd.Transaction = tr;
                cmd.CommandText = @"USP_INSERTGOODSRECEIPTM";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                SqlParameter pDocNo = new SqlParameter("@DOCNO",SqlDbType.Int,11);
                pDocNo.Direction = System.Data.ParameterDirection.InputOutput;
                pDocNo.Value = objHeaderInfo.DocNo;
                cmd.Parameters.Add(pDocNo);
                cmd.Parameters.Add(new SqlParameter("@DOCDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.DocDate;
                cmd.Parameters.Add(new SqlParameter("@SCALE", SqlDbType.NVarChar, 10)).Value = objHeaderInfo.Scale;
                cmd.Parameters.Add(new SqlParameter("@STATUS", SqlDbType.NVarChar, 20)).Value = objHeaderInfo.Status;
                cmd.Parameters.Add(new SqlParameter("@CARDCODE", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.CardCode;
                cmd.Parameters.Add(new SqlParameter("@VEHICLENO", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.VehcileNo;
                cmd.Parameters.Add(new SqlParameter("@DRIVERNAME", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.DriverName;
                cmd.Parameters.Add(new SqlParameter("@DRIVERCNIC", SqlDbType.NVarChar, 20)).Value = objHeaderInfo.DriverCNIC;
                cmd.Parameters.Add(new SqlParameter("@DRIVERTEL", SqlDbType.NVarChar, 20)).Value = objHeaderInfo.DriverTel;
                cmd.Parameters.Add(new SqlParameter("@DRIVERADD", SqlDbType.NVarChar, 100)).Value = objHeaderInfo.DriverAddress;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEARRDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.VehicleArrDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEARRTIME", SqlDbType.Time, 11)).Value = objHeaderInfo.VehicleArrTime;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEDISCHDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.VehicleDisDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEDISCHTIME", SqlDbType.Time, 11)).Value = objHeaderInfo.VehicleDisTime;
                cmd.Parameters.Add(new SqlParameter("@REMARKS1", SqlDbType.NVarChar, 500)).Value = objHeaderInfo.Remarks1;
                cmd.Parameters.Add(new SqlParameter("@REMARKS2", SqlDbType.NVarChar, 500)).Value = objHeaderInfo.Remarks2;
                cmd.Parameters.Add(new SqlParameter("@STATUSREMARKS", SqlDbType.NVarChar, 500)).Value = objHeaderInfo.StatusRemarks;
                cmd.Parameters.Add(new SqlParameter("@USERCODE", SqlDbType.Int, 11)).Value = objHeaderInfo.UserCode;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.AddUser;
                cmd.Parameters.Add(new SqlParameter("@STATION", SqlDbType.NVarChar, 20)).Value = objHeaderInfo.Station;
                cmd.Parameters.Add(new SqlParameter("@YARDTYPEID", SqlDbType.Int, 11)).Value = objHeaderInfo.YardTypeId;
                cmd.Parameters.Add(new SqlParameter("@BARGEID", SqlDbType.Int, 11)).Value = objHeaderInfo.BargeId;
                cmd.Parameters.Add(new SqlParameter("@TRANSCODE", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.TransCode;
                cmd.Parameters.Add(new SqlParameter("@FSHIFT", SqlDbType.Int, 11)).Value = objHeaderInfo.FShift;
                cmd.Parameters.Add(new SqlParameter("@SSHIFT", SqlDbType.Int, 11)).Value = objHeaderInfo.SShift;
                cmd.Parameters.Add(new SqlParameter("@POITEMCODE", SqlDbType.NVarChar, 100)).Value = objHeaderInfo.SOItemCode;
                cmd.Parameters.Add(new SqlParameter("@GROSSWEIGHT", SqlDbType.Decimal, 9)).Value = objHeaderInfo.GrossWeight;
                cmd.Parameters.Add(new SqlParameter("@TAREWEIGHT", SqlDbType.Decimal, 9)).Value = objHeaderInfo.TareWeight;
                cmd.Parameters.Add(new SqlParameter("@NETWEIGHT", SqlDbType.Decimal, 9)).Value = objHeaderInfo.NetWeight;
                cmd.Parameters.Add(new SqlParameter("@MPONO", SqlDbType.NVarChar, 200)).Value = objHeaderInfo.MSONO;
                cmd.Parameters.Add(new SqlParameter("@FLGMULTI", SqlDbType.Int, 11)).Value = objHeaderInfo.FlgMulti;
                cmd.Parameters.Add(new SqlParameter("@VENDORQTY", SqlDbType.Decimal, 9)).Value = objHeaderInfo.VendorQty;
                cmd.Parameters.Add(new SqlParameter("@BUILDNO", SqlDbType.VarChar, 10)).Value = UserAuthorization.BuildNo;
                cmd.ExecuteNonQuery();
                objHeaderInfo.DocNo = Convert.ToInt32(cmd.Parameters["@DOCNO"].Value);
                if (objHeaderInfo.LstDetailInfo != null && objHeaderInfo.LstDetailInfo.Count > 0)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"USP_INSERTGOODSRECEIPTD";
                    cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = objHeaderInfo.DocNo;

                    SqlParameter pPONo = new SqlParameter("@PONO", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pPONo);
                    SqlParameter pPODocEntry = new SqlParameter("@PODOCENTRY", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pPODocEntry);
                    SqlParameter pLineNum = new SqlParameter("@LINENUM", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pLineNum);
                    SqlParameter pItemCode = new SqlParameter("@ITEMCODE", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pItemCode);
                    SqlParameter pWhsCode = new SqlParameter("@WHSCODE", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pWhsCode);
                    SqlParameter pPOQty = new SqlParameter("@POQTY", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pPOQty);
                    SqlParameter pPOBALQty = new SqlParameter("@POBALQTY", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pPOBALQty);
                    SqlParameter pVendorQty = new SqlParameter("@VENDORQTY", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pVendorQty);
                    SqlParameter pGrossWeight = new SqlParameter("@GROSSWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pGrossWeight);
                    SqlParameter pTareWeight = new SqlParameter("@TAREWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pTareWeight);
                    SqlParameter pNetWeight = new SqlParameter("@NETWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pNetWeight);
                    SqlParameter pReceivedQty = new SqlParameter("@RECEIVEDQTY", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pReceivedQty);
                    foreach (clsDetailInfo objDetail in objHeaderInfo.LstDetailInfo)
                    {
                        pPONo.Value = objDetail.PONo;
                        pPODocEntry.Value = objDetail.PODocEntry;
                        pLineNum.Value = objDetail.LineNum;
                        pItemCode.Value = objDetail.ItemCode;
                        pWhsCode.Value = objDetail.WhsCode;
                        pPOQty.Value = objDetail.POQty;
                        pPOBALQty.Value = objDetail.POBalQty;
                        pVendorQty.Value = objDetail.VendorQty;
                        pGrossWeight.Value = objDetail.GrossWeightKgs;
                        pTareWeight.Value = objDetail.TareWeightKgs;
                        pNetWeight.Value = objDetail.NetWeightKgs;
                        pReceivedQty.Value = objDetail.PostedWeight;
                        cmd.ExecuteNonQuery();
                    }
                }
                tr.Commit();
                return objHeaderInfo.DocNo.ToString();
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

        public string InsertManualGRPOData(clsHeaderInfo objHeaderInfo)
        {
            SqlTransaction tr = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                tr = conn.BeginTransaction();
                cmd.Transaction = tr;
                cmd.CommandText = @"CALL USP_INSERTGOODSRECEIPTMMAN(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
                cmd.CommandType = System.Data.CommandType.Text;
                SqlParameter pDocNo = new SqlParameter("@DOCNO", SqlDbType.Int, 11);
                pDocNo.Direction = System.Data.ParameterDirection.InputOutput;
                pDocNo.Value = objHeaderInfo.DocNo;
                cmd.Parameters.Add(pDocNo);
                cmd.Parameters.Add(new SqlParameter("@DOCDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.DocDate;
                cmd.Parameters.Add(new SqlParameter("@SCALE", SqlDbType.NVarChar, 10)).Value = objHeaderInfo.Scale;
                cmd.Parameters.Add(new SqlParameter("@STATUS", SqlDbType.NVarChar, 20)).Value = objHeaderInfo.Status;
                cmd.Parameters.Add(new SqlParameter("@CARDNAME", SqlDbType.NVarChar, 250)).Value = objHeaderInfo.CardName;
                cmd.Parameters.Add(new SqlParameter("@VEHICLENO", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.VehcileNo;
                cmd.Parameters.Add(new SqlParameter("@DRIVERNAME", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.DriverName;
                cmd.Parameters.Add(new SqlParameter("@DRIVERCNIC", SqlDbType.NVarChar, 20)).Value = objHeaderInfo.DriverCNIC;
                cmd.Parameters.Add(new SqlParameter("@DRIVERTEL", SqlDbType.NVarChar, 20)).Value = objHeaderInfo.DriverTel;
                cmd.Parameters.Add(new SqlParameter("@DRIVERADD", SqlDbType.NVarChar, 100)).Value = objHeaderInfo.DriverAddress;
                cmd.Parameters.Add(new SqlParameter("@FARMERISDRIVER", SqlDbType.NVarChar, 10)).Value = objHeaderInfo.IsFarmerDriver;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEARRDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.VehicleArrDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEARRTIME", SqlDbType.Time, 11)).Value = objHeaderInfo.VehicleArrTime;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEDISCHDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.VehicleDisDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEDISCHTIME", SqlDbType.Time, 11)).Value = objHeaderInfo.VehicleDisTime;
                cmd.Parameters.Add(new SqlParameter("@STATUSREMARKS", SqlDbType.NVarChar, 500)).Value = objHeaderInfo.StatusRemarks;
                cmd.Parameters.Add(new SqlParameter("@USERCODE", SqlDbType.Int, 11)).Value = objHeaderInfo.UserCode;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.AddUser;
                cmd.Parameters.Add(new SqlParameter("@STATION", SqlDbType.NVarChar, 20)).Value = objHeaderInfo.Station;
                cmd.Parameters.Add(new SqlParameter("@BPLID", SqlDbType.Int, 11)).Value = objHeaderInfo.BPLId;
                cmd.ExecuteNonQuery();
                objHeaderInfo.DocNo = Convert.ToInt32(cmd.Parameters["@DOCNO"].Value);
                if (objHeaderInfo.LstDetailInfo != null && objHeaderInfo.LstDetailInfo.Count > 0)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"CALL USP_INSERTGOODSRECEIPTDMAN(?,?,?,?,?,?,?)";
                    cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = objHeaderInfo.DocNo;

                    SqlParameter pLineNum = new SqlParameter("@LINENUM", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pLineNum);
                    SqlParameter pItemName = new SqlParameter("@ITEMNAME", SqlDbType.NVarChar, 500);
                    cmd.Parameters.Add(pItemName);                    
                    SqlParameter pGrossWeight = new SqlParameter("@GROSSWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pGrossWeight);
                    SqlParameter pTareWeight = new SqlParameter("@TAREWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pTareWeight);
                    SqlParameter pNetWeight = new SqlParameter("@NETWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pNetWeight);
                    SqlParameter pUom = new SqlParameter("@UOM", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pUom);
                    foreach (clsDetailInfo objDetail in objHeaderInfo.LstDetailInfo)
                    {
                        pLineNum.Value = objDetail.LineNum;
                        pItemName.Value = objDetail.ItemName;                        
                        pGrossWeight.Value = objDetail.GrossWeightKgs;
                        pTareWeight.Value = objDetail.TareWeightKgs;
                        pNetWeight.Value = objDetail.NetWeightKgs;
                        pUom.Value = objDetail.UOM;
                        cmd.ExecuteNonQuery();
                    }
                }
                tr.Commit();
                return objHeaderInfo.DocNo.ToString();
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

        public void UpdateWarehouse(string docNo, string whsCode)
        {
            SqlTransaction tr = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                tr = conn.BeginTransaction();
                cmd.Transaction = tr;
                cmd.CommandText = @"CALL USP_UPDATEQCWAREHOUSE(?,?,?)";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = docNo;
                cmd.Parameters.Add(new SqlParameter("@WHSCODE", SqlDbType.NVarChar, 50)).Value = whsCode;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.NVarChar, 50)).Value = UserAuthorization.AddUser;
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

        public clsParameterMasterM GetQualityData(string docNum)
        {
            try
            {
                clsParameterMasterM objM = null;
                clsParameterMasterD objD = null;
                List<clsParameterMasterD> lst;
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT DOCDATE,SAMPLEQTY,FIRSTWEIGHT,EXP2NDWEIGHT,NETWEIGHT,STATUS,REMARKS,QCDEDUCTION FROM WBAQUALITYDATAM m WHERE DOCNO = '" + docNum + @"'";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows == true)
                {
                    objM = new clsParameterMasterM();
                     lst = new List<clsParameterMasterD>();
                    dr.Read();
                    objM.DocDate = Convert.ToDateTime(dr["DOCDATE"]);
                    objM.SampleQty = Convert.ToDecimal(dr["SAMPLEQTY"]);
                    objM.FirstWeight = Convert.ToDecimal(dr["FIRSTWEIGHT"]);
                    objM.Exp2ndWeight = Convert.ToDecimal(dr["EXP2NDWEIGHT"]);
                    objM.NetWeight = Convert.ToDecimal(dr["NETWEIGHT"]);
                    objM.Status = Convert.ToString(dr["STATUS"]);
                    objM.Remarks = Convert.ToString(dr["REMARKS"]);
                    objM.QCDeduction = Convert.ToDecimal(dr["QCDEDUCTION"]);
                    dr.Close();
                    query = @"SELECT *,ISNULL((SELECT TO_VARCHAR(MIN(q.ROW_NUM)) FROM VW_SAPQCDATA q WHERE q.GRPONO = v.DOCNO AND q.ParamCode = v.PARAMCODE),'') QCLINENUM 
                               FROM WBAQUALITYDATAD v WHERE PARAMCODE IN (SELECT qpm.""U_Code"" FROM ""@OQPR"" qpm) AND DOCNO = '" + docNum + @"' ORDER BY v.ID_COL";
                    cmd.CommandText = query;
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        objD = new clsParameterMasterD();
                        objD.LineNum = Convert.ToString(dr["QCLINENUM"]);
                        objD.ParamCode = Convert.ToString(dr["PARAMCODE"]);
                        objD.MinValue = Convert.ToString(dr["MINVALUE"]);
                        objD.MaxValue = Convert.ToString(dr["MAXVALUE"]);
                        objD.StdValue = Convert.ToString(dr["STDVALUE"]);
                        objD.Result = Convert.ToString(dr["RESULT"]);
                        objD.Remarks = Convert.ToString(dr["REMARKS"]);
                        objD.Id_Col = Convert.ToInt32(dr["IID_Col"]);
                        lst.Add(objD);
                    }
                    objM.Lst = lst;
                }
                return objM;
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
        
        public DataTable GetPODetail(string pODocEntry, string lineNum)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT  * FROM VW_OPENPOS WHERE DOCENTRY =  " + pODocEntry + @"  
                                 AND LINENUM = " + lineNum;
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("PODATA");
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

        public DataTable GetPODetailByVendorItem(string vendorCode, string itemCode,string DocNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                //string query = @"SELECT  * FROM VW_OPENPOS WHERE CARDCODE =  '" + vendorCode + @"' 
                //                 AND ITEMCODE = '" + itemCode + "'";
                string query = @"SELECT * FROM ( SELECT  CAST(m.""DocNum"" AS VARCHAR) AS PONO,m.""DocEntry"" AS PODOCENTRY,m.""DocDate"" AS DOCDATE,
	                            m.""CardCode"" AS CARdCODE,m.""CardName"" AS CARDNAME,d.""ItemCode"" AS ITEMCODE,d.""Dscription"" AS ITEMNAME,d.""LineNum"" AS LINENUM,
                                d.""WhsCode"" AS WHSCODE,o.""WhsName"" AS WHSNAME,d.""Quantity"" POQTY,
	                            d.""OpenQty"" - ISNULL((SELECT ROUND(SUM(ISNULL(v.RECEIVEDQTY,0)),2) FROM VW_WBAGRPODDATA v
                                WHERE v.PONO = m.""DocNum"" AND v.ITEMCODE = d.""ItemCode"" AND v.LINENUM = d.LineNum AND CAST(v.DOCNO AS VARCHAR) <> '"+DocNo+@"' AND v.SAPNO = 0),0) AS ""POBALQty"",
	                            ISNULL(m.""Comments"",'') as REMARKS,b.""ItmsGrpNam"" AS ""ItemGroup""
                                FROM OPOR m  INNER JOIN POR1 d ON m.""DocEntry"" = d.""DocEntry"" 
                                INNER JOIN OITM i ON d.""ItemCode"" = i.""ItemCode""
                                INNER JOIN OITB b ON i.""ItmsGrpCod"" = b.""ItmsGrpCod""
                                INNER JOIN OWHS o ON d.""WhsCode"" = o.""WhsCode"" 
                                INNER JOIN OCRD c ON m.""CardCode"" = c.""CardCode"" 
                                WHERE d.""LineStatus"" = 'O' AND m.""CANCELED"" = 'N' AND i.""QryGroup1"" = 'Y' AND  m.CARDCODE =  '" + vendorCode + @"' 
                                 AND d.ITEMCODE = '" + itemCode + @"' AND ISNULL(m.""U_ReadyFWBA"",'No') = 'Yes') x WHERE POBALQty > 0  ORDER BY x.""PONO"",x.""DocDate"" DESC ";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("PODATA");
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
        public string LockUnLockRecord(string DocNo, string LckStat)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"USP_LOCKUNLOCKRECORD_GRPO";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = DocNo;
                cmd.Parameters.Add(new SqlParameter("@LCKUSER", SqlDbType.VarChar, 25)).Value = UserAuthorization.AddUser;
                cmd.Parameters.Add(new SqlParameter("@LCKSTAT", SqlDbType.Char, 1)).Value = LckStat;
                SqlParameter pMessage = new SqlParameter("@MESSAGE", SqlDbType.VarChar, 200);
                pMessage.Direction = System.Data.ParameterDirection.InputOutput;
                pMessage.Value = "";
                cmd.Parameters.Add(pMessage);
                cmd.ExecuteNonQuery();
                return Convert.ToString(cmd.Parameters["@MESSAGE"].Value);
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

        public decimal GetPOBalance(string pODocEntry, string lineNum)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"SELECT  d.OpenQty - ISNULL((SELECT ROUND(SUM(v.NETWEIGHT/1000),2) FROM VW_WBAGRPODATA v
                                  WHERE v.PONO = m.DocNum AND v.ITEMCODE = d.ItemCode AND v.LINENUM = d.LineNum
                                  AND v.SAPNO = 0 AND v.GROSSWEIGHT > 0 AND v.TAREWEIGHT > 0),0) AS OpenQty
                                  FROM OPOR m INNER JOIN POR1 d ON m.DocEntry = d.DocEntry
                                  WHERE m.DocEntry = " + pODocEntry + @"  AND LINENUM = " + lineNum;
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

        public DataTable GetPODetailByDocNo(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT  * FROM VW_WBAGRPODDATA WHERE DOCNO =  " + docNo + @"ORDER BY PONO ";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("PODATA");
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
       

        public void UpdateReportFlag(string docNo, string Flg)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"USP_UPDATEGRPOREPORTFLAG";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = docNo;
                cmd.Parameters.Add(new SqlParameter("@FLG", SqlDbType.Int, 11)).Value = Flg;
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

        public string GetItemQCStatus(string itemCode)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"SELECT  ISNULL(""QryGroup2"",'N') AS QCREQUIRED FROM OITM WHERE ""ItemCode"" = '" + itemCode + "'";
                cmd.CommandType = System.Data.CommandType.Text;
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

        public void UpdateQualityDeduction(string docNo,decimal Deduction)
        {
            SqlTransaction tr = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                tr = conn.BeginTransaction();
                cmd.Transaction = tr;
                cmd.CommandText = @"CALL USP_UPDATEQUALITYDEDUCTION(?,?,?)";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = docNo;
                cmd.Parameters.Add(new SqlParameter("@Deduction", SqlDbType.Decimal, 9)).Value = Deduction;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.NVarChar, 50)).Value = UserAuthorization.AddUser;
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

        public void UpdateGRPOSONO(DataTable dtGRPOCon)
        {
            SqlTransaction tr = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                tr = conn.BeginTransaction();
                cmd.Transaction = tr;
                cmd.CommandText = @"USP_UPDATEGRPOSNO";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                SqlParameter pDocNo = new SqlParameter("@DocNo", SqlDbType.Int, 11);
                cmd.Parameters.Add(pDocNo);
                SqlParameter pSNO = new SqlParameter("@SNO", SqlDbType.NVarChar, 50);
                cmd.Parameters.Add(pSNO);
                foreach (System.Data.DataRow d in dtGRPOCon.Rows)
                {
                    pDocNo.Value = Convert.ToInt32(d["DocNo"]);
                    pSNO.Value = Convert.ToString(d["SNo"]);
                    cmd.ExecuteNonQuery();
                }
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

        public clsHeaderInfo GetQualityDataResult(string docNum)
        {
            try
            {
                clsHeaderInfo objM = null;
                //clsParameterMasterD objD = null;
                //List<clsParameterMasterD> lst;
                conn.Close();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT ITEMCODE,HECTOLITER,SEDIMENTATION,MOISTURE,PROTEIN,GLUTEN,MODORDELSED,FRGNMAT,OTVAR,SHRANDBROKERNALS,MOLDDAMAGE,
	                             DURUMWHEAT,BARELY,STANDINSDAMAGE,SUNN FROM VW_DOCNOLABRESULTS WHERE DOCNO = '" + docNum + @"'";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows == true)
                {
                    objM = new clsHeaderInfo();
                    // lst = new List<clsParameterMasterD>();
                    dr.Read();
                    //objM.DocDate = Convert.ToDateTime(dr["DOCDATE"]);
                    //objM.SampleQty = Convert.ToDecimal(dr["SAMPLEQTY"]);
                    //objM.FirstWeight = Convert.ToDecimal(dr["FIRSTWEIGHT"]);
                    //objM.Exp2ndWeight = Convert.ToDecimal(dr["EXP2NDWEIGHT"]);
                    //objM.NetWeight = Convert.ToDecimal(dr["NETWEIGHT"]);
                    //objM.Status = Convert.ToString(dr["STATUS"]);
                    //objM.Remarks = Convert.ToString(dr["REMARKS"]);
                    objM.Hectoliter = Convert.ToDecimal(dr["HECTOLITER"]);
                    objM.Sedimentation = Convert.ToDecimal(dr["SEDIMENTATION"]);
                    objM.Moisture = Convert.ToDecimal(dr["MOISTURE"]);
                    objM.Protein = Convert.ToDecimal(dr["PROTEIN"]);
                    objM.Gluten = Convert.ToDecimal(dr["GLUTEN"]);
                    objM.ModifiedDelyaedSed = Convert.ToDecimal(dr["MODORDELSED"]);
                    objM.ForeignMaterials = Convert.ToDecimal(dr["FRGNMAT"]);
                    objM.OtherVariants = Convert.ToDecimal(dr["OTVAR"]);
                    objM.Shruken = Convert.ToDecimal(dr["SHRANDBROKERNALS"]);
                    objM.MoldDamage = Convert.ToDecimal(dr["MOLDDAMAGE"]);
                    objM.DurumWheat = Convert.ToDecimal(dr["DURUMWHEAT"]);
                    objM.Barley = Convert.ToDecimal(dr["BARELY"]);
                    objM.StorageInsectDamage = Convert.ToDecimal(dr["STANDINSDAMAGE"]);
                    objM.Sunn = Convert.ToDecimal(dr["SUNN"]);
                    dr.Close();
                    //query = @"SELECT * FROM WBAQUALITYDATAD WHERE DOCNO = '" + docNum + @"'";
                    //cmd.CommandText = query;
                    //dr = cmd.ExecuteReader();
                    //while (dr.Read())
                    //{
                    //    objD = new clsParameterMasterD();
                    //    objD.ParamCode = Convert.ToString(dr["PARAMCODE"]);
                    //    objD.MinValue = Convert.ToString(dr["MINVALUE"]);
                    //    objD.MaxValue = Convert.ToString(dr["MAXVALUE"]);
                    //    objD.StdValue = Convert.ToString(dr["STDVALUE"]);
                    //    objD.Result = Convert.ToString(dr["RESULT"]);
                    //    lst.Add(objD);
                    //}
                    //objM.Lst = lst;
                }
                return objM;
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
        public DataTable GetQualityResults(string docNum)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT PARAMCODE,STDVALUE FROM WBAQUALITYDATAD WHERE DOCNO = '" + docNum + @"'";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("dtPARAM");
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
        public clsVehicleDetail GetVehicleDetail(string pONO)
        {
            try
            {
                clsVehicleDetail objVehicleDetail = null;               
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                /*
                string query = @"SELECT m.""U_FarmerIsDriver"", m.""U_VehicleNo"", m.""U_DriverCNIC"", m.""U_DriverName"", m.""U_DriverTel"", m.""U_DriverAddress"", 
                                 ISNULL(m.""U_ManifestNo"",'') AS ""U_ManifestNo"",ISNULL(m.""U_PerTon"",0) U_PerTon,ISNULL(m.""U_LoadedTon"",0) U_LoadedTon,
                                 ISNULL(m.""U_CustomFee"",0) U_CustomFee,ISNULL(m.""U_TestFee"",0) U_TestFee,ISNULL(m.""U_LogSupp"",'') U_LogSupp,
                                 ISNULL((SELECT c.""CardName"" FROM OCRD c WHERE c.""CardCode"" = m.""U_LogSupp""),'') AS LogSuppName,
                                 ISNULL(m.""U_TestInvNo"",'') U_TestInvNo,ISNULL(""Comments"",'') as REMARKS FROM OPOR m WHERE ""DocNum"" = '" + pONO+"'";
                */
                string query = @"SELECT 'No' AS ""U_FarmerIsDriver"",'' AS ""U_VehicleNo"",'' AS ""U_DriverCNIC"",'' AS ""U_DriverName"",'' AS ""U_DriverTel"",'' AS ""U_DriverAddress"", 
                                 '' AS  ""U_ManifestNo"",0 AS  U_PerTon,0 AS  U_LoadedTon,
                                 0 AS  U_CustomFee,0 AS  U_TestFee,'' AS  U_LogSupp,
                                 '' AS  LogSuppName,
                                 '' AS  U_TestInvNo,ISNULL(""Comments"",'') as REMARKS FROM OPOR m WHERE ""DocNum"" = '" + pONO+"'";
                
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows == true)
                {
                    objVehicleDetail = new clsVehicleDetail();
                    dr.Read();
                    objVehicleDetail.IsFarmerDriver = Convert.ToString(dr["U_FarmerIsDriver"]);
                    objVehicleDetail.VehcileNo = Convert.ToString(dr["U_VehicleNo"]);
                    objVehicleDetail.DriverCNIC = Convert.ToString(dr["U_DriverCNIC"]);
                    objVehicleDetail.DriverName = Convert.ToString(dr["U_DriverName"]);
                    objVehicleDetail.DriverTel = Convert.ToString(dr["U_DriverTel"]);
                    objVehicleDetail.DriverAddress = Convert.ToString(dr["U_DriverAddress"]);
                    objVehicleDetail.ManifestNo = Convert.ToString(dr["U_ManifestNo"]);
                    objVehicleDetail.PerTon = Convert.ToDecimal(dr["U_PerTon"]);
                    objVehicleDetail.LoadedTon = Convert.ToDecimal(dr["U_LoadedTon"]);
                    objVehicleDetail.CustomFee = Convert.ToDecimal(dr["U_CustomFee"]);
                    objVehicleDetail.TestFee = Convert.ToDecimal(dr["U_TestFee"]);
                    objVehicleDetail.LogSuppCode = Convert.ToString(dr["U_LogSupp"]);
                    objVehicleDetail.LogSuppName = Convert.ToString(dr["LogSuppName"]);
                    objVehicleDetail.TestInvoiceNo = Convert.ToString(dr["U_TestInvNo"]);
                    objVehicleDetail.Remarks = Convert.ToString(dr["REMARKS"]);
                    dr.Close();                    
                }
                return objVehicleDetail;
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

        public string GetQCDocEntry(string GRPONO)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"SELECT ""DocEntry"" FROM ""@OWBAQCF"" WHERE ""U_GRPONo"" = '"+GRPONO+"'";
                cmd.CommandType = System.Data.CommandType.Text;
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

        public void DeleteParameter(string paramCode)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"CALL USP_DELETEPARAMSETUPDATA(?,?)";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@PARAMCODE", SqlDbType.NVarChar, 50)).Value = paramCode;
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

        public clsParameterMasterM GetParameterMasterData(string itemCode)
        {
            try
            {
                clsParameterMasterM objM = null;
                clsParameterMasterD objD = null;
                List<clsParameterMasterD> lst;
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT REMARKS,0 AS CNT FROM WBAPARAMMASTERM WHERE ITEMCODE = '" +itemCode + @"'";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows == true)
                {
                    objM = new clsParameterMasterM();
                    lst = new List<clsParameterMasterD>();
                    dr.Read();
                    objM.Remarks = Convert.ToString(dr["REMARKS"]);
                    objM.Cnt = Convert.ToInt16(dr["CNT"]);
                    dr.Close();
                    query = @"SELECT d.PARAMCODE,d.MINVALUE,d.MAXVALUE,d.STDVALUE FROM WBAPARAMMASTERD d INNER JOIN 
                             ""@OQPR"" qpm ON d.PARAMCODE = qpm.""U_Code""  WHERE qpm.""U_Active"" = 'Y' AND ITEMCODE = '" + itemCode + @"' ORDER BY d.ID_COL";
                    cmd.CommandText = query;
                    dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        objD = new clsParameterMasterD();
                        objD.ParamCode = Convert.ToString(dr["PARAMCODE"]);
                        objD.MinValue = Convert.ToString(dr["MINVALUE"]);
                        objD.MaxValue = Convert.ToString(dr["MAXVALUE"]);
                        objD.StdValue = Convert.ToString(dr["STDVALUE"]);
                        lst.Add(objD);
                    }
                    objM.Lst = lst;
                }
                return objM;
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

        public string GetQCRequiredStatus()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT QCREQUIRED FROM SAPDETAIL";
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

        public decimal[] getParameterResults(clsPM objPM)
        {

            //SqlCommand cmd = new SqlCommand();
            //cmd.Connection = conn;
            //conn.Open();
            //cmd.CommandText = @"USP_EXECUTEPMRESULTS_TEST";
            //cmd.CommandType = System.Data.CommandType.StoredProcedure;

            //SqlParameter pDeduction = new SqlParameter("DEDUCTION", SqlDbType.Decimal, 11);
            //pDeduction.Direction = System.Data.ParameterDirection.Output;
            //pDeduction.Value = objPM.Deduction;
            //cmd.Parameters.Add(pDeduction);

            //SqlParameter pNetWeight = new SqlParameter("NETWEIGHT", SqlDbType.Decimal, 11);
            //pNetWeight.Direction = System.Data.ParameterDirection.Output;
            //pNetWeight.Value = objPM.NetWeight;
            //cmd.Parameters.Add(pNetWeight);

            //cmd.Parameters.Add("PM4", 4);
            //cmd.Parameters.Add("PM5", 5);
            //cmd.Parameters.Add("PM1", 1);
            //cmd.Parameters.Add("PM2", 2);
            //cmd.Parameters.Add("PM3", 3);
            
            //cmd.ExecuteNonQuery();
            //decimal[] arrresult = new decimal[2];
            //return arrresult;
            
            SqlTransaction tr = null;
            try
            {
                decimal[] arrresult= new decimal[2];
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"CALL USP_EXECUTEPMRESULTS(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
                cmd.CommandType = System.Data.CommandType.Text;

                SqlParameter pDeduction = new SqlParameter("DEDUCTION", SqlDbType.Decimal, 11);
                pDeduction.Direction = System.Data.ParameterDirection.Output;
                pDeduction.Value = objPM.Deduction;
                cmd.Parameters.Add(pDeduction);

                SqlParameter pNetWeight = new SqlParameter("NETWEIGHT", SqlDbType.Decimal, 11);
                pNetWeight.Direction = System.Data.ParameterDirection.Output;
                pNetWeight.Value = objPM.NetWeight;
                cmd.Parameters.Add(pNetWeight);

                cmd.Parameters.Add(new SqlParameter("@PM1", SqlDbType.NVarChar, 10)).Value = objPM.parameter1;
                cmd.Parameters.Add(new SqlParameter("@PM2", SqlDbType.NVarChar, 30)).Value = objPM.parameter2;
                cmd.Parameters.Add(new SqlParameter("@PM3", SqlDbType.NVarChar, 30)).Value = objPM.parameter3;
                cmd.Parameters.Add(new SqlParameter("@PM4", SqlDbType.NVarChar, 30)).Value = objPM.parameter4;
                cmd.Parameters.Add(new SqlParameter("@PM5", SqlDbType.NVarChar, 30)).Value = objPM.parameter5;
                cmd.Parameters.Add(new SqlParameter("@PM6", SqlDbType.NVarChar, 30)).Value = objPM.parameter6;
                cmd.Parameters.Add(new SqlParameter("@PM7", SqlDbType.NVarChar, 30)).Value = objPM.parameter7;
                cmd.Parameters.Add(new SqlParameter("@PM8", SqlDbType.NVarChar, 30)).Value = objPM.parameter8;
                cmd.Parameters.Add(new SqlParameter("@PM9", SqlDbType.NVarChar, 30)).Value = objPM.parameter9;
                cmd.Parameters.Add(new SqlParameter("@PM10", SqlDbType.NVarChar, 30)).Value = objPM.parameter10;
                cmd.Parameters.Add(new SqlParameter("@PM11", SqlDbType.NVarChar, 30)).Value = objPM.parameter11;
                cmd.Parameters.Add(new SqlParameter("@PM12", SqlDbType.NVarChar, 30)).Value = objPM.parameter12;
                cmd.Parameters.Add(new SqlParameter("@PM13", SqlDbType.NVarChar, 30)).Value = objPM.parameter13;
                cmd.Parameters.Add(new SqlParameter("@PM14", SqlDbType.NVarChar, 30)).Value = objPM.parameter14;
                cmd.Parameters.Add(new SqlParameter("@PM15", SqlDbType.NVarChar, 30)).Value = objPM.parameter15;
                cmd.Parameters.Add(new SqlParameter("@PM16", SqlDbType.NVarChar, 30)).Value = objPM.parameter16;
                cmd.Parameters.Add(new SqlParameter("@PM17", SqlDbType.NVarChar, 30)).Value = objPM.parameter17;
                cmd.Parameters.Add(new SqlParameter("@PM18", SqlDbType.NVarChar, 30)).Value = objPM.parameter18;
                cmd.Parameters.Add(new SqlParameter("@PM19", SqlDbType.NVarChar, 30)).Value = objPM.parameter19;
                cmd.Parameters.Add(new SqlParameter("@PM20", SqlDbType.NVarChar, 30)).Value = objPM.parameter20;

                cmd.ExecuteNonQuery();
                
                arrresult[0] = Convert.ToDecimal(cmd.Parameters["DEDUCTION"].Value);
                arrresult[1] = Convert.ToDecimal(cmd.Parameters["NETWEIGHT"].Value);

                return arrresult;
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

        public decimal[] getParameterResults(string DocNo, string ItemCode, decimal GrossWeight, decimal TareWeight, DataTable QCResults,DataTable AllParameters)
        {
            try
            {
                string PValue = "1";
                DataRow[] dra;
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"USP_CALCULATEQCDEDUCTIONANDNETQTY";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                SqlParameter pDeduction = new SqlParameter("DEDUCTION", SqlDbType.Decimal, 11);
                pDeduction.Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters.Add(pDeduction);

                SqlParameter pNetWeight = new SqlParameter("NETWEIGHT", SqlDbType.Decimal, 11);
                pNetWeight.Direction = System.Data.ParameterDirection.Output;
                cmd.Parameters.Add(pNetWeight);
                cmd.Parameters.Add(new SqlParameter("DOCNO", SqlDbType.Int, 11)).Value = DocNo;
                cmd.Parameters.Add(new SqlParameter("ITEMCODE", SqlDbType.NVarChar, 50)).Value = ItemCode;
                cmd.Parameters.Add(new SqlParameter("GROSSWEIGHT", SqlDbType.Decimal, 9)).Value = GrossWeight;
                cmd.Parameters.Add(new SqlParameter("TAREWEIGHT", SqlDbType.Decimal, 9)).Value = TareWeight;
                foreach(DataRow dr in AllParameters.Rows)
                {
                    dra = QCResults.Select("PARAMCODE = '" + Convert.ToString(dr["PARAMCODE"]) + "'");
                    if (dra != null && dra.Length > 0)
                        PValue = string.IsNullOrEmpty(Convert.ToString(dra[0]["STDVALUE"])) ? "0": Convert.ToString(dra[0]["STDVALUE"]);
                    else
                        PValue = "0";
                    cmd.Parameters.Add(new SqlParameter(Convert.ToString(dr["PARAMCODE"]), SqlDbType.NVarChar, 50)).Value = PValue;
                }                
                cmd.ExecuteNonQuery();
                decimal[] arrresult = new decimal[2];
                arrresult[0] = Convert.ToDecimal(cmd.Parameters["DEDUCTION"].Value);
                arrresult[1] = Convert.ToDecimal(cmd.Parameters["NETWEIGHT"].Value);
                return arrresult;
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

        public string GetQualityStatus(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT STATUS FROM WBAQUALITYDATAM WHERE TO_VARCHAR(DOCNO) = '" + docNo + @"'";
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

        public void UpdateQualityStatus(string docNo, string status)
        {
            SqlTransaction tr = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                tr = conn.BeginTransaction();
                cmd.Transaction = tr;
                cmd.CommandText = @"CALL USP_UPDATEQUALITYSTATUS(?,?,?)";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value =  docNo;                
                cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 50)).Value = status;                
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.NVarChar, 50)).Value = UserAuthorization.AddUser;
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

        public void InsertQualityData(clsParameterMasterM objParameterMasterM)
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
                cmd.CommandText = @"CALL USP_INSERTQUALITYMDATA(?,?,?,?,?,?,?,?,?,?,?)";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = objParameterMasterM.DocNO;
                cmd.Parameters.Add(new SqlParameter("@DOCDATE", SqlDbType.Date, 8)).Value = objParameterMasterM.DocDate;
                cmd.Parameters.Add(new SqlParameter("@ITEMCODE", SqlDbType.NVarChar, 50)).Value = objParameterMasterM.ItemCode;
                cmd.Parameters.Add(new SqlParameter("@WHSCODE", SqlDbType.NVarChar, 50)).Value = objParameterMasterM.WhsCode;
                cmd.Parameters.Add(new SqlParameter("@REMARKS", SqlDbType.NVarChar, 4000)).Value = objParameterMasterM.Remarks;
                cmd.Parameters.Add(new SqlParameter("@SAMPLEQTY", SqlDbType.Decimal, 9)).Value = objParameterMasterM.SampleQty;
                cmd.Parameters.Add(new SqlParameter("@FIRSTWEIGHT", SqlDbType.Decimal, 9)).Value = objParameterMasterM.FirstWeight;
                cmd.Parameters.Add(new SqlParameter("@EXP2NDWEIGHT", SqlDbType.Decimal, 9)).Value = objParameterMasterM.Exp2ndWeight;
                cmd.Parameters.Add(new SqlParameter("@NETWEIGHT", SqlDbType.Decimal, 9)).Value = objParameterMasterM.NetWeight;
                cmd.Parameters.Add(new SqlParameter("@DEDUCTION", SqlDbType.Decimal, 9)).Value = objParameterMasterM.QCDeduction;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.NVarChar, 50)).Value = UserAuthorization.AddUser;
                cmd.ExecuteNonQuery();
                if (objParameterMasterM.Lst != null && objParameterMasterM.Lst.Count > 0)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"CALL USP_INSERTQUALITYDDATA(?,?,?,?,?,?,?,?)";
                    cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = objParameterMasterM.DocNO;
                    SqlParameter pParamCode = new SqlParameter("@PARAMCODE", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pParamCode);
                    SqlParameter pMinValue = new SqlParameter("@MINVALUE", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pMinValue);
                    SqlParameter pMaxValue = new SqlParameter("@MAXVALUE", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pMaxValue);
                    SqlParameter pStdValue = new SqlParameter("@STDVALUE", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pStdValue);
                    SqlParameter pResult = new SqlParameter("@RESULT", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pResult);
                    SqlParameter pRemarks = new SqlParameter("@REMARKS", SqlDbType.NVarChar, 250);
                    cmd.Parameters.Add(pRemarks);
                    SqlParameter pId_Col = new SqlParameter("@IId_Col", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pId_Col);
                    pId_Col.Direction = ParameterDirection.InputOutput;
                    foreach (clsParameterMasterD objDetail in objParameterMasterM.Lst)
                    {
                        pParamCode.Value = objDetail.ParamCode;
                        pMinValue.Value = objDetail.MinValue;
                        pMaxValue.Value = objDetail.MaxValue;
                        pStdValue.Value = objDetail.StdValue;
                        pResult.Value = objDetail.Result;
                        pRemarks.Value = objDetail.Remarks;
                        pId_Col.Value = objDetail.Id_Col;
                        cmd.ExecuteNonQuery();
                        deleteditems = deleteditems + Convert.ToString(cmd.Parameters["@IId_Col"].Value) + ",";
                    }
                    deleteditems = deleteditems + "0";
                    cmd.Parameters.Clear();
                    cmd.CommandText = "DELETE FROM WBAQUALITYDATAD WHERE DOCNO = " + objParameterMasterM.DocNO + "AND  IID_COL NOT IN (" + deleteditems+ ")";
                    cmd.ExecuteNonQuery();
                }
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

        public void InsertParamSetupData(string paramCode, string paramName)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"CALL USP_INSERTPARAMSETUPDATA(?,?,?)";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@PARAMCODE", SqlDbType.NVarChar, 50)).Value = paramCode;
                cmd.Parameters.Add(new SqlParameter("@PARAMNAME", SqlDbType.NVarChar, 100)).Value = paramName;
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

        public void InsertParamMasterData(clsParameterMasterM objParameterMasterM)
        {
            SqlTransaction tr = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                tr = conn.BeginTransaction();
                cmd.Transaction = tr;
                cmd.CommandText = @"CALL USP_INSERTPARAMMASTERMDATA(?,?,?)";
                cmd.CommandType = System.Data.CommandType.Text;                
                cmd.Parameters.Add(new SqlParameter("@ITEMCODE", SqlDbType.NVarChar, 50)).Value = objParameterMasterM.ItemCode;
                cmd.Parameters.Add(new SqlParameter("@REMARKS", SqlDbType.NVarChar, 4000)).Value = objParameterMasterM.Remarks;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.NVarChar, 50)).Value = UserAuthorization.AddUser;
                cmd.ExecuteNonQuery();
                if (objParameterMasterM.Lst != null && objParameterMasterM.Lst.Count > 0)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"CALL USP_INSERTPARAMMASTERDDATA(?,?,?,?,?)";
                    cmd.Parameters.Add(new SqlParameter("@ITEMCODE", SqlDbType.NVarChar, 50)).Value = objParameterMasterM.ItemCode;
                    SqlParameter pParamCode = new SqlParameter("@PARAMCODE", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pParamCode);
                    SqlParameter pMinValue = new SqlParameter("@MINVALUE", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pMinValue);
                    SqlParameter pMaxValue = new SqlParameter("@MAXVALUE", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pMaxValue);
                    SqlParameter pStdValue = new SqlParameter("@STDVALUE", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pStdValue);
                    foreach (clsParameterMasterD objDetail in objParameterMasterM.Lst)
                    {
                        pParamCode.Value = objDetail.ParamCode;
                        pMinValue.Value = objDetail.MinValue;
                        pMaxValue.Value = objDetail.MaxValue;
                        pStdValue.Value = objDetail.StdValue;
                        cmd.ExecuteNonQuery();
                    }
                }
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

        public void DeleteParamMasterData(string itemCode)
        {
            SqlTransaction tr = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                tr = conn.BeginTransaction();
                cmd.Transaction = tr;
                cmd.CommandText = @"CALL USP_DELETEPARAMMASTERDDATA(?,?)";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@ItemCode", SqlDbType.NVarChar, 50)).Value = itemCode;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.NVarChar, 50)).Value = UserAuthorization.AddUser;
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

        public DataTable GetAllParameters()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT m.PARAMCODE,m.PARAMNAME,(SELECT COUNT(*) FROM WBAPARAMMASTERD d WHERE d.PARAMCODE = m.PARAMCODE) AS CNT FROM VW_QUALITYPARAMETERWBA m ORDER BY m.PARAMNAME";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("dtPARAM");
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
        public DataTable GetActiveParameters()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT m.PARAMCODE,m.PARAMNAME,(SELECT COUNT(*) FROM WBAPARAMMASTERD d WHERE d.PARAMCODE = m.PARAMCODE) AS CNT 
                                 FROM VW_QUALITYPARAMETERWBA m WHERE m.ISACTIVE = 'Y' ORDER BY m.PARAMNAME";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("dtPARAM");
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

        public DataTable GetQualityResults(string pONO, string gRPONO)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBAQUALITYRESULTS WHERE PONO = '" + pONO + "' AND GRPONO = '" + gRPONO + "'";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("QCRESULTS");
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

        public DataTable GetBusinessPartnerData(string vCardType, string search, string searchBy)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT CARDCODE,CARDNAME FROM VW_BUSINESSPARTNER WHERE UPPER(" + searchBy + ") LIKE UPPER('%" + search + "%') AND CARDTYPE = '"+vCardType +"' ORDER BY CARDNAME";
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


        public DataTable GetItems(string vItemCode, string search, string searchBy)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT ItemCode,ItemName FROM OITM WHERE UPPER(" + searchBy + ") LIKE UPPER('%" + search + "%')";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("ITMDATA");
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

        public void DeleteGRPOTempData(DataTable dtDeleteTempVendData)
        {
            SqlTransaction tr = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                tr = conn.BeginTransaction();
                cmd.Transaction = tr;
                cmd.CommandText = @"CALL USP_DELETEGRPOTEMPVENDORDATA(?)";
                cmd.CommandType = System.Data.CommandType.Text;
                SqlParameter pDocNum = new SqlParameter("@DOCNO", SqlDbType.Int, 11);
                cmd.Parameters.Add(pDocNum);
                foreach (DataRow row in dtDeleteTempVendData.Rows)
                {
                    pDocNum.Value = Convert.ToInt32(row["DocNum"]);
                    cmd.ExecuteNonQuery();
                }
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

        public void InsertQualityResults(clsHeaderInfo objHeaderInfo)
        {
            SqlTransaction tr = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                tr = conn.BeginTransaction();
                cmd.Transaction = tr;
                cmd.CommandText = @"CALL USP_INSERTQUALITYRESULTS(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
                cmd.CommandType = System.Data.CommandType.Text;                
                cmd.Parameters.Add(new SqlParameter("@PONO", SqlDbType.Int, 11)).Value = objHeaderInfo.PONo;
                cmd.Parameters.Add(new SqlParameter("@GRPONO", SqlDbType.Int, 11)).Value = objHeaderInfo.GRPONo;
                cmd.Parameters.Add(new SqlParameter("@DOCDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.DocDate;
                cmd.Parameters.Add(new SqlParameter("@HECTOLITER", SqlDbType.Decimal, 12)).Value = objHeaderInfo.Hectoliter;
                cmd.Parameters.Add(new SqlParameter("@SEDIMENTATION", SqlDbType.Decimal, 12)).Value = objHeaderInfo.Sedimentation;
                cmd.Parameters.Add(new SqlParameter("@MOISTURE", SqlDbType.Decimal, 12)).Value = objHeaderInfo.Moisture;
                cmd.Parameters.Add(new SqlParameter("@PROTEIN", SqlDbType.Decimal, 12)).Value = objHeaderInfo.Protein;
                cmd.Parameters.Add(new SqlParameter("@GLUTEN", SqlDbType.Decimal, 12)).Value = objHeaderInfo.Gluten;
                cmd.Parameters.Add(new SqlParameter("@MODDELSED", SqlDbType.Decimal, 12)).Value = objHeaderInfo.ModifiedDelyaedSed;
                cmd.Parameters.Add(new SqlParameter("@FOREIGNMATERIAL", SqlDbType.Decimal, 12)).Value = objHeaderInfo.ForeignMaterials;
                cmd.Parameters.Add(new SqlParameter("@OTHERVARITIES", SqlDbType.Decimal, 12)).Value = objHeaderInfo.OtherVariants;
                cmd.Parameters.Add(new SqlParameter("@SHRUKENBROKEN", SqlDbType.Decimal, 12)).Value = objHeaderInfo.Shruken;
                cmd.Parameters.Add(new SqlParameter("@MOLDDAMAGE", SqlDbType.Decimal, 12)).Value = objHeaderInfo.MoldDamage;
                cmd.Parameters.Add(new SqlParameter("@BARLEY", SqlDbType.Decimal, 12)).Value = objHeaderInfo.Barley;
                cmd.Parameters.Add(new SqlParameter("@STORAGEINSECT", SqlDbType.Decimal, 12)).Value = objHeaderInfo.StorageInsectDamage;
                cmd.Parameters.Add(new SqlParameter("@SUNN", SqlDbType.Decimal, 12)).Value = objHeaderInfo.Sunn;
                cmd.Parameters.Add(new SqlParameter("@DURUMWHEAT", SqlDbType.Decimal, 12)).Value = objHeaderInfo.DurumWheat;
                //cmd.Parameters.Add(new SqlParameter("@EXPSECONDWT", SqlDbType.Decimal, 12)).Value = objHeaderInfo.ExpectedSecondWt;
                cmd.Parameters.Add(new SqlParameter("@MANIFESTNO", SqlDbType.NVarChar, 15)).Value = objHeaderInfo.ManifestNo;
                //cmd.Parameters.Add(new SqlParameter("@NETWEIGHT", SqlDbType.Decimal, 12)).Value = objHeaderInfo.NetWeight;
                cmd.Parameters.Add(new SqlParameter("@LOGISTICSUPP", SqlDbType.NVarChar, 15)).Value = objHeaderInfo.LogisticSupplier;
                cmd.Parameters.Add(new SqlParameter("@PERTONLOG", SqlDbType.Decimal, 12)).Value = objHeaderInfo.PerTonLog;
                cmd.Parameters.Add(new SqlParameter("@WHEATLOADEDTON", SqlDbType.Decimal, 12)).Value = objHeaderInfo.WheatLoadedTons;
                cmd.Parameters.Add(new SqlParameter("@CUSTOMFEE", SqlDbType.Decimal, 12)).Value = objHeaderInfo.CustomFee;
                cmd.Parameters.Add(new SqlParameter("@TESTFEE", SqlDbType.Decimal, 12)).Value = objHeaderInfo.TestFee;
                cmd.Parameters.Add(new SqlParameter("@TESTINVOICENO", SqlDbType.NVarChar, 10)).Value = objHeaderInfo.TestInvoiceNo;
                cmd.Parameters.Add(new SqlParameter("@REMARKS", SqlDbType.NVarChar, 500)).Value = objHeaderInfo.Remarks;
                cmd.Parameters.Add(new SqlParameter("@USERCODE", SqlDbType.Int, 11)).Value = objHeaderInfo.UserCode;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.AddUser;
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

        public string GetUomCode(string PONO, string POLineNum, string itemCode)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT CASE WHEN o.""UomName"" = 'Tons' AND 
                                 ISNULL((SELECT i.""InvntryUom"" FROM OITM i WHERE i.""ItemCode"" = d.""ItemCode""),'') = 'Tons'
                                 THEN d.""UomCode"" ELSE 'Manual' END AS UOMCode FROM OPOR m
                                 INNER JOIN POR1 d ON m.""DocEntry"" = d.""DocEntry""
                                 LEFT JOIN OUOM o ON d.""UomEntry"" = o.""UomEntry""
                                 WHERE m.""DocNum"" = '" + PONO + @"' AND d.""LineNum"" = '" + POLineNum + @"' AND d.""ItemCode"" = '" + itemCode + "'";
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

        public string GetDeductionBasedOn(string PONO)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT ISNULL(""U_DedBaseOn"",'Q') FROM OPOR m  WHERE m.""DocNum"" = '" + PONO + @"'";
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
        public string GetGRPOUomCode(string GRPONO, string GRPOLineNum, string itemCode)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT CASE WHEN o.""UomName"" = 'Tons' AND 
                                 ISNULL((SELECT i.""InvntryUom"" FROM OITM i WHERE i.""ItemCode"" = d.""ItemCode""),'') = 'Tons'
                                 THEN d.""UomCode"" ELSE 'Manual' END AS UOMCode FROM OPDN m
                                 INNER JOIN PDN1 d ON m.""DocEntry"" = d.""DocEntry""
                                 LEFT JOIN OUOM o ON d.""UomEntry"" = o.""UomEntry""
                                 WHERE m.""DocNum"" = '" + GRPONO + @"' AND d.""LineNum"" = '" + GRPOLineNum + @"' AND d.""ItemCode"" = '" + itemCode + "'";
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

        public clsUomCodes GetUomDetail(string PONO, string POLineNum, string itemCode)
        {
            try
            {
                clsUomCodes objUomCode = new clsUomCodes();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT ISNULL((SELECT nn.""Series"" FROM NNM1 nn WHERE nn.""SeriesName"" = n.""SeriesName"" AND nn.""ObjectCode"" = '20'), 
                                 (SELECT MIN(nn.""Series"") FROM NNM1 nn WHERE nn.""ObjectCode"" = '20' AND nn.""Locked"" = 'N')) AS ""Series"",CASE WHEN d.""UomCode"" = 'Manual' THEN 'Liters' ELSE o.""UomName"" END AS ""SalesUom"", 
                                 ISNULL((SELECT i.""InvntryUom"" FROM OITM i WHERE i.""ItemCode"" = d.""ItemCode""),'') AS ""InventoryUom"",m.""BPLId"",m.""BPLName"" FROM OPOR m
                                 INNER JOIN POR1 d ON m.""DocEntry"" = d.""DocEntry""
                                 INNER JOIN NNM1 n ON m.""Series"" = n.""Series""
                                 LEFT JOIN OUOM o ON d.""UomEntry"" = o.""UomEntry""
                                 WHERE m.""DocNum"" = '" + PONO + @"' AND d.""LineNum"" = '" + POLineNum + @"' AND d.""ItemCode"" = '" + itemCode + "'";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    dr.Read();
                    objUomCode.SaleUom = Convert.ToString(dr["SalesUom"]);
                    objUomCode.InventoryUom = Convert.ToString(dr["InventoryUom"]);
                    objUomCode.Branch = Convert.ToString(dr["BPLId"]);
                    objUomCode.BranchName = Convert.ToString(dr["BPLName"]);
                    objUomCode.Series = Convert.ToString(dr["Series"]);
                }
                return objUomCode;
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

        public clsUomCodes GetGRPOUomDetail(string GRPONO, string GRPOLineNum, string itemCode)
        {
            try
            {
                clsUomCodes objUomCode = new clsUomCodes();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT ISNULL((SELECT nn.""Series"" FROM NNM1 nn WHERE nn.""SeriesName"" = n.""SeriesName"" AND nn.""ObjectCode"" = '21'), 
                                 (SELECT MIN(nn.""Series"") FROM NNM1 nn WHERE nn.""ObjectCode"" = '21' AND nn.""Locked"" = 'N')) AS ""Series"",CASE WHEN d.""UomCode"" = 'Manual' THEN 'Liters' ELSE o.""UomName"" END AS ""SalesUom"", 
                                 ISNULL((SELECT i.""InvntryUom"" FROM OITM i WHERE i.""ItemCode"" = d.""ItemCode""),'') AS ""InventoryUom"",m.""BPLId"",m.""BPLName"" FROM OPDN m
                                 INNER JOIN PDN1 d ON m.""DocEntry"" = d.""DocEntry""
                                 INNER JOIN NNM1 n ON m.""Series"" = n.""Series""
                                 LEFT JOIN OUOM o ON d.""UomEntry"" = o.""UomEntry""
                                 WHERE m.""DocNum"" = '" + GRPONO + @"' AND d.""LineNum"" = '" + GRPOLineNum + @"' AND d.""ItemCode"" = '" + itemCode + "'";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    dr.Read();
                    objUomCode.SaleUom = Convert.ToString(dr["SalesUom"]);
                    objUomCode.InventoryUom = Convert.ToString(dr["InventoryUom"]);
                    objUomCode.Branch = Convert.ToString(dr["BPLId"]);
                    objUomCode.BranchName = Convert.ToString(dr["BPLName"]);
                    objUomCode.Series = Convert.ToString(dr["Series"]);
                }
                return objUomCode;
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
        public void DeleteGRPOData(string docNum)
        {
            SqlTransaction tr = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                tr = conn.BeginTransaction();
                cmd.Transaction = tr;
                cmd.CommandText = @"CALL USP_DELETEGRPODATA(?)";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = docNum;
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

        public Int32 IsRecordAlreadyExists(DateTime tDate, string vehicleNo, string driverName,string form)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = "";
                if (form == "GRPO")
                    query = @"SELECT COUNT(*) FROM WBAOPDN WHERE DOCDATE = @TDATE AND UPPER(VEHICLENO) = @VEHICLENO AND STATUS <> 'Canceled' AND CAST(DOCNO AS VARCHAR) NOT IN (SELECT ISNULL(dd.""U_WeghRef"",'') FROM OPDN mm
                              INNER JOIN PDN1 dd ON mm.""DocEntry"" = dd.""DocEntry"" WHERE dd.""U_WeghRef"" IS NOT NULL AND dd.""U_WeghRef"" <> '')";
                else if (form == "GoodsReturn")
                    query = @"SELECT COUNT(*) FROM WBAORPD WHERE DOCDATE = @TDATE AND UPPER(VEHICLENO) = @VEHICLENO AND STATUS <> 'Canceled' AND CAST(DOCNO AS VARCHAR) NOT IN (SELECT ISNULL(dd.""U_WeghRef"",'') FROM ORPD mm
                              INNER JOIN RPD1 dd ON mm.""DocEntry"" = dd.""DocEntry"" WHERE dd.""U_WeghRef"" IS NOT NULL AND dd.""U_WeghRef"" <> '')";
                cmd.CommandText = query;
                cmd.Parameters.Add(new SqlParameter("@TDATE", SqlDbType.Date, 8)).Value = tDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLENO", SqlDbType.NVarChar, 50)).Value = vehicleNo;
                return Convert.ToInt32(cmd.ExecuteScalar());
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
                string query = @"SELECT ISNULL(MAX(TRATE),-1) FROM VW_WBATOLERANCE WHERE TNAME = @ITEMGROUP";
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
        public DataTable GetUnPostedData(string docType, string search, string searchBy)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = null;
                if (docType == "GRPO")
                    query = @"SELECT *,SPACE(10) AS SNO FROM VW_WBAGRPODATA x WHERE STATUS <> 'Canceled' AND SAPNO = 0 AND GROSSWEIGHT > 0 
                              AND TAREWEIGHT > 0 AND NETWEIGHT > 0  AND UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%') 
                              ORDER BY x.DOCNO";
                else if (docType == "GoodsReturn")
                    query = @"SELECT * FROM VW_WBAGOODSRETURNDATA x WHERE SAPNO = 0 AND GROSSWEIGHT > 0 AND TAREWEIGHT > 0 AND NETWEIGHT > 0 
                              AND UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%') 
                              ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("UNPOSTEDDATA");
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
        public DataTable GetUnPostedData(string docType, string search, string searchBy, DateTime DateFrom, DateTime DateTo, string VendorName, string PONO, string ItemCode, string Barge)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = null;
                if (docType == "GRPO")
                {
                    if (searchBy != "SecWeightDate")
                        query = @"SELECT *,SPACE(10) AS SNO FROM VW_WBAGRPODATA x WHERE STATUS <> 'Canceled' AND (SAPNO = 0 OR SAPDGRPONO = 0) AND GROSSWEIGHT > 0 
                              AND TAREWEIGHT > 0 AND NETWEIGHT > 0  AND UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%') 
                              AND DOCDATE >= '" + DateFrom.ToString("yyyyMMdd") + "' AND DOCDATE <= '" + DateTo.ToString("yyyyMMdd") + @"' 
                              AND UPPER(ItemCode) LIKE '%" + ItemCode.ToUpper() + "%' AND PONO LIKE '%" + PONO + @"%'  
                               AND UPPER(CARDNAME) LIKE '%" + VendorName.ToUpper() + "%' AND BARGEDESC LIKE '%" + Barge + @"%'
                              ORDER BY x.DOCNO";
                    else
                        query = @"SELECT *,SPACE(10) AS SNO FROM VW_WBAGRPODATA x WHERE STATUS <> 'Canceled' AND (SAPNO = 0 OR SAPDGRPONO = 0) AND GROSSWEIGHT > 0 
                              AND TAREWEIGHT > 0 AND NETWEIGHT > 0  AND CONVERT(VARCHAR(10),VEHICLEDISCHDATE,103) LIKE UPPER('%" + search + @"%') 
                              AND DOCDATE >= '" + DateFrom.ToString("yyyyMMdd") + "' AND DOCDATE <= '" + DateTo.ToString("yyyyMMdd") + @"' 
                              AND UPPER(ItemCode) LIKE '%" + ItemCode.ToUpper() + "%' AND PONO LIKE '%" + PONO + @"%'  
                               AND UPPER(CARDNAME) LIKE '%" + VendorName.ToUpper() + "%' AND BARGEDESC LIKE '%" + Barge + @"%'
                              ORDER BY x.DOCNO";

                }
                else if (docType == "GoodsReturn")
                    query = @"SELECT * FROM VW_WBAGOODSRETURNDATA x WHERE SAPNO = 0 AND GROSSWEIGHT > 0 AND TAREWEIGHT > 0 AND NETWEIGHT > 0 
                              AND UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%') 
                              ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("UNPOSTEDDATA");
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


        public void UpdateGoodsReturnPostStatus(string docNo, string message)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"CALL USP_UPDATEGOODSRETURNPOSTSTATUS(?,?)";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = docNo;
                cmd.Parameters.Add(new SqlParameter("@POSTSTATUS", SqlDbType.NVarChar, 500)).Value = message;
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

        public DataTable GetGoodsReturnDATAByDocNo(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBAGOODSRETURNDATA x WHERE DOCNO = " + docNo + " ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("GOODSRETURNDATA");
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

        public DataTable GetGoodsReturnData(string status)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBAGOODSRETURNDATA m ORDER BY m.DOCNO";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("GRPODATA");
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

        public string InsertGoodsReturnData(clsHeaderInfo objHeaderInfo)
        {
            SqlTransaction tr = null; ;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                tr = conn.BeginTransaction();
                cmd.CommandText = @"CALL USP_INSERTGOODSRETURNM(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
                cmd.CommandType = System.Data.CommandType.Text;
                SqlParameter pDocNo = new SqlParameter("@DOCNO", SqlDbType.Int, 11);
                pDocNo.Direction = System.Data.ParameterDirection.InputOutput;
                pDocNo.Value = objHeaderInfo.DocNo;
                cmd.Transaction = tr;
                cmd.Parameters.Add(pDocNo);
                cmd.Parameters.Add(new SqlParameter("@DOCDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.DocDate;
                cmd.Parameters.Add(new SqlParameter("@SCALE", SqlDbType.NVarChar, 10)).Value = objHeaderInfo.Scale;
                cmd.Parameters.Add(new SqlParameter("@STATUS", SqlDbType.NVarChar, 20)).Value = objHeaderInfo.Status;
                cmd.Parameters.Add(new SqlParameter("@CARDCODE", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.CardCode;
                cmd.Parameters.Add(new SqlParameter("@VEHICLENO", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.VehcileNo;
                cmd.Parameters.Add(new SqlParameter("@DRIVERNAME", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.DriverName;
                cmd.Parameters.Add(new SqlParameter("@DRIVERCNIC", SqlDbType.NVarChar, 20)).Value = objHeaderInfo.DriverCNIC;
                cmd.Parameters.Add(new SqlParameter("@DRIVERTEL", SqlDbType.NVarChar, 20)).Value = objHeaderInfo.DriverTel;
                cmd.Parameters.Add(new SqlParameter("@DRIVERADD", SqlDbType.NVarChar, 100)).Value = objHeaderInfo.DriverAddress;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEARRDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.VehicleArrDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEARRTIME", SqlDbType.Time, 11)).Value = objHeaderInfo.VehicleArrTime;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEDISCHDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.VehicleDisDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEDISCHTIME", SqlDbType.Time, 11)).Value = objHeaderInfo.VehicleDisTime;
                cmd.Parameters.Add(new SqlParameter("@REMARKS1", SqlDbType.NVarChar, 500)).Value = objHeaderInfo.Remarks1;
                cmd.Parameters.Add(new SqlParameter("@REMARKS2", SqlDbType.NVarChar, 500)).Value = objHeaderInfo.Remarks2;
                cmd.Parameters.Add(new SqlParameter("@STATUSREMARKS", SqlDbType.NVarChar, 500)).Value = objHeaderInfo.StatusRemarks;
                cmd.Parameters.Add(new SqlParameter("@USERCODE", SqlDbType.Int, 11)).Value = objHeaderInfo.UserCode;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.AddUser;
                cmd.Parameters.Add(new SqlParameter("@STATION", SqlDbType.NVarChar, 20)).Value = objHeaderInfo.Station;
                cmd.ExecuteNonQuery();
                objHeaderInfo.DocNo = Convert.ToInt32(cmd.Parameters["@DOCNO"].Value);
                if (objHeaderInfo.LstDetailInfo != null && objHeaderInfo.LstDetailInfo.Count > 0)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"CALL USP_INSERTGOODSRETURND(?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
                    cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = objHeaderInfo.DocNo;

                    SqlParameter pGRPONo = new SqlParameter("@GRPONO", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pGRPONo);
                    SqlParameter pGRPODocEntry = new SqlParameter("@GRPODOCENTRY", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pGRPODocEntry);
                    SqlParameter pLineNum = new SqlParameter("@LINENUM", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pLineNum);
                    SqlParameter pItemCode = new SqlParameter("@ITEMCODE", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pItemCode);
                    SqlParameter pWhsCode = new SqlParameter("@WHSCODE", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pWhsCode);
                    SqlParameter pGRPOQty = new SqlParameter("@GRPOQTY", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pGRPOQty);
                    SqlParameter pGRPOBALQty = new SqlParameter("@GRPOBALQTY", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pGRPOBALQty);
                    SqlParameter pGrossWeight = new SqlParameter("@GROSSWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pGrossWeight);
                    SqlParameter pTareWeight = new SqlParameter("@TAREWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pTareWeight);
                    SqlParameter pNetWeight = new SqlParameter("@NETWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pNetWeight);
                    SqlParameter pPostedWeight = new SqlParameter("@POSTEDWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pPostedWeight);
                    SqlParameter pDensity = new SqlParameter("@DENSITY", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pDensity);
                    SqlParameter pBatchNo = new SqlParameter("@BATCHNO", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pBatchNo);
                    foreach (clsDetailInfo objDetail in objHeaderInfo.LstDetailInfo)
                    {
                        pGRPONo.Value = objDetail.PONo;
                        pGRPODocEntry.Value = objDetail.PODocEntry;
                        pLineNum.Value = objDetail.LineNum;
                        pItemCode.Value = objDetail.ItemCode;
                        pWhsCode.Value = objDetail.WhsCode;
                        pGRPOQty.Value = objDetail.POQty;
                        pGRPOBALQty.Value = objDetail.POBalQty;
                        pGrossWeight.Value = objDetail.GrossWeightKgs;
                        pTareWeight.Value = objDetail.TareWeightKgs;
                        pNetWeight.Value = objDetail.NetWeightKgs;
                        pPostedWeight.Value = objDetail.PostedWeight;
                        pDensity.Value = objDetail.Density;
                        pBatchNo.Value = objDetail.BatchNo;
                        cmd.ExecuteNonQuery();
                    }
                }
                tr.Commit();
                return objHeaderInfo.DocNo.ToString();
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

        public DataTable GetOpenGRPOS(string CardCode,string search, string searchby,string stroperator)
        {
            try
            {
                if (stroperator == "EqualTo")
                    search = " = UPPER('" + search + "')";
                else if (stroperator == "StartsWith")
                    search = " LIKE UPPER('" + search + "%')";
                else if (stroperator == "EndsWith")
                    search = " LIKE UPPER('%" + search + "')";
                else
                    search = " LIKE UPPER('%" + search + "%')";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT TOP 1500 * FROM VW_OPENGRPOS WHERE UPPER(" + searchby + ") " + search + " AND CARDCODE LIKE '%"+CardCode+ @"%' 
                                 AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY DOCDATE DESC,DOCNUM DESC";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("PODATA");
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

        public DataTable GetGoodsReturnData(string status, string search, string searchBy, string stroperator, DateTime DateFrom, DateTime DateTo)
        {
            try
            {
                string filter = "";
                
                if (status == "All")
                    filter = "1 = 1 AND ";
                else if (status == "Posted")
                    filter = "SAPNO <> 0 AND STATUS <> 'Canceled' AND ";
                else if (status == "Unposted")
                    filter = "SAPNO = 0 AND STATUS <> 'Canceled' AND ";
                else if (status == "Canceled")
                    filter = "STATUS = 'Canceled' AND ";
                if (stroperator == "EqualTo")
                    search = " = UPPER('" + search + "')";
                else if (stroperator == "StartsWith")
                    search = " LIKE UPPER('" + search + "%')";
                else if (stroperator == "EndsWith")
                    search = " LIKE UPPER('%" + search + "')";
                else
                    search = " LIKE UPPER('%" + search + "%')";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT TOP 1000 * FROM VW_WBAGOODSRETURNDATA x WHERE " + filter + " UPPER(" + searchBy + ") " + search + @"
                                 AND DOCDATE >= '" + DateFrom.ToString("yyyyMMdd") + "' AND DOCDATE <= '" + DateTo.ToString("yyyyMMdd") + @"' 
                                 AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("GOODSRETURNDATA");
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

        public void UpdateGRPOPostStatus(string docNo, string message,string SAPDocNum,string PONo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"USP_UPDATEGRPOPOSTSTATUS";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.NVarChar, 5000)).Value = docNo;
                cmd.Parameters.Add(new SqlParameter("@POSTSTATUS", SqlDbType.NVarChar, 500)).Value = message;
                cmd.Parameters.Add(new SqlParameter("@SAPDOCNUM", SqlDbType.Int, 11)).Value = SAPDocNum;
                cmd.Parameters.Add(new SqlParameter("@PONO", SqlDbType.Int, 11)).Value = PONo;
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
        public void UpdateGRPOPostStatus(string docNo, string message, string SAPDocNum)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"USP_UPDATEGRPOPOSTSTATUS";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.NVarChar, 5000)).Value = docNo;
                cmd.Parameters.Add(new SqlParameter("@POSTSTATUS", SqlDbType.NVarChar, 500)).Value = message;
                cmd.Parameters.Add(new SqlParameter("@SAPDOCNUM", SqlDbType.Int, 11)).Value = SAPDocNum;
                cmd.Parameters.Add(new SqlParameter("@PONO", SqlDbType.Int, 11)).Value = 0;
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
        public DataTable GetGRPODATAByDocNo(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBAGRPODATA x WHERE DOCNO = " + docNo + @" ORDER BY x.DOCNO";
               cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("GRPODATA");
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

        public DataTable GetManualGRPODATAByDocNo(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT *
                                 FROM VW_WBAGRPODATAMAN x WHERE DOCNO = " + docNo + @" 
                                  AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("GRPODATA");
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
        public DataTable GetGRPOMasterDataByDocNum(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBAGRPOMDATA x WHERE DOCNO = " + docNo + " ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("GRPODATA");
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
        public DataTable GetGoodsReturnMasterDataByDocNum(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBAGOODSRETURNMDATA x WHERE DOCNO = " + docNo + " ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("GOODSRETURNMDATA");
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
        public DataTable GetGRPOData(string status,string search, string searchBy)
        {
            try
            {
                string filter = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                if (status == "All")
                    filter = "1 = 1 AND ";
                else if (status == "Posted")
                    filter = "SAPNO <> 0 AND STATUS <> 'Canceled' AND ";
                else if (status == "Unposted")
                    filter = "SAPNO = 0 AND STATUS <> 'Canceled' AND ";
                else if (status == "Canceled")
                    filter = "STATUS = 'Canceled' AND ";
                string query = @"SELECT * FROM VW_WBAGRPODATA x WHERE "+ filter +" UPPER(" + searchBy+ ") LIKE UPPER('%" + search + "%') ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("GRPODATA");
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

        public DataTable GetGRPOData(string status, string search, string searchBy,string stroperator, DateTime DateFrom, DateTime DateTo)
        {
            try
            {
                string filter = "";                
                if (status == "All")
                    filter = "1 = 1 AND ";
                else if (status == "Posted")
                    filter = "SAPNO <> 0 AND STATUS <> 'Canceled' AND ";
                else if (status == "Unposted")
                    filter = "SAPNO = 0 AND STATUS <> 'Canceled' AND ";
                else if (status == "Canceled")
                    filter = "STATUS = 'Canceled' AND ";
                else if (status == "FirstWeight")
                    filter = "TAREWEIGHT = 0 AND ";
                if (stroperator == "EqualTo")
                    search = " = UPPER('" + search + "')";
                else if (stroperator == "StartsWith")
                    search = " LIKE UPPER('" + search + "%')";
                else if (stroperator == "EndsWith")
                    search = " LIKE UPPER('%" + search + "')";
                else
                    search = " LIKE UPPER('%" + search + "%')";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBAGRPODATA x WHERE " + filter + " UPPER(" + searchBy + ") " + search + @"
                                 AND DOCDATE >= '" + DateFrom.ToString("yyyyMMdd") + "' AND DOCDATE <= '" + DateTo.ToString("yyyyMMdd") + @"'  
                                 ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("GRPODATA");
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

        public DataTable GetGRPOData_MultiplePOs(string status, string search, string searchBy, string stroperator, DateTime DateFrom, DateTime DateTo)
        {
            try
            {
                string filter = "";
                if (status == "All")
                    filter = "1 = 1 AND ";
                else if (status == "Posted")
                    filter = "SAPNO <> 0 AND STATUS <> 'Canceled' AND ";
                else if (status == "Unposted")
                    filter = "SAPNO = 0 AND STATUS <> 'Canceled' AND ";
                else if (status == "Canceled")
                    filter = "STATUS = 'Canceled' AND ";
                else if (status == "FirstWeight")
                    filter = "TAREWEIGHT = 0 AND ";
                if (stroperator == "EqualTo")
                    search = " = UPPER('" + search + "')";
                else if (stroperator == "StartsWith")
                    search = " LIKE UPPER('" + search + "%')";
                else if (stroperator == "EndsWith")
                    search = " LIKE UPPER('%" + search + "')";
                else
                    search = " LIKE UPPER('%" + search + "%')";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBAGRPOMDATA x WHERE " + filter + " UPPER(" + searchBy + ") " + search + @"
                                 AND DOCDATE >= '" + DateFrom.ToString("yyyyMMdd") + "' AND DOCDATE <= '" + DateTo.ToString("yyyyMMdd") + @"'  
                                 ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("GRPODATA");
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

        public DataTable GetManualGRPOData(string status, string search, string searchBy, string stroperator, DateTime DateFrom, DateTime DateTo)
        {
            try
            {
                string filter = "";
                if (status == "All")
                    filter = "1 = 1 AND ";
                else if (status == "Posted")
                    filter = "SAPNO <> 0 AND STATUS <> 'Canceled' AND ";
                else if (status == "Unposted")
                    filter = "SAPNO = 0 AND STATUS <> 'Canceled' AND ";
                else if (status == "Canceled")
                    filter = "STATUS = 'Canceled' AND ";
                if (stroperator == "EqualTo")
                    search = " = UPPER('" + search + "')";
                else if (stroperator == "StartsWith")
                    search = " LIKE UPPER('" + search + "%')";
                else if (stroperator == "EndsWith")
                    search = " LIKE UPPER('%" + search + "')";
                else
                    search = " LIKE UPPER('%" + search + "%')";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBAGRPODATAMAN x WHERE " + filter + " UPPER(" + searchBy + ") " + search + @"
                                 AND DOCDATE >= '" + DateFrom.ToString("yyyyMMdd") + "' AND DOCDATE <= '" + DateTo.ToString("yyyyMMdd") + @"' 
                                 AND BPLID IN ("+UserAuthorization.UserBranches+@") ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("GRPODATA");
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
        public DataTable GetGRPOMasterData(string form,string status, string search, string searchBy)
        {
            try
            {
                string filter = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                if (status == "All")
                    filter = "1 = 1 AND ";
                else if (status == "Posted")
                    filter = "SAPNO <> 0 AND STATUS <> 'Canceled' AND ";
                else if (status == "Unposted")
                    filter = "SAPNO = 0 AND STATUS <> 'Canceled' AND ";
                else if (status == "Canceled")
                    filter = "STATUS = 'Canceled' AND ";
                string query = "";
                if (form == "GRPO")
                    query = @"SELECT * FROM VW_WBAGRPOMDATA x WHERE " + filter + " UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%')  
                              AND BPLID IN(" + UserAuthorization.UserBranches + @") ORDER BY x.DOCNO";
                else
                    query = @"SELECT * FROM VW_WBAGOODSRETURNMDATA x WHERE " + filter + " UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%') 
                             AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("GRPODATA");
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
        public DataTable GetGoodsReturnMasterData(string status, string search, string searchBy)
        {
            try
            {
                string filter = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                if (status == "All")
                    filter = "1 = 1 AND ";
                else if (status == "Posted")
                    filter = "SAPNO <> 0 AND STATUS <> 'Canceled' AND ";
                else if (status == "Unposted")
                    filter = "SAPNO = 0 AND STATUS <> 'Canceled' AND ";
                else if (status == "Canceled")
                    filter = "STATUS = 'Canceled' AND ";
                string query = @"SELECT * FROM VW_WBAGOODSRETURNMDATA x WHERE " + filter + " UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%') 
                                AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("GOODSRETURNMDATA");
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
        public DataTable GetGRPODetailtData(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();                
                string query = @"SELECT * FROM VW_WBAGRPODDATA x WHERE DOCNO =  " + docNo +" ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("GRPODDATA");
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

        public DataTable GetGoodsReturnDetailtData(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBAGOODSRETURNDDATA x WHERE DOCNO =  " + docNo + " ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("GOODSRETURNMDATA");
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
        public DataTable GetOpenPOS(string cardcode,string search,string searchBy,string stroperator)
        {
            try
            {
                if (stroperator == "EqualTo")
                    search = " = UPPER('" + search + "')";
                else if (stroperator == "StartsWith")
                    search = " LIKE UPPER('" + search + "%')";
                else if (stroperator == "EndsWith")
                    search = " LIKE UPPER('%" + search + "')";
                else
                    search = " LIKE UPPER('%" + search + "%')";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();                
                string query = @"SELECT TOP 1000 * FROM VW_OPENPOS WHERE UPPER(" + searchBy + ") " + search + " AND CARDCODE LIKE '%"+cardcode+ @"%'  
                                 ORDER BY DOCDATE DESC,DOCNUM";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("PODATA");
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

        public DataTable GetVendorItemList(string DocNo, string search, string searchBy, string stroperator)
        {
            try
            {
                if (stroperator == "EqualTo")
                    search = " = UPPER('" + search + "')";
                else if (stroperator == "StartsWith")
                    search = " LIKE UPPER('" + search + "%')";
                else if (stroperator == "EndsWith")
                    search = " LIKE UPPER('%" + search + "')";
                else
                    search = " LIKE UPPER('%" + search + "%')";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                //string query = @"SELECT TOP 1000 * FROM VW_VENDORITEMLIST WHERE UPPER(" + searchBy + ") " + search + " AND CARDCODE LIKE '%" + cardcode + @"%'  
                //                 ORDER BY CARDNAME,Dscription";
                string query = @"SELECT m.""CardCode"" AS CARdCODE,m.""CardName"" AS CARDNAME,d.""ItemCode"" AS ITEMCODE,d.""Dscription"" AS Dscription,	
                               SUM(d.""OpenQty"") - ISNULL((SELECT ROUND(SUM(ISNULL(v.RECEIVEDQTY, 0)), 2) FROM VW_WBAGRPODDATA v
                               WHERE v.CARDCODE = m.cardcode AND v.ITEMCODE = d.""ItemCode"" AND v.SAPNO = 0 AND CAST(v.DOCNO AS VARCHAR) <> '"+DocNo+ @"'),0) AS ""OpenQty"",	
                               b.""ItmsGrpNam"" AS ""ItemGroup""
                               FROM OPOR m INNER JOIN POR1 d ON m.""DocEntry"" = d.""DocEntry"" INNER JOIN OITM i ON d.""ItemCode"" = i.""ItemCode""
                               INNER JOIN OITB b ON i.""ItmsGrpCod"" = b.""ItmsGrpCod"" INNER JOIN OCRD c ON m.""CardCode"" = c.""CardCode""
                               WHERE d.""LineStatus"" = 'O' AND m.""CANCELED"" = 'N' AND i.""QryGroup1"" = 'Y' AND ISNULL(m.""U_ReadyFWBA"", 'No') = 'Yes' AND UPPER(" + searchBy + ") " + search + @"
                               GROUP BY  m.""CardCode"",m.""CardName"",d.""ItemCode"",d.""Dscription"",b.""ItmsGrpNam""
                               ORDER BY m.""CardName"",d.""Dscription""";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("PODATA");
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

        public DataTable GetGRPOData(string status)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT TOP 1000 * FROM VW_WBAGRPODATA m ORDER BY m.DOCNO DESC";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("GRPODATA");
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
