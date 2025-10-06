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
    public class GeneralController
    {
        private GeneralDBHandler objGDBHandler;
        public GeneralController()
        {
            try
            {
                objGDBHandler = new GeneralDBHandler();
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
                return objGDBHandler.GetBPData(BPType,search,searchBy);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public decimal GetTolerance(string ItemGroup)
        {
            try
            {
                return objGDBHandler.GetTolerance(ItemGroup);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetDriverData(string BPType)
        {
            try
            {
                return objGDBHandler.GetDriverData(BPType);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable GetVehicleNoData(string BPType)
        {
            try
            {
                return objGDBHandler.GetVehicleNOData(BPType);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable GetYardsDetail()
        {
            try
            {
                return objGDBHandler.GetYardsDetail();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetBargeVesselDetail()
        {
            try
            {
                return objGDBHandler.GetBargeVesselDetail();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetTransporterDetail()
        {
            try
            {
                return objGDBHandler.GetTransporterDetail();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetDestinationDetail()
        {
            try
            {
                return objGDBHandler.GetDestinationDetail();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetBargeTransporterFromLastDoc(string DocType,string DocNo,string PONO,string CardCode,string ItemCode)
        {
            try
            {
                return objGDBHandler.GetBargeTransporterFromLastDoc(DocType,DocNo, PONO, CardCode,ItemCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetPOSFromLastDoc(string DocNo, string CardCode, string ItemCode)
        {
            try
            {
                return objGDBHandler.GetPOSFromLastDoc(DocNo, CardCode, ItemCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetPackerDetail()
        {
            try
            {
                return objGDBHandler.GetPackerDetail();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetDocumentChangeLogDetail(string vDocType, string vDocNum, string vInstance1, string vInstance2)
        {
            try
            {
                return objGDBHandler.GetDocumentChangeLogDetail(vDocType, vDocNum, vInstance1, vInstance2);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable GetDocumentChangeLogRowDetail(string vDocType, string vDocNum, string vInstance1, string vInstance2)
        {
            try
            {
                return objGDBHandler.GetDocumentChangeLogRowDetail(vDocType, vDocNum, vInstance1, vInstance2);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable GetDocumentChangeLogRowDetailAddDed(string vDocType, string vDocNum, string vInstance1, string vInstance2)
        {
            try
            {
                return objGDBHandler.GetDocumentChangeLogRowDetailAddDed(vDocType, vDocNum, vInstance1, vInstance2);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void InsertToleranceData(string Id, string ProductName, decimal TRate, string Remarks)
        {
            try
            {
                objGDBHandler.InsertToleranceData(Id, ProductName, TRate, Remarks);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void InsertYardTypeData(string Id, string Code, string Name, string Remarks)
        {
            try
            {
                objGDBHandler.InsertYardTypeData(Id, Code, Name, Remarks);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void InsertTransportTypeData(string Id, string Code, string Name,decimal WeightFrom,decimal WeightTo, string Remarks,string Status)
        {
            try
            {
                objGDBHandler.InsertTransportTypeData(Id, Code, Name, WeightFrom, WeightTo, Remarks,Status);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void InsertPackerData(string Id, string Code, string Name, string Remarks)
        {
            try
            {
                objGDBHandler.InsertPackerData(Id, Code, Name, Remarks);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void InsertDestinationData(string Id, string Code, string Name, string Remarks)
        {
            try
            {
                objGDBHandler.InsertDestinationData(Id, Code, Name, Remarks);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable GetDriverDetailByVehicleNo(string FormType,string VehicleNo)
        {
            try
            {
                return objGDBHandler.GetDriverDetailByVehicleNo(FormType, VehicleNo);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void CreateDatabaseObjects()
        {
            try
            {
               objGDBHandler.CreateDatabaseObjects();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        
        public string GetInventoryUOM(string ItemCode)
        {
            try
            {
                return objGDBHandler.GetInventoryUOM(ItemCode);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public clsLabResults GetLabResults(string itemCode, DateTime DocDate)
        {
            try
            {
                return objGDBHandler.GetLabResults(itemCode,DocDate);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable GetAllBranches()
        {
            try
            {
                return objGDBHandler.GetAllBranches();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable GetUserBranches()
        {
            try
            {
                return objGDBHandler.GetUserBranches();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable GetDocumentChangeLog(string DocType,string DocNum)
        {
            try
            {
                return objGDBHandler.GetDocumentChangeLog(DocType, DocNum);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public List<string> GetLayoutNames(string FormName)
        {
            try
            {
                return objGDBHandler.GetLayoutNames(FormName);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void DeleteYardType(string Id)
        {
            try
            {
                objGDBHandler.DeleteYardType(Id);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void DeleteTolerance(string Id)
        {
            try
            {
                objGDBHandler.DeleteTolerance(Id);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void DeleteTransportType(string Id)
        {
            try
            {
                objGDBHandler.DeleteTransportType(Id);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void DeletePacker(string Id)
        {
            try
            {
                objGDBHandler.DeletePacker(Id);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void DeleteDestination(string Id)
        {
            try
            {
                objGDBHandler.DeleteDestination(Id);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public string GetDefaultLayout(string DocType, string CardCode, string ItemCode)
        {
            try
            {
                return objGDBHandler.GetDefaultLayout(DocType, CardCode, ItemCode);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable GeAlltShifts()
        {
            try
            {
                return objGDBHandler.GeAlltShifts();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable GetAllYardType()
        {
            try
            {
                return objGDBHandler.GetAllYardType();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetAllTolerance()
        {
            try
            {
                return objGDBHandler.GetAllTolerance();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetAllPacker()
        {
            try
            {
                return objGDBHandler.GetAllPacker();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetAllDestination()
        {
            try
            {
                return objGDBHandler.GetAllDestination();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetAllTransportType()
        {
            try
            {
                return objGDBHandler.GetAllTransportType();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
