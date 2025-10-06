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
    public class DeliveryDBHandler
    {
        private SqlConnection conn;
        public DeliveryDBHandler()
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
        public string InsertDeliveryData(clsHeaderInfo objHeaderInfo)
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
                cmd.CommandText = @"USP_INSERTDELIVERYM";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                SqlParameter pDocNo = new SqlParameter("@DOCNO", SqlDbType.Int, 11);
                pDocNo.Direction = System.Data.ParameterDirection.InputOutput;
                pDocNo.Value = objHeaderInfo.DocNo;
                cmd.Parameters.Add(pDocNo);
                cmd.Parameters.Add(new SqlParameter("@DOCDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.DocDate;
                cmd.Parameters.Add(new SqlParameter("@SCALE", SqlDbType.NVarChar, 10)).Value = objHeaderInfo.Scale;
                cmd.Parameters.Add(new SqlParameter("@STATUS", SqlDbType.NVarChar, 20)).Value = objHeaderInfo.Status;
                cmd.Parameters.Add(new SqlParameter("@CARDCODE", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.CardCode;
                cmd.Parameters.Add(new SqlParameter("@SOITEMCODE", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.SOItemCode;
                cmd.Parameters.Add(new SqlParameter("@VEHICLENO", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.VehcileNo;
                cmd.Parameters.Add(new SqlParameter("@DRIVERNAME", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.DriverName;
                cmd.Parameters.Add(new SqlParameter("@DRIVERCNIC", SqlDbType.NVarChar, 20)).Value = objHeaderInfo.DriverCNIC;
                cmd.Parameters.Add(new SqlParameter("@DRIVERDOC", SqlDbType.NVarChar, 4000)).Value = objHeaderInfo.DriverDoc;
                cmd.Parameters.Add(new SqlParameter("@TAREWEIGHT", SqlDbType.Decimal, 9)).Value = objHeaderInfo.TareWeight;
                cmd.Parameters.Add(new SqlParameter("@GROSSWEIGHT", SqlDbType.Decimal, 9)).Value = objHeaderInfo.GrossWeight;
                cmd.Parameters.Add(new SqlParameter("@NETWEIGHT", SqlDbType.Decimal, 9)).Value = objHeaderInfo.NetWeight;
                cmd.Parameters.Add(new SqlParameter("@LOADQTY", SqlDbType.Decimal, 9)).Value = objHeaderInfo.LoadQty;
                cmd.Parameters.Add(new SqlParameter("@TOTALDISQTY", SqlDbType.Decimal, 9)).Value = objHeaderInfo.TotalDispatchQty;
                cmd.Parameters.Add(new SqlParameter("@BALANCEQTY", SqlDbType.Decimal, 9)).Value = objHeaderInfo.BalanceQty;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEARRDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.VehicleArrDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEARRTIME", SqlDbType.Time, 11)).Value = objHeaderInfo.VehicleArrTime;
                cmd.Parameters.Add(new SqlParameter("@VEHICLELOADDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.VehicleDisDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLELOADTIME", SqlDbType.Time, 11)).Value = objHeaderInfo.VehicleDisTime;
                cmd.Parameters.Add(new SqlParameter("@REMARKS1", SqlDbType.NVarChar, 500)).Value = objHeaderInfo.Remarks1;
                cmd.Parameters.Add(new SqlParameter("@REMARKS2", SqlDbType.NVarChar, 500)).Value = objHeaderInfo.Remarks2;
                cmd.Parameters.Add(new SqlParameter("@STATUSREMARKS", SqlDbType.NVarChar, 500)).Value = objHeaderInfo.StatusRemarks;
                cmd.Parameters.Add(new SqlParameter("@USERCODE", SqlDbType.Int, 11)).Value = objHeaderInfo.UserCode;
                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.AddUser;
                cmd.Parameters.Add(new SqlParameter("@STATION", SqlDbType.NVarChar, 20)).Value = objHeaderInfo.Station;
                cmd.Parameters.Add(new SqlParameter("@PACKERID", SqlDbType.Int, 11)).Value = objHeaderInfo.PackerId;
                cmd.Parameters.Add(new SqlParameter("@BARGEID", SqlDbType.Int, 11)).Value = objHeaderInfo.BargeId;
                cmd.Parameters.Add(new SqlParameter("@TRANSCODE", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.TransCode;
                cmd.Parameters.Add(new SqlParameter("@FSHIFT", SqlDbType.Int, 11)).Value = objHeaderInfo.FShift;
                cmd.Parameters.Add(new SqlParameter("@SSHIFT", SqlDbType.Int, 11)).Value = objHeaderInfo.SShift;
                //IS  PROMOTION
                cmd.Parameters.Add(new SqlParameter("@ISPROMOTION", SqlDbType.NVarChar, 23)).Value = objHeaderInfo.ISPROMOTION;

                cmd.Parameters.Add(new SqlParameter("@PROMWEIGHT", SqlDbType.Decimal, 9)).Value = objHeaderInfo.PROMWEIGHT;



                cmd.Parameters.Add(new SqlParameter("@MSONO", SqlDbType.NVarChar, 100)).Value = objHeaderInfo.MSONO;
                cmd.Parameters.Add(new SqlParameter("@FLGMULTI", SqlDbType.Int, 11)).Value = objHeaderInfo.FlgMulti;
                cmd.Parameters.Add(new SqlParameter("@BUILDNO", SqlDbType.VarChar, 10)).Value = UserAuthorization.BuildNo;
                cmd.ExecuteNonQuery();
                objHeaderInfo.DocNo = Convert.ToInt32(cmd.Parameters["@DOCNO"].Value);
                if (objHeaderInfo.LstDetailInfo != null && objHeaderInfo.LstDetailInfo.Count > 0)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"USP_INSERTDELIVERYD";
                    cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = objHeaderInfo.DocNo;

                    SqlParameter pPONo = new SqlParameter("@SONO", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pPONo);
                    SqlParameter pPODocEntry = new SqlParameter("@SODOCENTRY", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pPODocEntry);
                    SqlParameter pLineNum = new SqlParameter("@LINENUM", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pLineNum); 
                    SqlParameter pItemCode = new SqlParameter("@ITEMCODE", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pItemCode);
                    SqlParameter pWhsCode = new SqlParameter("@WHSCODE", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pWhsCode); 
                    SqlParameter pPOQty = new SqlParameter("@SOQTY", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pPOQty);
                    SqlParameter pPOBALQty = new SqlParameter("@SOBALQTY", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pPOBALQty);                    
                    SqlParameter pPostedWeight = new SqlParameter("@DISPATCHQTY", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pPostedWeight);
                    SqlParameter iSPromotion = new SqlParameter("@ISPROMOTION", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(iSPromotion);  
                    SqlParameter pPromWeigh = new SqlParameter("@PROMWEIGHT", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pPromWeigh);
                    SqlParameter pNoofBags = new SqlParameter("@NOOFBG", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pNoofBags);


                    //New Tare Weight 
                    SqlParameter pPostTareweight = new SqlParameter("@TAREWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pPostTareweight);
                    SqlParameter pPostGrossWeight = new SqlParameter("@GROSSWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pPostGrossWeight);
                    SqlParameter pPostNetWeight = new SqlParameter("@NETWEIGHT", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pPostNetWeight);
                    SqlParameter pPostLoad = new SqlParameter("@LOADQTY", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pPostLoad);

                    SqlParameter pPostTareweightTon = new SqlParameter("@TareWeighTon", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pPostTareweightTon);
                    SqlParameter pPostGrossWeightTon = new SqlParameter("@GrossWeighTon", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pPostGrossWeightTon);
                    SqlParameter pPostNetWeightTon = new SqlParameter("@NetWeighTon", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pPostNetWeightTon);


                    SqlParameter pId_Col = new SqlParameter("@IId_Col", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pId_Col);
                    pId_Col.Direction = ParameterDirection.InputOutput;
                    foreach (clsDetailInfo objDetail in objHeaderInfo.LstDetailInfo)
                    {
                        pPONo.Value = objDetail.PONo;
                        pPODocEntry.Value = objDetail.PODocEntry;
                        pLineNum.Value = objDetail.LineNum;   
                        pItemCode.Value = objDetail.ItemCode;
                        pWhsCode.Value = objDetail.WhsCode;
                        pPOQty.Value = objDetail.POQty;
                        pPOBALQty.Value = objDetail.POBalQty;
                        pPostedWeight.Value = objDetail.PostedWeight;
                        pPostTareweight.Value = objDetail.TareWeight; 
                        pPostGrossWeight.Value = objDetail.GrossWeight; 
                        pPostNetWeight.Value = objDetail.NetWeight;
                        pPostLoad.Value = objDetail.LoadQty;

                        pPostTareweightTon.Value = objDetail.TareWeightTon;
                        pPostGrossWeightTon.Value = objDetail.GrossWeightTon;
                        pPostNetWeightTon.Value = objDetail.NetWeightTon;

                        iSPromotion.Value = objDetail.IsPromotion;
                        pPromWeigh.Value = objDetail.IsPromotionWeig;
                        pNoofBags.Value = objDetail.noOfBg;
                        pId_Col.Value = objDetail.Id_Col;
                        cmd.ExecuteNonQuery();
                        deleteditems = deleteditems + Convert.ToString(cmd.Parameters["@IId_Col"].Value) + ",";
                    }
                    deleteditems = deleteditems + "0";
                    cmd.Parameters.Clear();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "DELETE FROM WBADLN1 WHERE DOCNO = " + objHeaderInfo.DocNo + " AND IID_COL NOT IN (" + deleteditems + ")";
                    cmd.ExecuteNonQuery();
                }

                cmd.Parameters.Clear();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = @"USP_INSERTDELIVERYB";
                cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = objHeaderInfo.DocNo;
                SqlParameter pBulkerSeal = new SqlParameter("@BulkerSeal", SqlDbType.NVarChar, 50);
                cmd.Parameters.Add(pBulkerSeal);
                foreach(string s in objHeaderInfo.ClstBulkerSeals)
                {
                    pBulkerSeal.Value =s;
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


        public string InsertPromotionData(clsPromotionHeaderInfo objHeaderInfo)
        {
            SqlTransaction tr = null;
            try
            {
                string keepRegions = "";
                string keepItems = "";
                string keepBp = "";

                conn.Open();
                tr = conn.BeginTransaction();

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.Transaction = tr;
                cmd.CommandType = System.Data.CommandType.Text;

                // ============================
                // 1) Header (MASTER)
                // ============================
                cmd.CommandText = @"EXEC dbo.USP_INSERTWBM @DOCNO OUTPUT, @FROMDATE, @TODATE, @REMARKS,@PromotionType, @ADDUSER,@IsActive";

                SqlParameter pDocNo = new SqlParameter("@DOCNO", SqlDbType.Int);
                pDocNo.Direction = ParameterDirection.InputOutput;
                pDocNo.Value = objHeaderInfo.DocNo; // 0 or existing DocNo
                cmd.Parameters.Add(pDocNo);

                cmd.Parameters.Add(new SqlParameter("@FROMDATE", SqlDbType.Date)).Value = objHeaderInfo.FromDate;
                cmd.Parameters.Add(new SqlParameter("@TODATE", SqlDbType.Date)).Value = objHeaderInfo.ToDate;
                cmd.Parameters.Add(new SqlParameter("@REMARKS", SqlDbType.VarChar, 500)).Value = (object)objHeaderInfo.Remarks ?? DBNull.Value;
                cmd.Parameters.Add(new SqlParameter("@PromotionType", SqlDbType.VarChar, 500)).Value = objHeaderInfo.PromotionType;

                cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.VarChar, 50)).Value = (object)objHeaderInfo.AddUser ?? DBNull.Value;
                
                bool isActive = false;
                if (!string.IsNullOrWhiteSpace(objHeaderInfo.PromotionType))
                {
                    bool.TryParse(objHeaderInfo.PromotionType, out isActive);
                }
                cmd.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit)).Value = isActive;


                cmd.ExecuteNonQuery();
                objHeaderInfo.DocNo = Convert.ToInt32(cmd.Parameters["@DOCNO"].Value);

                // ============================
                // 2) Regions (DETAIL)
                // ============================
                if (objHeaderInfo.LstRegions != null)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"EXEC dbo.USP_INSERTWBREGIOND @DOCNO, @RID, @RNAME,@AllowQty, @ISPROMO, @ROWID OUTPUT";
                    cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int)).Value = objHeaderInfo.DocNo;          
                    SqlParameter pRid = new SqlParameter("@RID", SqlDbType.NVarChar, 50); cmd.Parameters.Add(pRid);   
                    SqlParameter pRName = new SqlParameter("@RNAME", SqlDbType.NVarChar, 50); cmd.Parameters.Add(pRName);
                    SqlParameter pIsPromo = new SqlParameter("@ISPROMO", SqlDbType.Bit); cmd.Parameters.Add(pIsPromo);
                    SqlParameter pAllowQty = new SqlParameter("@AllowQty", SqlDbType.Decimal); cmd.Parameters.Add(pAllowQty);
                    SqlParameter pRowIdR = new SqlParameter("@ROWID", SqlDbType.Int); pRowIdR.Direction = ParameterDirection.InputOutput; cmd.Parameters.Add(pRowIdR);

                    foreach (var r in objHeaderInfo.LstRegions)
                    {
                        pRid.Value = r.RId ?? (object)DBNull.Value;
                        pRName.Value = r.RName ?? (object)DBNull.Value;
                        pIsPromo.Value = r.IsPromo;
                        pAllowQty.Value = r.AllowQty;
                        pRowIdR.Value = DBNull.Value;

                        cmd.ExecuteNonQuery();
                        r.RowId = Convert.ToInt32(cmd.Parameters["@ROWID"].Value);
                        keepRegions += r.RowId.ToString() + ",";
                    }

                    keepRegions += "0"; // safeguard
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"
                    DELETE T FROM dbo.WB_Region T
                    WHERE T.HeaderId = (SELECT HeaderId FROM dbo.WB_Header WHERE DocNo = @DOCNO)
                    AND T.RowId NOT IN (" + keepRegions + ")";
                    cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int)).Value = objHeaderInfo.DocNo;
                    cmd.ExecuteNonQuery();
                }

                // ============================
                // 3) Items (DETAIL)
                // ============================
                if (objHeaderInfo.LstItems != null)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"EXEC dbo.USP_INSERTWBITEMD @DOCNO, @ITEMCODE, @ITEMNAME,@AllowQty,@MinQty, @ISTAXABLE,@RangeItm, @ROWID OUTPUT";
                    cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int)).Value = objHeaderInfo.DocNo;

                    SqlParameter pCode = new SqlParameter("@ITEMCODE", SqlDbType.NVarChar, 30); cmd.Parameters.Add(pCode);
                    SqlParameter pName = new SqlParameter("@ITEMNAME", SqlDbType.NVarChar, 30); cmd.Parameters.Add(pName);
                    SqlParameter pTax = new SqlParameter("@ISTAXABLE", SqlDbType.Bit); cmd.Parameters.Add(pTax);
                    SqlParameter pAllowQty = new SqlParameter("@AllowQty", SqlDbType.Decimal); cmd.Parameters.Add(pAllowQty);

                    SqlParameter pMinQty = new SqlParameter("@MinQty", SqlDbType.Decimal); cmd.Parameters.Add(pMinQty);
                    SqlParameter pRangeItm = new SqlParameter("@RangeItm", SqlDbType.Decimal); cmd.Parameters.Add(pRangeItm);
                    SqlParameter pRowIdI = new SqlParameter("@ROWID", SqlDbType.Int); pRowIdI.Direction = ParameterDirection.InputOutput; cmd.Parameters.Add(pRowIdI);

                    foreach (var it in objHeaderInfo.LstItems)
                    {
                        pCode.Value = it.ItemCode ?? (object)DBNull.Value;
                        pName.Value = it.ItemName ?? (object)DBNull.Value;

                        pAllowQty.Value = it.AllowQty;
                        pMinQty.Value = it.MinQty;
                        pTax.Value = it.IsTaxable;
                        pRangeItm.Value = it.RangeItm;
                        pRowIdI.Value = DBNull.Value;

                        cmd.ExecuteNonQuery();
                        it.RowId = Convert.ToInt32(cmd.Parameters["@ROWID"].Value);
                        keepItems += it.RowId.ToString() + ",";
                    }

                    keepItems += "0";
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"
DELETE T FROM dbo.WB_Items T
WHERE T.HeaderId = (SELECT HeaderId FROM dbo.WB_Header WHERE DocNo = @DOCNO)
  AND T.RowId NOT IN (" + keepItems + ")";
                    cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int)).Value = objHeaderInfo.DocNo;
                    cmd.ExecuteNonQuery();
                }

                // ============================
                // 4) Customers / BPs (DETAIL)
                // ============================
                if (objHeaderInfo.LstCustomers != null)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"EXEC dbo.USP_INSERTWBBPD @DOCNO, @CARDCODE, @CARDNAME,@AllowQty, @ISIMPORTANT, @ADDEDBY, @ROWID OUTPUT";
                    cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int)).Value = objHeaderInfo.DocNo;

                    SqlParameter pCardCode = new SqlParameter("@CARDCODE", SqlDbType.NVarChar, 500); cmd.Parameters.Add(pCardCode);
                    SqlParameter pCardName = new SqlParameter("@CARDNAME", SqlDbType.NVarChar, 500); cmd.Parameters.Add(pCardName);

                    SqlParameter pAllowQty = new SqlParameter("@AllowQty", SqlDbType.Decimal); cmd.Parameters.Add(pAllowQty);
                    SqlParameter pImp = new SqlParameter("@ISIMPORTANT", SqlDbType.Bit); cmd.Parameters.Add(pImp);
                    SqlParameter pAddedBy = new SqlParameter("@ADDEDBY", SqlDbType.NVarChar, 50); cmd.Parameters.Add(pAddedBy);
                    SqlParameter pRowIdBP = new SqlParameter("@ROWID", SqlDbType.Int); pRowIdBP.Direction = ParameterDirection.InputOutput; cmd.Parameters.Add(pRowIdBP);

                    foreach (var bp in objHeaderInfo.LstCustomers)
                    {
                        pCardCode.Value = (object)bp.CardCode ?? DBNull.Value;
                        pCardName.Value = (object)bp.CardName ?? DBNull.Value;

                        pAllowQty.Value = bp.AllowQty;
                        pImp.Value = bp.IsImportant;
                        pAddedBy.Value = (object)bp.AddedBy ?? (object)objHeaderInfo.AddUser ?? DBNull.Value;
                        pRowIdBP.Value = DBNull.Value;

                        cmd.ExecuteNonQuery();
                        bp.RowId = Convert.ToInt32(cmd.Parameters["@ROWID"].Value);
                        keepBp += bp.RowId.ToString() + ",";
                    }

                    keepBp += "0";
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"
        DELETE T FROM dbo.WB_BusinessPartner T
        WHERE T.HeaderId = (SELECT HeaderId FROM dbo.WB_Header WHERE DocNo = @DOCNO)
          AND T.RowId NOT IN (" + keepBp + ")";
                    cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int)).Value = objHeaderInfo.DocNo;
                    cmd.ExecuteNonQuery();
                }

                tr.Commit();
                return objHeaderInfo.DocNo.ToString();
            }
            catch (Exception ex)
            {
                tr?.Rollback();
                throw;
            }
            finally
            {
                conn.Close();
            }
        }

        public string UpdatePromotionData(clsPromotionHeaderInfo objHeaderInfo,int HeaderId)
        {
            SqlTransaction tr = null;
            try
            {
                string keepRegions = "";
                string keepItems = "";
                string keepBp = "";

                conn.Open();
                tr = conn.BeginTransaction();

                int headerId = HeaderId; // <<< you said you have this
                if (headerId <= 0)
                    throw new InvalidOperationException("HeaderId is required for update.");

                int docNo; // will fetch from DB to keep detail SPs unchanged

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.Transaction = tr;
                    cmd.CommandType = CommandType.Text;

                    // ============================
                    // 1) Header UPDATE (by HeaderId)
                    // ============================
                    cmd.CommandText = @"EXEC dbo.USP_UPDATEWBM @HEADERID, @DOCNO, @FROMDATE, @TODATE, @REMARKS, @PromotionType, @ADDUSER,@IsActive";
                    cmd.Parameters.Add(new SqlParameter("@HEADERID", SqlDbType.Int)).Value = headerId;
                    // You can pass whatever you currently have in objHeaderInfo.DocNo (or NULL)
                    cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int)).Value =
                        objHeaderInfo.DocNo == 0 ? (object)DBNull.Value : objHeaderInfo.DocNo;

                    cmd.Parameters.Add(new SqlParameter("@FROMDATE", SqlDbType.Date)).Value = objHeaderInfo.FromDate;
                    cmd.Parameters.Add(new SqlParameter("@TODATE", SqlDbType.Date)).Value = objHeaderInfo.ToDate;
                    cmd.Parameters.Add(new SqlParameter("@REMARKS", SqlDbType.VarChar, 500)).Value =
                        (object)objHeaderInfo.Remarks ?? DBNull.Value;
                    cmd.Parameters.Add(new SqlParameter("@PromotionType", SqlDbType.VarChar, 500)).Value =
                        (object)objHeaderInfo.PromotionType ?? DBNull.Value;
                    cmd.Parameters.Add(new SqlParameter("@ADDUSER", SqlDbType.VarChar, 50)).Value =
                        (object)objHeaderInfo.AddUser ?? DBNull.Value;

                    cmd.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit)).Value =
                        (object)objHeaderInfo.PromotionType ?? DBNull.Value;

                    // read back DocNo from the proc’s SELECT (so detail SPs use the right one)
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (!rdr.Read())
                            throw new InvalidOperationException("USP_UPDATEWBM did not return DocNo.");
                        docNo = rdr.GetInt32(0);
                        objHeaderInfo.DocNo = docNo; // keep your object in sync
                    }

                    // ============================
                    // 2) Regions (DETAIL) — upsert via your existing SP
                    // ============================
                    if (objHeaderInfo.LstRegions != null)
                    {
                        cmd.Parameters.Clear();
                        cmd.CommandText = @"EXEC dbo.USP_INSERTWBREGIOND @DOCNO, @RID, @RNAME, @AllowQty, @ISPROMO, @ROWID OUTPUT";
                        cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int)).Value = docNo;

                        SqlParameter pRid = new SqlParameter("@RID", SqlDbType.NVarChar, 50); cmd.Parameters.Add(pRid);
                        SqlParameter pRName = new SqlParameter("@RNAME", SqlDbType.NVarChar, 50); cmd.Parameters.Add(pRName);
                        SqlParameter pAllowQty = new SqlParameter("@AllowQty", SqlDbType.Decimal); cmd.Parameters.Add(pAllowQty);
                        SqlParameter pIsPromo = new SqlParameter("@ISPROMO", SqlDbType.Bit); cmd.Parameters.Add(pIsPromo);
                        SqlParameter pRowIdR = new SqlParameter("@ROWID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                        cmd.Parameters.Add(pRowIdR);

                        keepRegions = "";
                        foreach (var r in objHeaderInfo.LstRegions)
                        {
                            pRid.Value = (object)r.RId ?? DBNull.Value;
                            pRName.Value = (object)r.RName ?? DBNull.Value;
                            pAllowQty.Value = r.AllowQty;
                            pIsPromo.Value = r.IsPromo;
                            pRowIdR.Value = DBNull.Value;

                            cmd.ExecuteNonQuery();
                            r.RowId = Convert.ToInt32(cmd.Parameters["@ROWID"].Value);
                            keepRegions += r.RowId.ToString() + ",";
                        }
                        keepRegions += "0";

                        // cleanup by HeaderId (not DocNo) so it’s robust
                        cmd.Parameters.Clear();
                        cmd.CommandText = @"
                    DELETE T
                    FROM dbo.WB_Region T
                    WHERE T.HeaderId = @HEADERID
                      AND T.RowId NOT IN (" + keepRegions + ")";
                        cmd.Parameters.Add(new SqlParameter("@HEADERID", SqlDbType.Int)).Value = headerId;
                        cmd.ExecuteNonQuery();
                    }

                    // ============================
                    // 3) Items (DETAIL)
                    // ============================
                    if (objHeaderInfo.LstItems != null)
                    {
                        cmd.Parameters.Clear();
                        cmd.CommandText = @"EXEC dbo.USP_INSERTWBITEMD @DOCNO, @ITEMCODE, @ITEMNAME, @AllowQty, @MinQty, @ISTAXABLE,@RangeItm, @ROWID OUTPUT";
                        cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int)).Value = docNo;

                        SqlParameter pCode = new SqlParameter("@ITEMCODE", SqlDbType.NVarChar, 30); cmd.Parameters.Add(pCode);
                        SqlParameter pName = new SqlParameter("@ITEMNAME", SqlDbType.NVarChar, 30); cmd.Parameters.Add(pName);
                        SqlParameter pAllowQty = new SqlParameter("@AllowQty", SqlDbType.Decimal); cmd.Parameters.Add(pAllowQty);
                        SqlParameter pMinQty = new SqlParameter("@MinQty", SqlDbType.Decimal); cmd.Parameters.Add(pMinQty);
                        SqlParameter pTax = new SqlParameter("@ISTAXABLE", SqlDbType.Bit); cmd.Parameters.Add(pTax);
                        SqlParameter pRangeItm = new SqlParameter("@RangeItm", SqlDbType.Decimal); cmd.Parameters.Add(pRangeItm);
                        SqlParameter pRowIdI = new SqlParameter("@ROWID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                        cmd.Parameters.Add(pRowIdI);

                        keepItems = "";
                        foreach (var it in objHeaderInfo.LstItems)
                        {
                            pCode.Value = (object)it.ItemCode ?? DBNull.Value;
                            pName.Value = (object)it.ItemName ?? DBNull.Value;
                            pAllowQty.Value = it.AllowQty;
                            pMinQty.Value = it.MinQty;
                            pTax.Value = it.IsTaxable;
                            pRangeItm.Value = it.RangeItm;
                            pRowIdI.Value = DBNull.Value;

                            cmd.ExecuteNonQuery();
                            it.RowId = Convert.ToInt32(cmd.Parameters["@ROWID"].Value);
                            keepItems += it.RowId.ToString() + ",";
                        }
                        keepItems += "0";

                        cmd.Parameters.Clear();
                        cmd.CommandText = @"
DELETE T
FROM dbo.WB_Items T
WHERE T.HeaderId = @HEADERID
  AND T.RowId NOT IN (" + keepItems + ")";
                        cmd.Parameters.Add(new SqlParameter("@HEADERID", SqlDbType.Int)).Value = headerId;
                        cmd.ExecuteNonQuery();
                    }

                    // ============================
                    // 4) Customers / BPs (DETAIL)
                    // ============================
                    if (objHeaderInfo.LstCustomers != null)
                    {
                        cmd.Parameters.Clear();
                        cmd.CommandText = @"EXEC dbo.USP_INSERTWBBPD @DOCNO, @CARDCODE, @CARDNAME, @AllowQty, @ISIMPORTANT, @ADDEDBY, @ROWID OUTPUT";
                        cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int)).Value = docNo;

                        SqlParameter pCardCode = new SqlParameter("@CARDCODE", SqlDbType.NVarChar, 500); cmd.Parameters.Add(pCardCode);
                        SqlParameter pCardName = new SqlParameter("@CARDNAME", SqlDbType.NVarChar, 500); cmd.Parameters.Add(pCardName);
                        SqlParameter pAllowQty = new SqlParameter("@AllowQty", SqlDbType.Decimal); cmd.Parameters.Add(pAllowQty);
                        SqlParameter pImp = new SqlParameter("@ISIMPORTANT", SqlDbType.Bit); cmd.Parameters.Add(pImp);
                        SqlParameter pAddedBy = new SqlParameter("@ADDEDBY", SqlDbType.NVarChar, 50); cmd.Parameters.Add(pAddedBy);
                        SqlParameter pRowIdBP = new SqlParameter("@ROWID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                        cmd.Parameters.Add(pRowIdBP);

                        keepBp = "";
                        foreach (var bp in objHeaderInfo.LstCustomers)
                        {
                            pCardCode.Value = (object)bp.CardCode ?? DBNull.Value;
                            pCardName.Value = (object)bp.CardName ?? DBNull.Value;
                            pAllowQty.Value = bp.AllowQty;
                            pImp.Value = bp.IsImportant;
                            pAddedBy.Value = (object)bp.AddedBy ?? (object)objHeaderInfo.AddUser ?? DBNull.Value;
                            pRowIdBP.Value = DBNull.Value;

                            cmd.ExecuteNonQuery();
                            bp.RowId = Convert.ToInt32(cmd.Parameters["@ROWID"].Value);
                            keepBp += bp.RowId.ToString() + ",";
                        }
                        keepBp += "0";

                        cmd.Parameters.Clear();
                        cmd.CommandText = @"
                    DELETE T
                    FROM dbo.WB_BusinessPartner T
                    WHERE T.HeaderId = @HEADERID
                      AND T.RowId NOT IN (" + keepBp + ")";
                        cmd.Parameters.Add(new SqlParameter("@HEADERID", SqlDbType.Int)).Value = headerId;
                        cmd.ExecuteNonQuery();
                    }
                }

                tr.Commit();
                return objHeaderInfo.DocNo.ToString();
            }
            catch
            {
                tr?.Rollback();
                throw;
            }
            finally
            {
                conn.Close();
            }
        }




        public void DeleteDeliveryData(string docNum)
        {
            SqlTransaction tr = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                tr = conn.BeginTransaction();
                cmd.Transaction = tr;
                cmd.CommandText = @"CALL USP_DELETEDELIVERYDATA(?)";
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
        public DataTable GetSOItemsData(string search, string searchBy,string CardCode)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                //string query = @"SELECT ITEMCODE,ITEMNAME,ITEMGROUP,ORDERQTY,BALQTY FROM UDF_GETOPENSOITEMS('"+ CardCode + "') WHERE UPPER(" + searchBy + ") LIKE UPPER('%" + search + "%') ORDER BY ITEMNAME";
                string query = @"SELECT ITEMCODE,ITEMNAME,ITEMGROUP,ORDERQTY,BALQTY FROM VW_WBASOITEMLIST WHERE UPPER(" + searchBy + ") LIKE UPPER('%" + search + "%') AND CARDCODE = '"+CardCode+"' ORDER BY ITEMNAME";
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


        public DataTable getRegionData()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                //string query = @"SELECT ITEMCODE,ITEMNAME,ITEMGROUP,ORDERQTY,BALQTY FROM UDF_GETOPENSOITEMS('"+ CardCode + "') WHERE UPPER(" + searchBy + ") LIKE UPPER('%" + search + "%') ORDER BY ITEMNAME";
                string query = @"Select ID,Code,Name from WBADESTINATION ";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("REGIONS");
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
        //GetHeader Field
        public DataTable getHeader(string HeaderEn = "",string FromDate = "", string ToDate = "",string Valid = "")
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = "";
                //string query = @"SELECT ITEMCODE,ITEMNAME,ITEMGROUP,ORDERQTY,BALQTY FROM UDF_GETOPENSOITEMS('"+ CardCode + "') WHERE UPPER(" + searchBy + ") LIKE UPPER('%" + search + "%') ORDER BY ITEMNAME";
                if (!string.IsNullOrEmpty(HeaderEn))
                {
                    query = @"Select * from WB_Header T0 where HeaderId = '" + HeaderEn + "'";
                }
                else if (string.IsNullOrEmpty(FromDate))
                {
                    query = @"Select * from WB_Header T0";
                }
                else
                {
                    query = @"Select * from WB_Header T0 where FromDate >= '" + FromDate + "' and ToDate <= '"+ToDate+"'";
                    if (!string.IsNullOrEmpty(Valid))
                    {
                        query = @"Select * from WB_Header T0 where FromDate >= '" + FromDate + "' and ToDate <= '" + ToDate + "' and PromotionType = '"+ Valid + "'";
                    }
                }
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("HEADER");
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
        //GetHeader Field
        public DataTable GetRegion(int oDocNum)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                //string query = @"SELECT ITEMCODE,ITEMNAME,ITEMGROUP,ORDERQTY,BALQTY FROM UDF_GETOPENSOITEMS('"+ CardCode + "') WHERE UPPER(" + searchBy + ") LIKE UPPER('%" + search + "%') ORDER BY ITEMNAME";
                string query = @"Select * from WB_Region T0 where T0.HeaderId = '"+oDocNum+"'";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("REGION");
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
        //Items Field
        public DataTable GetItems(int oDocNum)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                //string query = @"SELECT ITEMCODE,ITEMNAME,ITEMGROUP,ORDERQTY,BALQTY FROM UDF_GETOPENSOITEMS('"+ CardCode + "') WHERE UPPER(" + searchBy + ") LIKE UPPER('%" + search + "%') ORDER BY ITEMNAME";
                string query = @"Select * from WB_Items T0 where T0.HeaderId = '" + oDocNum + "'";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("ITEMS");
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
        //Items BP
        public DataTable GETBP(int oDocNum)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                //string query = @"SELECT ITEMCODE,ITEMNAME,ITEMGROUP,ORDERQTY,BALQTY FROM UDF_GETOPENSOITEMS('"+ CardCode + "') WHERE UPPER(" + searchBy + ") LIKE UPPER('%" + search + "%') ORDER BY ITEMNAME";
                string query = @"Select * from WB_BusinessPartner T0 where T0.HeaderId = '" + oDocNum + "'";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("ITEMS");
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
        //For Promotion
        public DataTable PromotionItem(string oItemCode,string Qty,string Region,string CardCode,string date)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = $@"
            SELECT 
                CASE 
                    WHEN {Qty} >= MinQty 
                    THEN CAST(({Qty} / MinQty) * AllowQty AS DECIMAL(18,2)) 
                    ELSE 0  
                END AS AllowedQty
                FROM WB_Items   
                WHERE ItemCode = '{oItemCode}'
                  AND AllowQty > 0;";
                                query = $@"
                DECLARE @ItemCode nvarchar(30) = N'{oItemCode}';
                DECLARE @Qty      decimal(18,4) = {Qty};         
                Declare @Region nvarchar(80) = N'{Region}';
                Declare @CardCode nvarchar(80) = N'{CardCode}';
 
                SELECT Top 1 T1.AllowQty as AllowedQty
                FROM dbo.WB_Header            AS T0
                INNER JOIN dbo.WB_Items       AS T1 ON T0.HeaderId = T1.HeaderId AND T1.IsTaxable = 1
                INNER JOIN dbo.WB_Region      AS T2 ON T0.HeaderId = T2.HeaderId AND T2.IsPromo   = 1
                INNER JOIN dbo.WB_BusinessPartner AS T3 ON T0.HeaderId = T3.HeaderId AND T3.IsImportant = 1
                WHERE
                    T0.IsActive = 1
                AND T0.ToDate >= '{date}'
                    AND T1.ItemCode = @ItemCode
	                And T2.RName = @Region
	                AND T3.CardCode = @CardCode
                    AND @Qty >= ISNULL(T1.MinQty, 0)
                    AND @Qty <=  CASE
                    WHEN T1.RangeItm IS NULL OR T1.RangeItm = 0
                        THEN 999999999.0   
                    ELSE T1.RangeItm
                END;
				       ";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("ITEMS");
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

        public DataTable getItemsData()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT ITEMCODE,ITEMNAME,MANBATCH,UOM FROM VW_ITEMS";
                 query = @"SELECT *
FROM VW_ITEMS
WHERE ItemCode LIKE 'FIN-20-%'
  AND (
        (ItemName LIKE 'SRC %' OR ItemName LIKE 'OPC %')
      )";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("ITEMS");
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
        public DataTable Promotion(string qUERY)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
             
                SqlDataAdapter hada = new SqlDataAdapter(qUERY, conn);
                DataTable dt = new DataTable("promotion");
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
        public DataTable GetBusinessPartner()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                //string query = @"SELECT ITEMCODE,ITEMNAME,ITEMGROUP,ORDERQTY,BALQTY FROM UDF_GETOPENSOITEMS('"+ CardCode + "') WHERE UPPER(" + searchBy + ") LIKE UPPER('%" + search + "%') ORDER BY ITEMNAME";
                string query = @"Select    CARDCODE,CARDNAME FROM VW_BUSINESSPARTNER where CARDTYPE  = 'C'";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("BUSINESSPARTNER");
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
        public DataTable GetOpenSOS(string cardCode, string itemCode)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBAOPENSOS x WHERE CARDCODE = '" + cardCode + "' AND ITEMCODE = '" + itemCode + "' AND OPENQTY > 0  ORDER BY x.DOCNUM,x.LINENUM";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("SODATA");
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

        public void UpdateReportFlag(string docNo,string Flg)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"USP_UPDATEDELIVERYREPORTFLAG";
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

        public string LockUnLockRecord(string DocNo, string LckStat)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"USP_LOCKUNLOCKRECORD";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = DocNo;
                cmd.Parameters.Add(new SqlParameter("@LCKUSER", SqlDbType.VarChar, 25)).Value = UserAuthorization.AddUser;
                cmd.Parameters.Add(new SqlParameter("@LCKSTAT", SqlDbType.Char, 1)).Value = LckStat;
                SqlParameter pMessage = new SqlParameter("@MESSAGE", SqlDbType.VarChar,200);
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
    

        public decimal GetFirstWeightOfPrevoiuseDocument()
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                //string query = @"SELECT TOP 1 TAREWEIGHT FROM WBAODLN ORDER BY DOCNO DESC";
                string query = @"SELECT TOP 1 TAREWEIGHT FROM WBADLN1 ORDER BY DOCNO DESC";
                cmd.Connection = conn;
                cmd.CommandText = query;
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

        public decimal GetSecondWeightOfPrevoiuseDocument(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT TOP 1 GROSSWEIGHT FROM WBAODLN WHERE DOCNO < "+docNo+" ORDER BY DOCNO DESC";
                cmd.Connection = conn;
                cmd.CommandText = query;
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

        public DataTable GetSOItemDetail(string sODocEntry, string lineNum)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT  * FROM VW_OPENSOS WHERE DOCENTRY =  " + sODocEntry + @"  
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

        public string GetUomCode(string sONO, string SOLineNum,string itemCode)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT CASE WHEN o.""UomName"" = 'Tons' AND 
                                 ISNLL((SELECT i.""InvntryUom"" FROM OITM i WHERE i.""ItemCode"" = d.""ItemCode""),'') = 'Tons'
                                 THEN d.""UomCode"" ELSE 'Manual' END AS UOMCode FROM ORDR m
                                 INNER JOIN RDR1 d ON m.""DocEntry"" = d.""DocEntry""
                                 LEFT JOIN OUOM o ON d.""UomEntry"" = o.""UomEntry""
                                 WHERE m.""DocNum"" = '" + sONO+@"' AND d.""LineNum"" = '"+ SOLineNum + @"' AND d.""ItemCode"" = '"+itemCode+"'";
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

        public DataTable GetOpenSOSByDocEntries(string sodocentries)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_OPENSOS x WHERE DOCENTRY IN (" + sodocentries + ") ORDER BY x.DOCNUM,x.LINENUM";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("SODATA");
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

        public string GetDeliveryUomCode(string DELNO, string DELLineNum, string itemCode)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT CASE WHEN o.""UomName"" = 'Tons' AND 
                                 ISNLL((SELECT i.""InvntryUom"" FROM OITM i WHERE i.""ItemCode"" = d.""ItemCode""),'') = 'Tons'
                                 THEN d.""UomCode"" ELSE 'Manual' END AS UOMCode FROM ODLN m
                                 INNER JOIN DLN1 d ON m.""DocEntry"" = d.""DocEntry""
                                 LEFT JOIN OUOM o ON d.""UomEntry"" = o.""UomEntry""
                                 WHERE m.""DocNum"" = '" + DELNO + @"' AND d.""LineNum"" = '" + DELLineNum + @"' AND d.""ItemCode"" = '" + itemCode + "'";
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

        public clsUomCodes GetUomDetail(string sONO, string SOLineNum, string itemCode)
        {
            try
            {
                string objecttype = "15";
                if (UserAuthorization.SOTargetDocument == "Invoice")
                    objecttype = "13";
                clsUomCodes objUomCode = new clsUomCodes();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT ISNLL((SELECT nn.""Series"" FROM NNM1 nn WHERE nn.""SeriesName"" = n.""SeriesName"" AND nn.""ObjectCode"" = '"+objecttype+ @"'), 
                                 (SELECT MIN(nn.""Series"") FROM NNM1 nn WHERE nn.""ObjectCode"" = '" + objecttype + @"' AND nn.""Locked"" = 'N')) AS ""Series"", m.""BPLId"",
                                 m.""DocCur"",CASE WHEN d.""UomCode"" = 'Manual' THEN 'Liters' ELSE o.""UomName"" END AS ""SalesUom"", 
                                 ISNLL((SELECT i.""InvntryUom"" FROM OITM i WHERE i.""ItemCode"" = d.""ItemCode""),'') AS ""InventoryUom"" FROM ORDR m
                                 INNER JOIN RDR1 d ON m.""DocEntry"" = d.""DocEntry""
                                 INNER JOIN NNM1 n ON m.""Series"" = n.""Series""
                                 LEFT JOIN OUOM o ON d.""UomEntry"" = o.""UomEntry""
                                 WHERE m.""DocNum"" = '" + sONO + @"' AND d.""LineNum"" = '" + SOLineNum + @"' AND d.""ItemCode"" = '" + itemCode + "'";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataReader dr = cmd.ExecuteReader();
                dr.Read();
                objUomCode.Series = Convert.ToString(dr["Series"]);
                objUomCode.Branch = Convert.ToString(dr["BPLId"]);
                objUomCode.DocCurr = Convert.ToString(dr["DocCur"]);
                objUomCode.SaleUom = Convert.ToString(dr["SalesUom"]);
                objUomCode.InventoryUom = Convert.ToString(dr["InventoryUom"]);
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
        public clsUomCodes GetDeliveryUomDetail(string DELNO, string DELLineNum, string itemCode)
        {
            try
            {
                clsUomCodes objUomCode = new clsUomCodes();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT ISNLL((SELECT nn.""Series"" FROM NNM1 nn WHERE nn.""SeriesName"" = n.""SeriesName"" AND nn.""ObjectCode"" = '16'), 
                                 (SELECT MIN(nn.""Series"") FROM NNM1 nn WHERE nn.""ObjectCode"" = '16' AND nn.""Locked"" = 'N')) AS ""Series"", m.""BPLId"",
                                 m.""DocCur"",CASE WHEN d.""UomCode"" = 'Manual' THEN 'Liters' ELSE o.""UomName"" END AS ""SalesUom"", 
                                 ISNLL((SELECT i.""InvntryUom"" FROM OITM i WHERE i.""ItemCode"" = d.""ItemCode""),'') AS ""InventoryUom"" FROM ODLN m
                                 INNER JOIN DLN1 d ON m.""DocEntry"" = d.""DocEntry""
                                 INNER JOIN NNM1 n ON m.""Series"" = n.""Series""
                                 LEFT JOIN OUOM o ON d.""UomEntry"" = o.""UomEntry""
                                 WHERE m.""DocNum"" = '" + DELNO + @"' AND d.""LineNum"" = '" + DELLineNum + @"' AND d.""ItemCode"" = '" + itemCode + "'";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataReader dr = cmd.ExecuteReader();
                dr.Read();
                objUomCode.Series = Convert.ToString(dr["Series"]);
                objUomCode.Branch = Convert.ToString(dr["BPLId"]);
                objUomCode.DocCurr = Convert.ToString(dr["DocCur"]);
                objUomCode.SaleUom = Convert.ToString(dr["SalesUom"]);
                objUomCode.InventoryUom = Convert.ToString(dr["InventoryUom"]);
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

        public DataTable GetReturnsMasterDataByDocNum(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBARETURNMDATA x WHERE DOCNO = " + docNo + " ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("RETURNMDATA");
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

        public DataTable GetReturnsDetailData(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBARETURNDDATA x WHERE DOCNO = " + docNo + " ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("RETURNDDATA");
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

        public DataTable GetDeliveryMasterData(string form,string status, string search, string searchBy)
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
                if (form == "Delivery")
                    query = @"SELECT * FROM VW_WBADELIVERYMDATA x WHERE " + filter + " UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%') 
                     AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY x.DOCNO";
                else
                    query = @"SELECT * FROM VW_WBARETURNMDATA x WHERE " + filter + " UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%') 
                              AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("DELIVERYMDATA");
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

        public DataTable GetDeliveryDetailData(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBADELIVERYDDATA x WHERE DOCNO = " + docNo + " ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("DELIVERYDDATA");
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

        public DataTable GetDeliveryDetailDataMultiple(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBADELIVERYDDATA x WHERE DOCNO IN (" + docNo + ") AND DISPATCHQTY > 0 ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("DELIVERYDDATA");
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
        //Get all Items With Codes
        public DataTable GetAllItemsWeight(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBADELIVERYDDATA x WHERE DOCNO IN (" + docNo + ") AND DISPATCHQTY > 0  and PROMWEIGHT > 0   ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("DELIVERYDDATA");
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


        public DataTable GetDeliveryLines(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"select  ITEMCODE,WHSCODE,ISNULL(PROMWEIGHT,0) as PROMWEIGHT from WBADLN1 where DOCNO IN ("+ docNo+")";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("DELIVERYROWS");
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


        public DataTable GetDeliveryBulkerSealsData(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM WBADLN2 x WHERE DOCNO = " + docNo + " ORDER BY x.IID_COL";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("DELIVERYDDATA");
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
        public DataTable GetSODetailData(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT DISTINCT SODOCENTRY FROM VW_WBADELIVERYDDATA x WHERE DOCNO = " + docNo + " ORDER BY x.SODOCENTRY";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("DELIVERYDDATA");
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

        public DataTable GetReturnDetailData(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBARETURNDDATA x WHERE DOCNO = " + docNo + " ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("DELIVERYDDATA");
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

        public DataTable GetDeliveryMasterDataByDocNum(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBADELIVERYMDATA x WHERE DOCNO = " + docNo + " ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("DELIVERYMDATA");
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

        public Int32 IsRecordAlreadyExists(DateTime tDate, string vehicleNo, string driverName,string form)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = "";
                if (form == "Delivery")
                    query = @"SELECT COUNT(*) FROM WBAODLN WHERE DOCDATE = ? AND UPPER(VEHICLENO) = ? AND STATUS <> 'Canceled' AND TO_VARCHAR(DOCNO) NOT IN 
                             (SELECT ISNLL(m.""U_AppDoc"",'') FROM ODLN m UNION SELECT ISNLL(m.""U_AppDoc"",'') FROM ORDR m)";
                else if (form == "Return")
                    query = @"SELECT COUNT(*) FROM WBAORDN WHERE DOCDATE = ? AND UPPER(VEHICLENO) = ? AND STATUS <> 'Canceled' AND TO_VARCHAR(DOCNO) NOT IN (SELECT ISNLL(m.""U_AppDoc"",'') FROM ORDN m)";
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

        public DataTable GetUnpostedData(string docType, string search, string searchBy)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = null;
                if (docType == "Delivery")
                    query = @"SELECT * FROM VW_WBADELIVERYMDATA x WHERE STATUS <> 'Canceled' AND SAPNO = 0  AND GROSSWEIGHT > 0 AND TAREWEIGHT > 0  
                              AND UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%') ORDER BY x.DOCNO";
                else if (docType == "Return")
                    query = @"SELECT * FROM VW_WBARETURNMDATA x WHERE SAPNO = 0 AND GROSSWEIGHT > 0 AND TAREWEIGHT > 0  
                              AND UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%') 
                              AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY x.DOCNO";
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

        public void UpdateReturnPostStatus(string docNo, string message)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"CALL USP_UPDATERETURNPOSTSTATUS(?,?)";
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

        public DataTable GetReturnDATAByDocNo(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBARETURNMDATA x WHERE DOCNO = " + docNo + " ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("RETURNDATA");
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

        public DataTable GetReturnData(string status, string search, string searchBy)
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
                string query = @"SELECT * FROM VW_WBARETURNDATA x WHERE " + filter + " UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%') 
                                 AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("RETURNDATA");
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

        public DataTable GetReturnData(string status, string search, string searchBy, string stroperator, DateTime DateFrom, DateTime DateTo)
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
                string query = @"SELECT TOP 1000 * FROM VW_WBARETURNMDATA x WHERE " + filter + " UPPER(" + searchBy + ") " + search + @"
                                 AND DOCDATE >= '" + DateFrom.ToString("yyyyMMdd") + "' AND DOCDATE <= '" + DateTo.ToString("yyyyMMdd") + @"' 
                                 AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("RETURNDATA");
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

        public DataTable GetOpenDeliveries(string CardCode,string search, string searchby,string stroperator)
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
                string query = @"SELECT * FROM VW_OPENDELIVERIES WHERE UPPER(" + searchby + ") " + search + " AND CARDCODE LIKE '%"+CardCode+ @"%' 
                                 AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY DOCDATE DESC,DOCNUM";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("DELDATA");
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

        public string InsertReturnsData(clsHeaderInfo objHeaderInfo)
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
                cmd.CommandText = @"CALL USP_INSERTRETURNM(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
                cmd.CommandType = System.Data.CommandType.Text;
                SqlParameter pDocNo = new SqlParameter("@DOCNO", SqlDbType.Int, 11);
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
                cmd.Parameters.Add(new SqlParameter("@LOGSUPP", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.LogisticSupplier;
                cmd.Parameters.Add(new SqlParameter("@LOADSUPP", SqlDbType.NVarChar, 50)).Value = objHeaderInfo.LoadSupplier;
                cmd.Parameters.Add(new SqlParameter("@PERTONLOG", SqlDbType.Decimal, 9)).Value = objHeaderInfo.PerTonLog;
                cmd.Parameters.Add(new SqlParameter("@TOTALLOG", SqlDbType.Decimal, 9)).Value = objHeaderInfo.TotalLog;
                cmd.Parameters.Add(new SqlParameter("@TAREWEIGHT", SqlDbType.Decimal, 9)).Value = objHeaderInfo.TareWeight;
                cmd.Parameters.Add(new SqlParameter("@GROSSWEIGHT", SqlDbType.Decimal, 9)).Value = objHeaderInfo.GrossWeight;
                cmd.Parameters.Add(new SqlParameter("@NETWEIGHT", SqlDbType.Decimal, 9)).Value = objHeaderInfo.NetWeight;
                cmd.Parameters.Add(new SqlParameter("@STDNETWEIGHT", SqlDbType.Decimal, 9)).Value = objHeaderInfo.StdNetWeight;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEARRDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.VehicleArrDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEARRTIME", SqlDbType.Time, 11)).Value = objHeaderInfo.VehicleArrTime;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEDISDATE", SqlDbType.Date, 8)).Value = objHeaderInfo.VehicleDisDate;
                cmd.Parameters.Add(new SqlParameter("@VEHICLEDISTIME", SqlDbType.Time, 11)).Value = objHeaderInfo.VehicleDisTime;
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
                    cmd.CommandText = @"CALL USP_INSERTRETURND(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
                    cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = objHeaderInfo.DocNo;

                    SqlParameter pDELNo = new SqlParameter("@DELNO", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pDELNo);
                    SqlParameter pDELDocEntry = new SqlParameter("@DELDOCENTRY", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pDELDocEntry);
                    SqlParameter pLineNum = new SqlParameter("@LINENUM", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pLineNum);
                    SqlParameter pItemCode = new SqlParameter("@ITEMCODE", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pItemCode);
                    SqlParameter pWhsCode = new SqlParameter("@WHSCODE", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pWhsCode);
                    SqlParameter pDELQty = new SqlParameter("@DELQTY", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pDELQty);
                    SqlParameter pDELBALQty = new SqlParameter("@DELBALQTY", SqlDbType.Decimal, 9);
                    cmd.Parameters.Add(pDELBALQty);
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
                    SqlParameter pSubArea = new SqlParameter("@SUBAREA", SqlDbType.NVarChar, 50);
                    cmd.Parameters.Add(pSubArea);
                    SqlParameter pId_Col = new SqlParameter("@IId_Col", SqlDbType.Int, 11);
                    cmd.Parameters.Add(pId_Col);
                    pId_Col.Direction = ParameterDirection.InputOutput;
                    foreach (clsDetailInfo objDetail in objHeaderInfo.LstDetailInfo)
                    {
                        pDELNo.Value = objDetail.PONo;
                        pDELDocEntry.Value = objDetail.PODocEntry;
                        pLineNum.Value = objDetail.LineNum;
                        pItemCode.Value = objDetail.ItemCode;
                        pWhsCode.Value = objDetail.WhsCode;
                        pDELQty.Value = objDetail.POQty;
                        pDELBALQty.Value = objDetail.POBalQty;
                        pGrossWeight.Value = objDetail.GrossWeightKgs;
                        pTareWeight.Value = objDetail.TareWeightKgs;
                        pNetWeight.Value = objDetail.NetWeightKgs;
                        pPostedWeight.Value = objDetail.PostedWeight;
                        pDensity.Value = objDetail.Density;
                        pBatchNo.Value = objDetail.BatchNo;
                        pSubArea.Value = objDetail.SubArea;
                        pId_Col.Value = objDetail.Id_Col;
                        cmd.ExecuteNonQuery();
                        deleteditems = deleteditems + Convert.ToString(cmd.Parameters["@IId_Col"].Value) + ",";
                    }
                    deleteditems = deleteditems + "0";
                    cmd.Parameters.Clear();
                    cmd.CommandText = "DELETE FROM WBARDN1 WHERE DOCNO = " + objHeaderInfo.DocNo + " AND IID_COL NOT IN (" + deleteditems + ")";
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

        public DataTable GetDeliveryDATAByDocNo(string docNo)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                string query = @"SELECT * FROM VW_WBADELIVERYMDATA x WHERE DOCNO = " + docNo + " ORDER BY x.DOCNO";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("DELIVERYDATA");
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

        public void UpdateDeliveryPostStatus(string docNo, string message,string SAPDocNum)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();
                cmd.CommandText = @"USP_UPDATEDELIVERYPOSTSTATUS";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@DOCNO", SqlDbType.Int, 11)).Value = docNo;
                cmd.Parameters.Add(new SqlParameter("@POSTSTATUS", SqlDbType.NVarChar, 500)).Value = message;
                cmd.Parameters.Add(new SqlParameter("@SAPDOCNUM", SqlDbType.Int, 11)).Value = SAPDocNum;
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

        public DataTable GetOpenSOS(string CardCode,string search, string searchBy,string stroperator)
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
                string query = @"SELECT TOP 1000 * FROM VW_OPENSOS WHERE UPPER(" + searchBy + ") "+ search + " AND CARDCODE LIKE '%"+CardCode+ @"%' 
                                 AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY DOCDATE DESC,DOCNUM DESC";
                SqlDataAdapter hada = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable("SODATA");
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

        public DataTable GetDeliveryData(string status, string search, string searchBy, string stroperator, DateTime DateFrom, DateTime DateTo)
        {
            try
            {
                string filter = "";
                string query = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();

                if (stroperator == "EqualTo")
                    search = " = UPPER('" + search + "')";
                else if (stroperator == "StartsWith")
                    search = " LIKE UPPER('" + search + "%')";
                else if (stroperator == "EndsWith")
                    search = " LIKE UPPER('%" + search + "')";
                else
                    search = " LIKE UPPER('%" + search + "%')";

                if (status == "All")
                    filter = "1 = 1 AND ";
                else if (status == "Posted")
                    filter = "SAPNO <> 0 AND ";
                else if (status == "Unposted")
                    filter = "SAPNO = 0 AND ";
                else if (status == "FirstWeight")
                    filter = "GROSSWEIGHT = 0 AND ";
                //query = @"SELECT TOP 1000 * FROM VW_WBADELIVERYMDATA x WHERE " + filter + " UPPER(" + searchBy + ") " + search + @"  
                //                AND DOCDATE >= '" + DateFrom.ToString("yyyyMMdd") + "' AND DOCDATE <= '" + DateTo.ToString("yyyyMMdd") + @"' 
                //                ORDER BY x.DOCNO DESC";                
                query = @"
SELECT TOP 1000 *
FROM (
    SELECT x.*,
           ROW_NUMBER() OVER (
               PARTITION BY LTRIM(RTRIM(x.DOCNO))
               ORDER BY x.DOCDATE DESC, x.VEHICLEARRDATE DESC, x.VEHICLEARRTIME DESC
           ) AS rn
    FROM VW_WBADELIVERYMDATA x
    WHERE " + filter + @" UPPER(" + searchBy + @") " + search + @"
      AND x.DOCDATE >= '" + DateFrom.ToString("yyyyMMdd") + @"'
      AND x.DOCDATE <= '" + DateTo.ToString("yyyyMMdd") + @"'
) d
WHERE d.rn = 1
ORDER BY d.DOCNO DESC;";

                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("DELIVERYDATA");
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
        
        public DataTable GetDeliveryData(string status, string search, string searchBy)
        {
            try
            {
                string filter = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();

                //if (stroperator == "EqualTo")
                //    search = " = UPPER('" + search + "')";
                //else if (stroperator == "StartsWith")
                //    search = " LIKE UPPER('" + search + "%')";
                //else if (stroperator == "EndsWith")
                //    search = " LIKE UPPER('%" + search + "')";
                //else
                //    search = " LIKE UPPER('%" + search + "%')";

                if (status == "All")
                    filter = "1 = 1 AND ";
                else if (status == "Posted")
                    filter = "SAPNO <> 0 AND STATUS <> 'Canceled' AND ";
                else if (status == "Unposted")
                    filter = "SAPNO = 0 AND STATUS <> 'Canceled' AND ";
                else if (status == "Canceled")
                    filter = "STATUS = 'Canceled' AND ";
                string query = @"SELECT TOP 1000 * FROM VW_WBADELIVERYDATA x WHERE " + filter + " UPPER(" + searchBy + ") LIKE UPPER('%" + search + @"%')  
                                 AND BPLID IN (" + UserAuthorization.UserBranches + @") ORDER BY x.DOCNO DESC";
                cmd.Connection = conn;
                cmd.CommandText = query;
                SqlDataAdapter hada = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable("DELIVERYDATA");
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
