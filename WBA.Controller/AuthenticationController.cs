using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WBS.DAL;

namespace WBA.Controller
{
    public class AuthenticationController
    {
        private AuthenticationDBHandler objAuthDBHandler;
        public AuthenticationController()
        {
            objAuthDBHandler = new AuthenticationDBHandler();
        }

        public int IsAuthenticated(string UserCode, string Password)
        {
            try
            {
                return objAuthDBHandler.IsAuthenticated(UserCode,Password);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string IsSuperUser(string UserCode)
        {
            try
            {
                return objAuthDBHandler.IsSuperUser(UserCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public string GetUserBranches(string UserCode)
        {
            try
            {
                return objAuthDBHandler.GetUserBranches(UserCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void UpdateLicenseKey(string sLicKey)
        {
            try
            {
                objAuthDBHandler.UpdateLicenseKey(sLicKey);
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
        }

        public string GetUserStation(string UserCode)
        {
            try
            {
                return objAuthDBHandler.GetUserStation(UserCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void GetSAPDetail(string station)
        {
            try
            {
                objAuthDBHandler.GetSAPDetail(station);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsertNewUserinLog(string UserName)
        {
            try
            {
                objAuthDBHandler.InsertNewUserinLog(UserName);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public int CheckActiveLicenseCount()
        {
            try
            {
                return objAuthDBHandler.CheckActiveLicenseCount();

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public string getAppProductKey(string vAppCode)
        {
            try
            {
                return objAuthDBHandler.getAppProductKey(vAppCode);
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
                return objAuthDBHandler.getHanaLicenseKey();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void UpdateLoginStatus(string userCode, int logStatus)
        {
            try
            {
                //objAuthDBHandler.UpdateLoginStatus(userCode, logStatus);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void UnlockAllLockedRecords(string userCode)
        {
            try
            {
                objAuthDBHandler.UnlockAllLockedRecords(userCode);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public List<string> GetAllStation()
        {
            try
            {
                return objAuthDBHandler.GetAllStation();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public string GetAuthenticationType(string FormName)
        {
            try
            {
                return objAuthDBHandler.GetAuthenticationType(FormName);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void UpdateComapnyDB(string Company)
        {
            try
            {
                objAuthDBHandler.UpdateComapnyDB(Company);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
