using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WBA
{
    public class Inventory_MODELS
    {
       

        //public string DocCurrency { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime TaxDate { get; set; }
        //public string DocObjectCode { get; set; }
        public string Comments { get; set; }
        public string JournalMemo { get; set; }
        public string U_AgainstReq { get; set; }
        public List<DocumentlineGI> DocumentLines { get; set; }

        //public ERR Error { get; set; }
    }

    public class DocumentlineGI
    {
        public string ItemCode { get; set; }
        public string WarehouseCode { get; set; }
        //public string UoMCode { get; set; }
        public double? Quantity { get; set; }
        public string  U_EmpID { get; set; }
        public string CostingCode { get; set; }
        public int? UoMEntry { get; set; }
        //public string VatGroup { get; set; }
        public string AccountCode { get; set; }
    }
}
