using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WBA.BEntities
{
   public static class UserAuthorization
    {
        public static string AddUser = "SAP";
        public static int UserCode;
        public static string SuperUser;
        public static string IsSupervisor;
        public static string Station;
        public static string CultureName;
        public static string Password;
        public static string AuthRole;
        public static string CommPort1;
        public static string CommPort2;
        public static int Length;
        public static string StartChar;
        public static int BaudRate;
        public static int DataBits;
        public static string Parity;
        public static int StopBits;
        public static string AppServer = "192.168.100.11:30015"; // Set/Get from App.Config
        public static string AppDbUserName = "SYSTEM"; // Set/Get from App.Config
        public static string AppDbPassword = "Lanaz@123"; // Set/Get from App.Config
        public static string AppCompanyDB = "TEST"; // Set/Get from App.Config
        public static string Server = "192.168.100.11:30015";
        public static string SLDServer = "192.168.100.11:40000";
        public static string LicenseServer = "192.168.100.11:40000";
        public static string IP = "192.168.100.11";
        public static string DbUserName = "SYSTEM";
        public static string DbPassword = "Lanaz@123";
        public static string CompanyDB = "TEST";
        public static string SAPUserName = "manager";
        public static string SAPPassword = "bl@786";
        public static string ReportPath = @"\\192.168.4.10\b1_shf\Attachments\";
        public static string AppMode = "Single Item";
        public static string PostMethod = "ServiceLayer";
        public static string QCRequired = "";
        public static string SOTargetDocument = "";
        public static string ChangeQC = "";
        public static int GRPOSeries = 11;
        public static int GoodsReturnSeries = 96;
        public static int DeliverySeries = 73;
        public static int ReturnSeries = 74;
        public static int GoodsReceiptSeries = 78;
        public static int GoodsIssueSeries = 79;
        public static int GoodsTransferSeries = 81;
        public static DateTime lStartDate;
        public static DateTime lEndDate;
        public static int vLicAllowed=0;
        public static string vProductKey = "";
        public static string DecPrdKey = "";
        public static string licDBName = "";
        public static string HanaLicKey = "";
        public static string UserBranches = "";
        public static string BuildNo = "";


    }
}
