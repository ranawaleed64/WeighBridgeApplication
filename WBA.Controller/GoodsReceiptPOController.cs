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
    public class GoodsReceiptPOController
    {
        private GoodsReceiptPODBHandler objGRPODBHandler;
        public GoodsReceiptPOController()
        {
            objGRPODBHandler = new GoodsReceiptPODBHandler();
        }
        public string InsertGRPOData(clsHeaderInfo objHeaderInfo)
        {
            try
            {
                return objGRPODBHandler.InsertGRPOData(objHeaderInfo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string InsertManualGRPOData(clsHeaderInfo objHeaderInfo)
        {
            try
            {
                return objGRPODBHandler.InsertManualGRPOData(objHeaderInfo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetOpenPOS(string cardcode,string search,string searchby,string strOperator)
        {
            try
            {
                return objGRPODBHandler.GetOpenPOS(cardcode,search, searchby, strOperator);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetVendorItemList(string DocNo, string search, string searchby, string strOperator)
        {
            try
            {
                return objGRPODBHandler.GetVendorItemList(DocNo, search, searchby, strOperator);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }    
        public DataTable GetGRPOData(string status)
        {
            try
            {
                return objGRPODBHandler.GetGRPOData(status);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetAllParameters()
        {
            try
            {
                return objGRPODBHandler.GetAllParameters();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetActiveParameters()
        {
            try
            {
                return objGRPODBHandler.GetActiveParameters();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetGRPOData(string status, string search, string searchBy)
        {
            try
            {
                return objGRPODBHandler.GetGRPOData(status,search, searchBy);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetGRPOData(string status, string search, string searchBy,string strOperator, DateTime DateFrom, DateTime DateTo)
        {
            try
            {
                return objGRPODBHandler.GetGRPOData(status, search, searchBy, strOperator, DateFrom, DateTo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetGRPOData_MultiplePOs(string status, string search, string searchBy, string strOperator, DateTime DateFrom, DateTime DateTo)
        {
            try
            {
                return objGRPODBHandler.GetGRPOData_MultiplePOs(status, search, searchBy, strOperator, DateFrom, DateTo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetManualGRPOData(string status, string search, string searchBy, string strOperator, DateTime DateFrom, DateTime DateTo)
        {
            try
            {
                return objGRPODBHandler.GetManualGRPOData(status, search, searchBy, strOperator, DateFrom, DateTo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetGRPOMasterData(string form,string status, string search, string searchBy)
        {
            try
            {
                return objGRPODBHandler.GetGRPOMasterData(form,status, search, searchBy);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetGoodsReturnMasterData(string status, string search, string searchBy)
        {
            try
            {
                return objGRPODBHandler.GetGoodsReturnMasterData(status, search, searchBy);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetOpenGRPOS(string CardCode,string search, string searchby,string strOperator)
        {
            try
            {
                return objGRPODBHandler.GetOpenGRPOS(CardCode,search, searchby, strOperator);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsertParamSetupData(string ParamCode, string ParamName)
        {
            try
            {
                objGRPODBHandler.InsertParamSetupData(ParamCode, ParamName);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public clsParameterMasterM GetQualityData(string DocNum)
        {
            try
            {
                return objGRPODBHandler.GetQualityData(DocNum);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public clsHeaderInfo GetQualityDataResult(string DocNum)
        {
            try
            {
                return objGRPODBHandler.GetQualityDataResult(DocNum);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetQualityResults(string DocNum)
        {
            try
            {
                return objGRPODBHandler.GetQualityResults(DocNum);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetGRPODATAByDocNo(string DocNo)
        {
            try
            {
                return objGRPODBHandler.GetGRPODATAByDocNo(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetManualGRPODATAByDocNo(string DocNo)
        {
            try
            {
                return objGRPODBHandler.GetManualGRPODATAByDocNo(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetGRPOMasterDataByDocNum(string DocNo)
        {
            try
            {
                return objGRPODBHandler.GetGRPOMasterDataByDocNum(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetGoodsReturnMasterDataByDocNum(string DocNo)
        {
            try
            {
                return objGRPODBHandler.GetGoodsReturnMasterDataByDocNum(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void UpdateGRPOPostStatus(string DocNo, string Message,string SAPDocNum,string PONo)
        {
            try
            {
                objGRPODBHandler.UpdateGRPOPostStatus(DocNo,Message, SAPDocNum, PONo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void UpdateGRPOPostStatus(string DocNo, string Message, string SAPDocNum)
        {
            try
            {
                objGRPODBHandler.UpdateGRPOPostStatus(DocNo, Message, SAPDocNum);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetQualityResults(string PONO, string GRPONO)
        {
            try
            {
                return objGRPODBHandler.GetQualityResults(PONO, GRPONO);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetBusinessPartnerData(string vCardType, string Search, string searchBy)
        {
            try
            {
                return objGRPODBHandler.GetBusinessPartnerData(vCardType, Search, searchBy);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetItems(string vItemCode, string Search, string searchBy)
        {
            try
            {
                return objGRPODBHandler.GetItems(vItemCode, Search, searchBy);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable GetGoodsReturnData(string status, string search, string searchBy, string strOperator, DateTime DateFrom, DateTime DateTo)
        {
            try
            {
                return objGRPODBHandler.GetGoodsReturnData(status, search, searchBy, strOperator, DateFrom, DateTo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string InsertGoodsReturnData(clsHeaderInfo objHeaderInfo)
        {
            try
            {
                return objGRPODBHandler.InsertGoodsReturnData(objHeaderInfo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteParameter(string ParamCode)
        {
            try
            {
                objGRPODBHandler.DeleteParameter(ParamCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetGoodsReturnData(string status)
        {
            try
            {
                return objGRPODBHandler.GetGoodsReturnData(status);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetGoodsReturnDATAByDocNo(string DocNo)
        {
            try
            {
                return objGRPODBHandler.GetGoodsReturnDATAByDocNo(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateGoodsReturnPostStatus(string DocNo, string Message)
        {
            try
            {
                objGRPODBHandler.UpdateGoodsReturnPostStatus(DocNo, Message);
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
                return objGRPODBHandler.GetUnPostedData(DocType, search, searchBy);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetUnpostedData(string DocType, string search, string searchBy,DateTime DateFrom,DateTime DateTo,string VendorName,string PONO,string ItemCode,string Barge)
        {
            try
            {
                return objGRPODBHandler.GetUnPostedData(DocType, search, searchBy, DateFrom, DateTo, VendorName,PONO,ItemCode, Barge);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public clsParameterMasterM GetParameterMasterData(string ItemCode)
        {
            try
            {
                return objGRPODBHandler.GetParameterMasterData(ItemCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public Int32 IsRecordAlreadyExists(DateTime tDate, string VehicleNo, string DriverName,string form)
        {
            try
            {
                return objGRPODBHandler.IsRecordAlreadyExists(tDate, VehicleNo, DriverName,form);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }        

        public DataTable GetGRPODetailtData(string DocNo)
        {
            try
            {
                return objGRPODBHandler.GetGRPODetailtData(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetGoodsReturnDetailtData(string DocNo)
        {
            try
            {
                return objGRPODBHandler.GetGoodsReturnDetailtData(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsertParamMasterData(clsParameterMasterM objParameterMasterM)
        {
            try
            {
                objGRPODBHandler.InsertParamMasterData(objParameterMasterM);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteGRPOData(string DocNum)
        {
            try
            {
                objGRPODBHandler.DeleteGRPOData(DocNum);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteGRPOTempData(DataTable dtDeleteTempVendData)
        {
            try
            {
                objGRPODBHandler.DeleteGRPOTempData(dtDeleteTempVendData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string GetUomCode(string PONO, string POLineNum, string ItemCode)
        {
            try
            {
                return objGRPODBHandler.GetUomCode(PONO, POLineNum, ItemCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public string GetDeductionBasedOn(string PONO)
        {
            try
            {
                return objGRPODBHandler.GetDeductionBasedOn(PONO);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateWarehouse(string DocNo, string WhsCode)
        {
            try
            {
                objGRPODBHandler.UpdateWarehouse(DocNo, WhsCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsertQualityResults(clsHeaderInfo objHeaderInfo)
        {
            try
            {
                objGRPODBHandler.InsertQualityResults(objHeaderInfo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string GetGRPOUomCode(string GRPONO, string GRPOLineNum, string ItemCode)
        {
            try
            {
                return objGRPODBHandler.GetGRPOUomCode(GRPONO, GRPOLineNum, ItemCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public clsUomCodes GetUomDetail(string PONO, string POLineNum, string ItemCode)
        {
            try
            {
                return objGRPODBHandler.GetUomDetail(PONO, POLineNum, ItemCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public clsUomCodes GetGRPOUomDetail(string GRPONO, string GRPOLineNum, string ItemCode)
        {
            try
            {
                return objGRPODBHandler.GetGRPOUomDetail(GRPONO, GRPOLineNum, ItemCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteParamMasterData(string ItemCode)
        {
            try
            {
                objGRPODBHandler.DeleteParamMasterData(ItemCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsertQualityData(clsParameterMasterM objParameterMasterM)
        {
            try
            {
                objGRPODBHandler.InsertQualityData(objParameterMasterM);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateQualityStatus(string DocNo, string Status)
        {
            try
            {
                objGRPODBHandler.UpdateQualityStatus(DocNo, Status);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string GetQualityStatus(string DocNo)
        {
            try
            {
                return objGRPODBHandler.GetQualityStatus(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        

        public decimal[] getParameterResults(clsPM objPM)
        {
            try
            {
                return objGRPODBHandler.getParameterResults(objPM);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public decimal[] getParameterResults(string DocNo,string ItemCode,decimal GrossWeight,decimal TareWeight, DataTable QCResults,DataTable AllParameters)
        {
            try
            {
                return objGRPODBHandler.getParameterResults(DocNo, ItemCode, GrossWeight, TareWeight, QCResults, AllParameters);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public string GetQCRequiredStatus()
        {
            try
            {
                return objGRPODBHandler.GetQCRequiredStatus();
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public string GetQCDocEntry(string DocNO)
        {
            try
            {
                return objGRPODBHandler.GetQCDocEntry(DocNO);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public clsVehicleDetail GetVehicleDetail(string PONO)
        {
            try
            {
                return objGRPODBHandler.GetVehicleDetail(PONO);
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateQualityDeduction(string DocNo,Decimal Deduction)
        {
            try
            {
                objGRPODBHandler.UpdateQualityDeduction(DocNo, Deduction);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string GetItemQCStatus(string ItemCode)
        {
            try
            {
                return objGRPODBHandler.GetItemQCStatus(ItemCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetPODetail(string PODocEntry, string LineNum)
        {
            try
            {
                return objGRPODBHandler.GetPODetail(PODocEntry,LineNum);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetPODetailByVendorItem(string VendorCode, string ItemCode,string DocNo)
        {
            try
            {
                return objGRPODBHandler.GetPODetailByVendorItem(VendorCode, ItemCode, DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public void UpdateGRPOSONO(DataTable dtGRPOCon)
        {
            try
            {
                objGRPODBHandler.UpdateGRPOSONO(dtGRPOCon);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public decimal GetPOBalance(string pODocEntry, string lineNum)
        {
            try
            {
                return objGRPODBHandler.GetPOBalance(pODocEntry, lineNum);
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
                objGRPODBHandler.UpdateReportFlag(DocNo, Flg);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetPODetailByDocNo(string DocNo)
        {
            try
            {
               return  objGRPODBHandler.GetPODetailByDocNo(DocNo);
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
                return objGRPODBHandler.LockUnLockRecord(DocNum, LckStat);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public clsParameterMasterD getPMResults(string DocNumber, string ItemCode)
        //{
        //    try
        //    {
        //        return objGRPODBHandler.getPMResults(DocNumber, ItemCode);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}
    }
}
