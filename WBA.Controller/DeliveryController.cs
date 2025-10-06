using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WBA.BEntities;
using WBS.DAL;

namespace WBA.Controller
{
    public class DeliveryController
    {
        private DeliveryDBHandler objDeliveryDBHandler;
        public DeliveryController()
        {
            try
            {
                objDeliveryDBHandler = new DeliveryDBHandler();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetALLRegions()
        {
            try
            {
                return objDeliveryDBHandler.getRegionData();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetHeader(string HeaderEn = "", string FromDate = "" , string ToDate = "",string valid = "")
        {
            try
            {
                return objDeliveryDBHandler.getHeader(HeaderEn, FromDate , ToDate,valid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetHeader(int oDocNum)
        {
            try
            {
                return objDeliveryDBHandler.GetRegion(oDocNum);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetItems(int oDocNum)
        {
            try
            {
                return objDeliveryDBHandler.GetItems(oDocNum);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GETBP(int oDocNum)
        {
            try
            {
                return objDeliveryDBHandler.GETBP(oDocNum);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Promotion(string oItemCode, string oQty, string Region, string CardCode, string dt)
        {
            try
            {
                return objDeliveryDBHandler.PromotionItem(oItemCode, oQty, Region, CardCode, dt);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetAllItems()
        {
            try
            {
                return objDeliveryDBHandler.getItemsData();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetPromotion(string SQL)
        {
            try
            {
                return objDeliveryDBHandler.Promotion(SQL);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetBP()
        {
            try
            {
                return objDeliveryDBHandler.GetBusinessPartner();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetDeliveryDATAByDocNo(string DocNo)
        {
            try
            {
                return objDeliveryDBHandler.GetDeliveryDATAByDocNo(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetSOItemsData(string search, string searchBy, string CardCode)
        {
            try
            {
                return objDeliveryDBHandler.GetSOItemsData(search, searchBy, CardCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public string InsertDeliveryData(clsHeaderInfo clsHeaderInfo)
        {
            try
            {
                return objDeliveryDBHandler.InsertDeliveryData(clsHeaderInfo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public string InsertPromotion(clsPromotionHeaderInfo clsHeaderInfo, string HearderId = "")
        {
            try
            {
                if (string.IsNullOrEmpty(HearderId))
                {

                    return objDeliveryDBHandler.InsertPromotionData(clsHeaderInfo);
                }
                else
                {

                    return objDeliveryDBHandler.UpdatePromotionData(clsHeaderInfo, Convert.ToInt32(HearderId));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable GetDeliveryData(string status, string search, string searchBy, string strOperator, DateTime DateFrom, DateTime DateTo)
        {
            try
            {
                return objDeliveryDBHandler.GetDeliveryData(status, search, searchBy, strOperator, DateFrom, DateTo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetReturnData(string status, string search, string searchBy, string strOperator, DateTime DateFrom, DateTime DateTo)
        {
            try
            {
                return objDeliveryDBHandler.GetReturnData(status, search, searchBy, strOperator, DateFrom, DateTo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetDeliveryData(string status, string search, string searchBy)
        {
            try
            {
                return objDeliveryDBHandler.GetDeliveryData(status, search, searchBy);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateDeliveryPostStatus(string DocNo, string Message, string SAPDocNum)
        {
            try
            {
                objDeliveryDBHandler.UpdateDeliveryPostStatus(DocNo, Message, SAPDocNum);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetOpenDeliveries(string CardCode, string search, string searchby, string strOperator)
        {
            try
            {
                return objDeliveryDBHandler.GetOpenDeliveries(CardCode, search, searchby, strOperator);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetOpenSOS(string CardCode, string search, string searchby, string stroperator)
        {
            try
            {
                return objDeliveryDBHandler.GetOpenSOS(CardCode, search, searchby, stroperator);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string InsertReturnsData(clsHeaderInfo clsHeaderInfo)
        {
            try
            {
                return objDeliveryDBHandler.InsertReturnsData(clsHeaderInfo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetReturnData(string status, string search, string searchBy)
        {
            try
            {
                return objDeliveryDBHandler.GetReturnData(status, search, searchBy);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable GetReturnDATAByDocNo(string DocNo)
        {
            try
            {
                return objDeliveryDBHandler.GetReturnDATAByDocNo(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateReturnPostStatus(string DocNo, string Message)
        {
            try
            {
                objDeliveryDBHandler.UpdateReturnPostStatus(DocNo, Message);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetUnpostedData(string DocType, string search, string searchBy)
        {
            try
            {
                return objDeliveryDBHandler.GetUnpostedData(DocType, search, searchBy);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public Int32 IsRecordAlreadyExists(DateTime tDate, string VehicleNo, string DriverName, string form)
        {
            try
            {
                return objDeliveryDBHandler.IsRecordAlreadyExists(tDate, VehicleNo, DriverName, form);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetDeliveryDetailData(string DocNo)
        {
            try
            {
                return objDeliveryDBHandler.GetDeliveryDetailData(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetDeliveryDetailDataMultiple(string DocNo)
        {
            try
            {
                return objDeliveryDBHandler.GetDeliveryDetailDataMultiple(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }//
        public DataTable GetWeight(string DocNo)
        {
            try
            {
                return objDeliveryDBHandler.GetAllItemsWeight(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetDetailIssue(string DocNo)
        {
            try
            {
                return objDeliveryDBHandler.GetDeliveryLines(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetDeliveryBulkerSealsData(string DocNo)
        {
            try
            {
                return objDeliveryDBHandler.GetDeliveryBulkerSealsData(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetSODetailData(string DocNo)
        {
            try
            {
                return objDeliveryDBHandler.GetSODetailData(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetReturnDetailData(string DocNo)
        {
            try
            {
                return objDeliveryDBHandler.GetReturnDetailData(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetDeliveryMasterDataByDocNum(string DocNo)
        {
            try
            {
                return objDeliveryDBHandler.GetDeliveryMasterDataByDocNum(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetDeliveryMasterData(string form, string Status, string Search, string searchBy)
        {
            try
            {
                return objDeliveryDBHandler.GetDeliveryMasterData(form, Status, Search, searchBy);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetReturnsDetailData(string DocNo)
        {
            try
            {
                return objDeliveryDBHandler.GetReturnsDetailData(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetReturnsMasterDataByDocNum(string DocNo)
        {
            try
            {
                return objDeliveryDBHandler.GetReturnsMasterDataByDocNum(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteDeliveryData(string DocNum)
        {
            try
            {
                objDeliveryDBHandler.DeleteDeliveryData(DocNum);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string GetUomCode(string SONO, string SOLineNum, string ItemCode)
        {
            try
            {
                return objDeliveryDBHandler.GetUomCode(SONO, SOLineNum, ItemCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public string GetDeliveryUomCode(string DELNO, string DELLineNum, string ItemCode)
        {
            try
            {
                return objDeliveryDBHandler.GetDeliveryUomCode(DELNO, DELLineNum, ItemCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public clsUomCodes GetUomDetail(string SONO, string SOLineNum, string ItemCode)
        {
            try
            {
                return objDeliveryDBHandler.GetUomDetail(SONO, SOLineNum, ItemCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public clsUomCodes GetDeliveryUomDetail(string DELNO, string DELLineNum, string ItemCode)
        {
            try
            {
                return objDeliveryDBHandler.GetDeliveryUomDetail(DELNO, DELLineNum, ItemCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetOpenSOSByDocEntries(string sodocentries)
        {
            try
            {
                return objDeliveryDBHandler.GetOpenSOSByDocEntries(sodocentries);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetSOItemDetail(string SODocEntry, string LineNum)
        {
            try
            {
                return objDeliveryDBHandler.GetSOItemDetail(SODocEntry, LineNum);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetOpenSOS(string CardCode, string ItemCode)
        {
            try
            {
                return objDeliveryDBHandler.GetOpenSOS(CardCode, ItemCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public decimal GetFirstWeightOfPrevoiuseDocument()
        {
            try
            {
                return objDeliveryDBHandler.GetFirstWeightOfPrevoiuseDocument();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public decimal GetSecondWeightOfPrevoiuseDocument(string DocNo)
        {
            try
            {
                return objDeliveryDBHandler.GetSecondWeightOfPrevoiuseDocument(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateReportFlag(string DocNo, string Flg)
        {
            try
            {
                objDeliveryDBHandler.UpdateReportFlag(DocNo, Flg);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string LockUnLockRecord(string DocNum, string LckStat)
        {
            try
            {
                return objDeliveryDBHandler.LockUnLockRecord(DocNum, LckStat);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
