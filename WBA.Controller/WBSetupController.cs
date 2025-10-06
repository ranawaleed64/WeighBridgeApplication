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
    public class WBSetupController
    {
        private WBSetupDBHandler ObjWBDBH = new WBSetupDBHandler();

        public void InsertWBSetup(clsWBSetupDO clsWBObj)
        {
            try
            {
                ObjWBDBH.InsertWBSetup(clsWBObj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable checkWBID(string WBLID)
        {
            try
            {
                return ObjWBDBH.checkWBLocID(WBLID);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable GetWBAUserList()
        {
            try
            {
                return ObjWBDBH.GetWBAUserList();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable GetWBAAllUserList()
        {
            try
            {
                return ObjWBDBH.GetWBAAllUserList();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable GetWBAFormsForPrintLayout()
        {
            try
            {
                return ObjWBDBH.GetWBAFormsForPrintLayout();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable GetWBALayoutForPrintLayout(string FormName)
        {
            try
            {
                return ObjWBDBH.GetWBALayoutForPrintLayout(FormName);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public DataTable GetReportNames()
        {
            try
            {
                return ObjWBDBH.GetReportNames();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void UpdateUserRight(string User_Code, List<clsRights> lst)
        {
            try
            {
                 ObjWBDBH.UpdateUserRight(User_Code,lst);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void UpdateUserLayoutSetting(string AddUser,string User_Code, List<clsUserLayoutSetting> lst)
        {
            try
            {
                ObjWBDBH.UpdateUserLayoutSetting(AddUser,User_Code, lst);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable GetWBARights(string User_Code,string ModuleName,string Category,string FormName)
        {
            try
            {
                return ObjWBDBH.GetWBARights(User_Code, ModuleName, Category, FormName);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void DeleteReport(string ReportName)
        {
            try
            {
                ObjWBDBH.DeleteReport(ReportName);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable GetSAPDetail()
        {
            try
            {
                return ObjWBDBH.GetSAPDetail();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void InsertSAPDetail()
        {
            try
            {
                ObjWBDBH.InsertSAPDetail();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void InsertReportName(string ReportName)
        {
            try
            {
                ObjWBDBH.InsertReportName(ReportName);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable GetWBAUserLayoutSetting(string UserCode)
        {
            try
            {
                return ObjWBDBH.GetWBAUserLayoutSetting(UserCode);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
