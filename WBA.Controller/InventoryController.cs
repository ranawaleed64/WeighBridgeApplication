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
    public class InventoryController
    {
        private InventoryDBHandler objInvDBHandler;
        public InventoryController()
        {
            try
            {
                objInvDBHandler = new InventoryDBHandler();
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
                return objInvDBHandler.GetWarehousesData(search, searchby, BPLId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetItemsData(string Search, string searchBy,string FormName = "")
        {
            try
            {
                return objInvDBHandler.GetItemsData(Search, searchBy, FormName);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetGoodsReceiptData(string Status, string Search, string searchBy)
        {
            try
            {
                return objInvDBHandler.GetGoodsReceiptData(Status, Search, searchBy);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetGoodsIssueData(string Status, string Search, string searchBy)
        {
            try
            {
                return objInvDBHandler.GetGoodsIssueData(Status, Search, searchBy);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetGoodsTransferData(string Status, string Search, string searchBy)
        {
            try
            {
                return objInvDBHandler.GetGoodsTransferData(Status, Search, searchBy);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string InsertGoodsReceiptData(clsHeaderInfo objHeaderInfo)
        {
            try
            {
                return objInvDBHandler.InsertGoodsReceiptData(objHeaderInfo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        

        public string InsertGoodsIssueData(clsHeaderInfo objHeaderInfo)
        {
            try
            {
                return objInvDBHandler.InsertGoodsIssueData(objHeaderInfo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string InsertGoodsTransferData(clsHeaderInfo objHeaderInfo)
        {
            try
            {
                return objInvDBHandler.InsertGoodsTransferData(objHeaderInfo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetGoodsReceipDetailtData(string DocNo)
        {
            try
            {
                return objInvDBHandler.GetGoodsReceipDetailtData(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetGoodsIssueDetailData(string DocNo)
        {
            try
            {
                return objInvDBHandler.GetGoodsIssueDetailtData(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetGoodsTransferDetailData(string DocNo)
        {
            try
            {
                return objInvDBHandler.GetGoodsTransferDetailtData(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateGoodsReceiptPostStatus(string DocNo, string message)
        {
            try
            {
                objInvDBHandler.UpdateGoodsReceiptPostStatus(DocNo, message);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateGoodsIssuePostStatus(string DocNo, string message)
        {
            try
            {
                objInvDBHandler.UpdateGoodsIssuePostStatus(DocNo, message);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateGoodsTransferPostStatus(string DocNo, string message)
        {
            try
            {
                objInvDBHandler.UpdateGoodsTransferPostStatus(DocNo, message);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetGoodsReceiptDATAByDocNo(string DocNo)
        {
            try
            {
                return objInvDBHandler.GetGoodsReceiptDATAByDocNo(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetGoodsIssueDATAByDocNo(string DocNo)
        {
            try
            {
                return objInvDBHandler.GetGoodsIssueDATAByDocNo(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetUnpostedDetailData(string strForm, string docno)
        {
            try
            {
                return objInvDBHandler.GetUnpostedDetailData(strForm, docno);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetGoodsTransferDATAByDocNo(string DocNo)
        {
            try
            {
                return objInvDBHandler.GetGoodsTransferDATAByDocNo(DocNo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int IsRecordAlreadyExists(DateTime tDate, string VehicleNo, string DriverName,string form)
        {
            try
            {
                return objInvDBHandler.IsRecordAlreadyExists(tDate, VehicleNo, DriverName,form);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetUnpostedData(string strForm, string search, string searchBy)
        {
            try
            {
                return objInvDBHandler.GetUnpostedData(strForm, search, searchBy);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public decimal GetItemPrice(string ItemCode, string WhsCode)
        {
            try
            {
                return objInvDBHandler.GetItemPrice(ItemCode, WhsCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
