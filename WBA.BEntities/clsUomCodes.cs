using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WBA.BEntities
{
    public class clsUomCodes
    {
        private string _InventoryUom;
        private string _SaleUom;
        private string _PurchaseUom;
        private string _Branch;
        private string _BranchName;
        private string _Series;
        private string _DocCurr;

        public string InventoryUom
        {
            get
            {
                return _InventoryUom;
            }

            set
            {
                _InventoryUom = value;
            }
        }

        public string SaleUom
        {
            get
            {
                return _SaleUom;
            }

            set
            {
                _SaleUom = value;
            }
        }

        public string PurchaseUom
        {
            get
            {
                return _PurchaseUom;
            }

            set
            {
                _PurchaseUom = value;
            }
        }

        public string Branch
        {
            get
            {
                return _Branch;
            }

            set
            {
                _Branch = value;
            }
        }

        public string Series
        {
            get
            {
                return _Series;
            }

            set
            {
                _Series = value;
            }
        }

        public string DocCurr
        {
            get
            {
                return _DocCurr;
            }

            set
            {
                _DocCurr = value;
            }
        }

        public string BranchName
        {
            get
            {
                return _BranchName;
            }

            set
            {
                _BranchName = value;
            }
        }
    }
}
