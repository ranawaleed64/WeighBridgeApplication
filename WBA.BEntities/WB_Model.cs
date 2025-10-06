using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WBA.BEntities
{
    public class clsPromotionHeaderInfo
    {
        public int DocNo { get; set; }              // input or 0 (auto-generated)
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Remarks { get; set; }//PromotionType
        public string PromotionType { get; set; }
        public string AddUser { get; set; }

        public List<clsRegionInfo> LstRegions { get; set; } = new List<clsRegionInfo>();
        public List<clsItemInfo> LstItems { get; set; } = new List<clsItemInfo>();
        public List<clsCustomerInfo> LstCustomers { get; set; } = new List<clsCustomerInfo>();
    }

    public class clsRegionInfo { public string RId; public decimal AllowQty; public string RName; public bool IsPromo; public int RowId; }
    public class clsItemInfo { public string ItemCode; public string ItemName; public decimal AllowQty; public decimal MinQty; public bool IsTaxable; public decimal RangeItm; public int RowId; }
    public class clsCustomerInfo { public string CardCode; public string CardName; public bool IsImportant; public decimal AllowQty; public string AddedBy; public int RowId; }

}
