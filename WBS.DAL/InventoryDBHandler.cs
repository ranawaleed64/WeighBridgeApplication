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
    public class InventoryDBHandler
    {
        private SqlConnection conn;
        public InventoryDBHandler()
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
        public DataTable GetWarehousesData(string search,string searchby,string BPLId)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query;
                if (!string.IsNullOrEmpty(BPLId))
                    query = @"SELECT  WHSCODE,WHSNAME FROM VW_WAREHOUSES WHERE UPPER(" + searchby + ") LIKE UPPER('%" + search + "%') AND BPLID = '" + BPLId + "'ORDER BY WHSNAME";
                else
                    query = @"SELECT  WHSCODE,WHSNAME FROM VW_WAREHOUSES WHERE UPPER(" + searchby + ") LIKE UPPER('%" + search + "%') ORDER BY WHSNAME";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("WHSDATA");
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

        public DataTable GetItemsData(string search, string searchBy,string FormName)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = "";
                if (!string.IsNullOrWhiteSpace(FormName))
                {


                    query = @" SELECT *
FROM VW_ITEMS
WHERE ItemCode LIKE 'FIN-20-%'
  --AND (
  --      (ItemName LIKE 'SRC %' OR ItemName LIKE 'OPC %' OR ItemName LIKE 'PLC %')
    --  )";

                }
                else
                {

                    query = @"SELECT ITEMCODE,ITEMNAME,MANBATCH,UOM FROM VW_ITEMS WHERE UPPER(" + searchBy + ") LIKE UPPER('%" + search + "%') ORDER BY ITEMNAME";

                }
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("ITEMDATA");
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

        public DataTable GetGoodsReceipDetailtData(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();                
                string query = @"SELECT * FROM VW_GOODSRECIEPTDDATA x WHERE DOCNO = "+docNo+" ORDER BY x.LINENUM";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("RECEIPTDDATE");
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
        public DataTable GetGoodsIssueDetailtData(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_GOODSISSUEDDATA x WHERE DOCNO = " + docNo + " ORDER BY x.LINENUM";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("ISSUEDDATE");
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

        public DataTable GetGoodsTransferDetailtData(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_GOODSTRANSFERDDATA x WHERE DOCNO = " + docNo + " ORDER BY x.LINENUM";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("TRANSFERDDATE");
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
        public DataTable GetGoodsReceiptDATAByDocNo(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_GOODSRECIEPTMDATA x WHERE DOCNO = " + docNo;
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("RECEIPTDDATE");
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

        public DataTable GetGoodsIssueDATAByDocNo(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_GOODSISSUEMDATA x WHERE DOCNO = " + docNo;
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("ISSUEDDATE");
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

        public DataTable GetUnpostedDetailData(string strForm, string docno)
        {
            try
            {
                string query = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                if (strForm == "GoodsReceipt")
                {
                    query = @"SELECT * FROM VW_GOODSRECIEPTDDATA x WHERE DOCNO IN ("+docno+") ORDER BY x.DOCNO,LINENUM";
                }
                else if (strForm == "GoodsIssue")
                {
                    query = @"SELECT * FROM VW_GOODSISSUEDDATA x WHERE DOCNO IN (" + docno + ") ORDER BY x.DOCNO,LINENUM";
                }
                else
                {
                    query = @"SELECT * FROM VW_GOODSTRANSFERDDATA x WHERE DOCNO IN (" + docno + ") ORDER BY x.DOCNO,LINENUM";
                }
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("INVENTORYDDATE");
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

        public decimal GetItemPrice(string itemCode, string whsCode)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = "";
                query = @"SELECT ""AvgPrice"" FROM OITW WHERE ""ItemCode"" = ? AND ""WhsCode"" = ?";
                cmd.CommandText = query;
                cmd.Parameters.Add(new SqlParameter("@ITEMCODE", SqlDbType.VarChar, 50)).Value = itemCode;
                cmd.Parameters.Add(new SqlParameter("@WHSCODE", SqlDbType.VarChar, 50)).Value = whsCode;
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

        public int IsRecordAlreadyExists(DateTime tDate, string vehicleNo, string driverName,string form)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = "";
                if (form == "GoodsReceipt")
                    query = @"SELECT COUNT(*) FROM WBAOIGN WHERE DOCDATE = ? AND UPPER(VEHICLENO) = ? AND STATUS <> 'Canceled' AND TO_VARCHAR(DOCNO) NOT IN (SELECT IFNULL(m.""U_AppDoc"",'') FROM OIGN m)";
                else if (form == "GoodsIssue")
                    query = @"SELECT COUNT(*) FROM WBAOIGE WHERE DOCDATE = ? AND UPPER(VEHICLENO) = ? AND STATUS <> 'Canceled' AND TO_VARCHAR(DOCNO) NOT IN (SELECT IFNULL(m.""U_AppDoc"",'') FROM OIGE m)";
                else if (form == "GoodsTransfer")
                    query = @"SELECT COUNT(*) FROM WBAOWTR WHERE DOCDATE = ? AND UPPER(VEHICLENO) = ? AND STATUS <> 'Canceled' AND TO_VARCHAR(DOCNO) NOT IN (SELECT IFNULL(m.""U_AppDoc"",'') FROM OWTR m)";
                cmd.CommandText = query;
                cmd.Parameters.Add(new SqlParameter("@TDATE", SqlDbType.Date, 8)).Value = tDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLENO", SqlDbType.VarChar, 50)).Value = vehicleNo;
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

        public DataTable GetUnpostedData(string strForm, string search, string searchBy)
        {
            try
            {
                string query  = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                if (strForm == "GoodsReceipt")
                {
                    query = @"SELECT * FROM VW_GOODSRECIEPTMDATA x WHERE SAPNO = 0 AND UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%') 
                              AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY x.DOCNO";
                }
                else if (strForm == "GoodsIssue")
                {
                    query = @"SELECT * FROM VW_GOODSISSUEMDATA x WHERE SAPNO = 0 AND UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%') 
                              AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY x.DOCNO";
                }
                else
                {
                    query = @"SELECT * FROM VW_GOODSTRANSFERMDATA x WHERE SAPNO = 0 AND UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%') 
                              AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY x.DOCNO";
                }
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("INVENTORYMDATE");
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

        public DataTable GetGoodsTransferDATAByDocNo(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_GOODSTRANSFERMDATA x WHERE DOCNO = " + docNo;
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("TRANSFERDDATE");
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

        public void UpdateGoodsReceiptPostStatus(string docNo, string message)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"CALL USP_UPDATEGOODSRECEIPTPOSTSTATUS(?,?)";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = docNo;
                cmd.Parameters.Add(new SqlParameter("@POSTSTATUS", SqlDbType.VarChar, 500)).Value = message;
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

        public void UpdateGoodsIssuePostStatus(string docNo, string message)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"CALL USP_UPDATEGOODSISSUEPOSTSTATUS(?,?)";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = docNo;
                cmd.Parameters.Add(new SqlParameter("@POSTSTATUS", SqlDbType.VarChar, 500)).Value = message;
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

        public void UpdateGoodsTransferPostStatus(string docNo, string message)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"CALL USP_UPDATEGOODSTRANSFERPOSTSTATUS(?,?)";
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = docNo;
                cmd.Parameters.Add(new SqlParameter("@POSTSTATUS", SqlDbType.VarChar, 500)).Value = message;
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

        public string InsertGoodsReceiptData(clsHeaderInfo objHeaderInfo)
        {
            SqlTransaction tr = null;
            try
            {
                string deleteditems = "";
                conn.Open();
                tr = conn.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.Transaction = tr;                                
                cmd.CommandText = @"CALL USP_INSERTINVGOODSRECEIPTM(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
                cmd.CommandType = System.Data.CommandType.Text;
                SqlParameter pDocNo = new SqlParameter("@DOCNO", SqlDbType.Int, 11);
                pDocNo.Direction = System.Data.ParameterDirection.InputOutput;
                pDocNo.Value = objHeaderInfo.DocNo;
                cmd.Parameters.Add(pDocNo);
                cmd.Parameters.Add(new SqlParameter("@DOCDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.DocDate;
                cmd.Parameters.Add(new SqlParameter("@SCALE", SqlDbType.VarChar, 10)).Value = objHeaderInfo.Scale;
                cmd.Parameters.Add(new SqlParameter("@STATUS", SqlDbType.VarChar, 20)).Value = objHeaderInfo.Status;
                cmd.Parameters.Add(new SqlParameter("@VEHICLENO", SqlDbType.VarChar, 50)).Value = objHeaderInfo.VehcileNo;
                cmd.Parameters.Add(new SqlParameter("@DRIVERNAME", SqlDbType.VarChar, 50)).Value = objHeaderInfo.DriverName;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEARRDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.VehicleArrDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEARRTIME", SqlDbType.Time, 11)).Value = objHeaderInfo.VehicleArrTime;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEDISCHDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.VehicleDisDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEDISCHTIME", SqlDbType.Time, 11)).Value = objHeaderInfo.VehicleDisTime;
                cmd.Parameters.Add(new SqlParameter("@REMARKS1", SqlDbType.VarChar, 500)).Value = objHeaderInfo.Remarks1;
                cmd.Parameters.Add(new SqlParameter("@REMARKS2", SqlDbType.VarChar, 500)).Value = objHeaderInfo.Remarks2;
                cmd.Parameters.Add(new SqlParameter("@STATUSREMARKS", SqlDbType.VarChar, 500)).Value = objHeaderInfo.StatusRemarks;
                cmd.Parameters.Add(new SqlParameter("@USERCODE", SqlDbType.Int, 11)).Value = objHeaderInfo.UserCode;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.VarChar, 50)).Value = objHeaderInfo.AddUser;
                cmd.Parameters.Add(new SqlParameter("@BPLID", SqlDbType.VarChar, 10)).Value = objHeaderInfo.BPLId;
                cmd.ExecuteNonQuery();
                objHeaderInfo.DocNo = Convert.ToInt32(cmd.Parameters["@DOCNO"].Value);
                if (objHeaderInfo.LstDetailInfo != null && objHeaderInfo.LstDetailInfo.Count > 0)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"CALL USP_INSERTINVGOODSRECEIPTD(?,?,?,?,?,?,?,?,?,?,?,?)";
                    cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = objHeaderInfo.DocNo;

                    SqlParameter pLineNum = new SqlParameter("@LINENUM", SqlDbType.Int, 8);
                    cmd.Parameters.Add(pLineNum);
                    SqlParameter pItemCode = new SqlParameter("@ITEMCODE", SqlDbType.VarChar, 50);
                    cmd.Parameters.Add(pItemCode);
                    SqlParameter pWhsCode = new SqlParameter("@WHSCODE", SqlDbType.VarChar, 50);
                    cmd.Parameters.Add(pWhsCode);
                    SqlParameter pBatchNo = new SqlParameter("@BATCHNO", SqlDbType.VarChar, 50);
                    cmd.Parameters.Add(pBatchNo);                   
                    SqlParameter pGrossWeight = new SqlParameter("@GROSSWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pGrossWeight);
                    SqlParameter pTareWeight = new SqlParameter("@TAREWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pTareWeight);
                    SqlParameter pNetWeight = new SqlParameter("@NETWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pNetWeight);
                    SqlParameter pPrice = new SqlParameter("@PRICE", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pPrice);
                    SqlParameter pQuantity = new SqlParameter("@QTY", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pQuantity);
                    SqlParameter pUomCode = new SqlParameter("@UOM", SqlDbType.VarChar, 50);
                    cmd.Parameters.Add(pUomCode);
                    SqlParameter pId_Col = new SqlParameter("@IId_Col", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pId_Col);
                    pId_Col.Direction = ParameterDirection.InputOutput;
                    foreach (clsDetailInfo objDetail in objHeaderInfo.LstDetailInfo)
                    {
                        pLineNum.Value = objDetail.LineNum;
                        pItemCode.Value = objDetail.ItemCode;
                        pWhsCode.Value = objDetail.WhsCode;
                        pBatchNo.Value = objDetail.BatchNo;
                        pGrossWeight.Value = objDetail.GrossWeightKgs;
                        pTareWeight.Value = objDetail.TareWeightKgs;
                        pNetWeight.Value = objDetail.NetWeightKgs;
                        pPrice.Value = objDetail.Price;
                        pQuantity.Value = objDetail.Quantity;
                        pUomCode.Value = objDetail.UOM;
                        pId_Col.Value = objDetail.Id_Col;
                        cmd.ExecuteNonQuery();
                        deleteditems = deleteditems + Convert.ToString(cmd.Parameters["@IId_Col"].Value) + ",";
                    }
                    deleteditems = deleteditems + "0";
                    cmd.Parameters.Clear();
                    cmd.CommandText = "DELETE FROM WBAIGN1 WHERE DOCNO = "+ objHeaderInfo.DocNo + " AND IID_COL NOT IN (" + deleteditems + ")";
                    cmd.ExecuteNonQuery();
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

        public string InsertGoodsIssueData(clsHeaderInfo objHeaderInfo)
        {
            SqlTransaction tr = null;
            try
            {
                string deleteditems = "";
                conn.Open();
                tr = conn.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.Transaction = tr;
                cmd.CommandText = @"CALL USP_INSERTINVGOODSISSUEM(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
                cmd.CommandType = System.Data.CommandType.Text;
                SqlParameter pDocNo = new SqlParameter("@DOCNO", SqlDbType.Int, 11);
                pDocNo.Direction = System.Data.ParameterDirection.InputOutput;
                pDocNo.Value = objHeaderInfo.DocNo;
                cmd.Parameters.Add(pDocNo);
                cmd.Parameters.Add(new SqlParameter("@DOCDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.DocDate;
                cmd.Parameters.Add(new SqlParameter("@SCALE", SqlDbType.VarChar, 10)).Value = objHeaderInfo.Scale;
                cmd.Parameters.Add(new SqlParameter("@STATUS", SqlDbType.VarChar, 20)).Value = objHeaderInfo.Status;
                cmd.Parameters.Add(new SqlParameter("@VEHICLENO", SqlDbType.VarChar, 50)).Value = objHeaderInfo.VehcileNo;
                cmd.Parameters.Add(new SqlParameter("@DRIVERNAME", SqlDbType.VarChar, 50)).Value = objHeaderInfo.DriverName;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEARRDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.VehicleArrDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEARRTIME", SqlDbType.Time, 11)).Value = objHeaderInfo.VehicleArrTime;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEDISCHDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.VehicleDisDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEDISCHTIME", SqlDbType.Time, 11)).Value = objHeaderInfo.VehicleDisTime;
                cmd.Parameters.Add(new SqlParameter("@REMARKS1", SqlDbType.VarChar, 500)).Value = objHeaderInfo.Remarks1;
                cmd.Parameters.Add(new SqlParameter("@REMARKS2", SqlDbType.VarChar, 500)).Value = objHeaderInfo.Remarks2;
                cmd.Parameters.Add(new SqlParameter("@STATUSREMARKS", SqlDbType.VarChar, 500)).Value = objHeaderInfo.StatusRemarks;
                cmd.Parameters.Add(new SqlParameter("@USERCODE", SqlDbType.Int, 11)).Value = objHeaderInfo.UserCode;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.VarChar, 50)).Value = objHeaderInfo.AddUser;
                cmd.Parameters.Add(new SqlParameter("@BPLID", SqlDbType.VarChar, 10)).Value = objHeaderInfo.BPLId;
                cmd.Parameters.Add(new SqlParameter("@ISTRFREQUIRED", SqlDbType.VarChar, 10)).Value = objHeaderInfo.IsTrfRequired;
                cmd.Parameters.Add(new SqlParameter("@TRFBPLID", SqlDbType.VarChar, 10)).Value = objHeaderInfo.TrfBPLId;
                cmd.ExecuteNonQuery();
                objHeaderInfo.DocNo = Convert.ToInt32(cmd.Parameters["@DOCNO"].Value);
                if (objHeaderInfo.LstDetailInfo != null && objHeaderInfo.LstDetailInfo.Count > 0)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"CALL USP_INSERTINVGOODSISSUED(?,?,?,?,?,?,?,?,?,?,?,?)";
                    cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = objHeaderInfo.DocNo;

                    SqlParameter pLineNum = new SqlParameter("@LINENUM", SqlDbType.Int, 8);
                    cmd.Parameters.Add(pLineNum);
                    SqlParameter pItemCode = new SqlParameter("@ITEMCODE", SqlDbType.VarChar, 50);
                    cmd.Parameters.Add(pItemCode);
                    SqlParameter pWhsCode = new SqlParameter("@WHSCODE", SqlDbType.VarChar, 50);
                    cmd.Parameters.Add(pWhsCode);
                    SqlParameter pBatchNo = new SqlParameter("@BATCHNO", SqlDbType.VarChar, 50);
                    cmd.Parameters.Add(pBatchNo);
                    SqlParameter pGrossWeight = new SqlParameter("@GROSSWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pGrossWeight);
                    SqlParameter pTareWeight = new SqlParameter("@TAREWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pTareWeight);
                    SqlParameter pNetWeight = new SqlParameter("@NETWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pNetWeight);
                    SqlParameter pTrfWhsCode = new SqlParameter("@TRFWHSCODE", SqlDbType.VarChar, 50);
                    cmd.Parameters.Add(pTrfWhsCode);
                    SqlParameter pQuantity = new SqlParameter("@QTY", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pQuantity);
                    SqlParameter pUomCode = new SqlParameter("@UOM", SqlDbType.VarChar, 50);
                    cmd.Parameters.Add(pUomCode);
                    SqlParameter pId_Col = new SqlParameter("@IId_Col", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pId_Col);
                    pId_Col.Direction = ParameterDirection.InputOutput;
                    foreach (clsDetailInfo objDetail in objHeaderInfo.LstDetailInfo)
                    {
                        pLineNum.Value = objDetail.LineNum;
                        pItemCode.Value = objDetail.ItemCode;
                        pWhsCode.Value = objDetail.WhsCode;
                        pBatchNo.Value = objDetail.BatchNo;
                        pGrossWeight.Value = objDetail.GrossWeightKgs;
                        pTareWeight.Value = objDetail.TareWeightKgs;
                        pNetWeight.Value = objDetail.NetWeightKgs;
                        pTrfWhsCode.Value = objDetail.ToWhsCode;
                        pQuantity.Value = objDetail.Quantity;
                        pUomCode.Value = objDetail.UOM;
                        pId_Col.Value = objDetail.Id_Col;
                        cmd.ExecuteNonQuery();
                        deleteditems = deleteditems + Convert.ToString(cmd.Parameters["@IId_Col"].Value) + ",";
                    }
                    deleteditems = deleteditems + "0";
                    cmd.Parameters.Clear();
                    cmd.CommandText = "DELETE FROM WBAIGE1 WHERE DOCNO = " + objHeaderInfo.DocNo + " AND IID_COL NOT IN (" + deleteditems + ")";
                    cmd.ExecuteNonQuery();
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

        public string InsertGoodsTransferData(clsHeaderInfo objHeaderInfo)
        {
            SqlTransaction tr = null;
            try
            {
                string deleteditems = "";
                conn.Open();
                tr = conn.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.Transaction = tr;
                cmd.CommandText = @"CALL USP_INSERTINVGOODSTRANSFERM(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
                cmd.CommandType = System.Data.CommandType.Text;
                SqlParameter pDocNo = new SqlParameter("@DOCNO", SqlDbType.Int, 11);
                pDocNo.Direction = System.Data.ParameterDirection.InputOutput;
                pDocNo.Value = objHeaderInfo.DocNo;
                cmd.Parameters.Add(pDocNo);
                cmd.Parameters.Add(new SqlParameter("@DOCDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.DocDate;
                cmd.Parameters.Add(new SqlParameter("@SCALE", SqlDbType.VarChar, 10)).Value = objHeaderInfo.Scale;
                cmd.Parameters.Add(new SqlParameter("@STATUS", SqlDbType.VarChar, 20)).Value = objHeaderInfo.Status;
                cmd.Parameters.Add(new SqlParameter("@VEHICLENO", SqlDbType.VarChar, 50)).Value = objHeaderInfo.VehcileNo;
                cmd.Parameters.Add(new SqlParameter("@DRIVERNAME", SqlDbType.VarChar, 50)).Value = objHeaderInfo.DriverName;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEARRDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.VehicleArrDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEARRTIME", SqlDbType.Time, 11)).Value = objHeaderInfo.VehicleArrTime;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEDISCHDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.VehicleDisDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEDISCHTIME", SqlDbType.Time, 11)).Value = objHeaderInfo.VehicleDisTime;
                cmd.Parameters.Add(new SqlParameter("@REMARKS1", SqlDbType.VarChar, 500)).Value = objHeaderInfo.Remarks1;
                cmd.Parameters.Add(new SqlParameter("@REMARKS2", SqlDbType.VarChar, 500)).Value = objHeaderInfo.Remarks2;
                cmd.Parameters.Add(new SqlParameter("@STATUSREMARKS", SqlDbType.VarChar, 500)).Value = objHeaderInfo.StatusRemarks;
                cmd.Parameters.Add(new SqlParameter("@USERCODE", SqlDbType.Int, 11)).Value = objHeaderInfo.UserCode;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.VarChar, 50)).Value = objHeaderInfo.AddUser;
                cmd.Parameters.Add(new SqlParameter("@BPLID", SqlDbType.VarChar, 10)).Value = objHeaderInfo.BPLId;
                cmd.ExecuteNonQuery();
                objHeaderInfo.DocNo = Convert.ToInt32(cmd.Parameters["@DOCNO"].Value);
                if (objHeaderInfo.LstDetailInfo != null && objHeaderInfo.LstDetailInfo.Count > 0)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"CALL USP_INSERTINVGOODSTRANSFERD(?,?,?,?,?,?,?,?,?,?,?,?)";
                    cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = objHeaderInfo.DocNo;

                    SqlParameter pLineNum = new SqlParameter("@LINENUM", SqlDbType.Int, 8);
                    cmd.Parameters.Add(pLineNum);
                    SqlParameter pItemCode = new SqlParameter("@ITEMCODE", SqlDbType.VarChar, 50);
                    cmd.Parameters.Add(pItemCode);
                    SqlParameter pWhsCode = new SqlParameter("@WHSCODE", SqlDbType.VarChar, 50);
                    cmd.Parameters.Add(pWhsCode);
                    SqlParameter pToWhsCode = new SqlParameter("@TOWHSCODE", SqlDbType.VarChar, 50);
                    cmd.Parameters.Add(pToWhsCode);
                    SqlParameter pBatchNo = new SqlParameter("@BATCHNO", SqlDbType.VarChar, 50);
                    cmd.Parameters.Add(pBatchNo);
                    SqlParameter pGrossWeight = new SqlParameter("@GROSSWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pGrossWeight);
                    SqlParameter pTareWeight = new SqlParameter("@TAREWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pTareWeight);
                    SqlParameter pNetWeight = new SqlParameter("@NETWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pNetWeight);
                    SqlParameter pQuantity = new SqlParameter("@QTY", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pQuantity);
                    SqlParameter pUomCode = new SqlParameter("@UOM", SqlDbType.VarChar, 50);
                    cmd.Parameters.Add(pUomCode);
                    SqlParameter pId_Col = new SqlParameter("@IId_Col", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pId_Col);
                    pId_Col.Direction = ParameterDirection.InputOutput;
                    foreach (clsDetailInfo objDetail in objHeaderInfo.LstDetailInfo)
                    {
                        pLineNum.Value = objDetail.LineNum;
                        pItemCode.Value = objDetail.ItemCode;
                        pWhsCode.Value = objDetail.WhsCode;
                        pToWhsCode.Value = objDetail.ToWhsCode;
                        pBatchNo.Value = objDetail.BatchNo;
                        pGrossWeight.Value = objDetail.GrossWeightKgs;
                        pTareWeight.Value = objDetail.TareWeightKgs;
                        pNetWeight.Value = objDetail.NetWeightKgs;
                        pQuantity.Value = objDetail.Quantity;
                        pUomCode.Value = objDetail.UOM;
                        pId_Col.Value = objDetail.Id_Col;
                        cmd.ExecuteNonQuery();
                        deleteditems = deleteditems + Convert.ToString(cmd.Parameters["@IId_Col"].Value) + ",";
                    }
                    deleteditems = deleteditems + "0";
                    cmd.Parameters.Clear();
                    cmd.CommandText = "DELETE FROM WBAWTR1 WHERE DOCNO = " + objHeaderInfo.DocNo + " AND IID_COL NOT IN (" + deleteditems + ")";
                    cmd.ExecuteNonQuery();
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
        public DataTable GetGoodsReceiptData(string status, string search, string searchBy)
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
                string query = @"SELECT * FROM VW_GOODSRECIEPTMDATA x WHERE " + filter + " UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%') 
                                 AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("RECEIPTDATE");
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

        public DataTable GetGoodsIssueData(string status, string search, string searchBy)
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
                string query = @"SELECT * FROM VW_GOODSISSUEMDATA x WHERE " + filter + " UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%') 
                                 AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("ISSUEDATE");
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

        public DataTable GetGoodsTransferData(string status, string search, string searchBy)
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
                string query = @"SELECT * FROM VW_GOODSTRANSFERMDATA x WHERE " + filter + " UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%') 
                                 AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("TRANSFERDATE");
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
