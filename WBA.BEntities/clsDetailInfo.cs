using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WBA.BEntities
{
    public class clsDetailInfo
    {
        private Int32 _PONo;
        private DateTime _PODate;
        private string _ItemCode;
        private string _ItemName;
        private decimal _POQty;
        private int _PODocEntry;
        private int _LineNum;
        private decimal _POBalQty;
        private string _WhsCode;
        private string _WhsName;
        private string _ToWhsCode;
        private string _ToWhsName;
        private DateTime _VendorDate;
        private decimal _VendorQty;
        private decimal _GrossWeightKgs;
        private decimal _GrossWeightTons;
        //Promotion Items
        private string _Ispromotion;
        private string _PromtionWeight;
        private string _noOfbags;

        private decimal _TareWeightKgs;
        private decimal _TareWeightTons;
        private decimal _NetWeightKgs;
        private decimal _NetWeightTons;
        private decimal _Deduction;
        private decimal _PostedWeight;

        //New Getter Setter Created By waleed
        private decimal _TareWeight;
        private decimal _GrossWeight;
        private decimal _NetWeight;
        private decimal _LoadQty;

        //Weight In tons
        private decimal _TareWeightTon;
        private decimal _NetWeightTon;
        private decimal _GrossWeightTon;

        private decimal _Density;
        private decimal _Price;
        private decimal _Quantity;
        private string _BatchNo;
        private string ManBatch;
        private string _SubArea;
        private string _UOM;
        private int _Id_Col;

        public int PONo
        {
            get
            {
                return _PONo;
            }

            set
            {
                _PONo = value;
            }
        }

        public DateTime PODate
        {
            get
            {
                return _PODate;
            }

            set
            {
                _PODate = value;
            }
        }

        
        public string ItemCode
        {
            get
            {
                return _ItemCode;
            }

            set
            {
                _ItemCode = value;
            }
        }

        public string ItemName
        {
            get
            {
                return _ItemName;
            }

            set
            {
                _ItemName = value;
            }
        }

        public decimal POQty
        {
            get
            {
                return _POQty;
            }

            set
            {
                _POQty = value;
            }
        }

        public decimal POBalQty
        {
            get
            {
                return _POBalQty;
            }

            set
            {
                _POBalQty = value;
            }
        }

        public string WhsCode
        {
            get
            {
                return _WhsCode;
            }

            set
            {
                _WhsCode = value;
            }
        }

        public string WhsName
        {
            get
            {
                return _WhsName;
            }

            set
            {
                _WhsName = value;
            }
        }

        public string ToWhsCode
        {
            get
            {
                return _ToWhsCode;
            }

            set
            {
                _ToWhsCode = value;
            }
        }

        //Promtion Items
        public string IsPromotion
        {
            get
            {
                return _Ispromotion;
            }

            set
            {
                _Ispromotion = value;
            }
        }
        //Promotion Weight
        public string IsPromotionWeig
        {
            get
            {
                return _PromtionWeight;
            }

            set
            {
                _PromtionWeight = value;
            }
        }
        public string noOfBg
        {
            get
            {
                return _noOfbags;
            }

            set
            {
                _noOfbags = value;
            }
        }


        public string ToWhsName
        {
            get
            {
                return _ToWhsName;
            }

            set
            {
                _ToWhsName = value;
            }
        }

        public DateTime VendorDate
        {
            get
            {
                return _VendorDate;
            }

            set
            {
                _VendorDate = value;
            }
        }

        public decimal VendorQty
        {
            get
            {
                return _VendorQty;
            }

            set
            {
                _VendorQty = value;
            }
        }

        

        public decimal GrossWeightKgs
        {
            get
            {
                return _GrossWeightKgs;
            }

            set
            {
                _GrossWeightKgs = value;
            }
        }

        public decimal GrossWeightTons
        {
            get
            {
                return _GrossWeightTons;
            }

            set
            {
                _GrossWeightTons = value;
            }
        }

        public decimal TareWeightKgs
        {
            get
            {
                return _TareWeightKgs;
            }

            set
            {
                _TareWeightKgs = value;
            }
        }

        public decimal TareWeightTons
        {
            get
            {
                return _TareWeightTons;
            }

            set
            {
                _TareWeightTons = value;
            }
        }

        public decimal NetWeightKgs
        {
            get
            {
                return _NetWeightKgs;
            }

            set
            {
                _NetWeightKgs = value;
            }
        }

        public decimal NetWeightTons
        {
            get
            {
                return _NetWeightTons;
            }

            set
            {
                _NetWeightTons = value;
            }
        }

        public decimal Deduction
        {
            get
            {
                return _Deduction;
            }

            set
            {
                _Deduction = value;
            }
        }

        public int LineNum
        {
            get
            {
                return _LineNum;
            }

            set
            {
                _LineNum = value;
            }
        }

        public int PODocEntry
        {
            get
            {
                return _PODocEntry;
            }

            set
            {
                _PODocEntry = value;
            }
        }

        public string BatchNo
        {
            get
            {
                return _BatchNo;
            }

            set
            {
                _BatchNo = value;
            }
        }
        public string SubArea
        {
            get
            {
                return _SubArea;
            }

            set
            {
                _SubArea = value;
            }
        }

        public decimal Price
        {
            get
            {
                return _Price;
            }

            set
            {
                _Price = value;
            }
        }        

        public decimal Density
        {
            get
            {
                return _Density;
            }

            set
            {
                _Density = value;
            }
        }

        public decimal PostedWeight
        {
            get
            {
                return _PostedWeight;
            }

            set
            {
                _PostedWeight = value;
            }
        }

        public decimal TareWeight
        {
            get
            {
                return _TareWeight;
            }

            set
            {
                _TareWeight = value;
            }
        }
        public decimal GrossWeight
        {
            get
            {
                return _GrossWeight;
            }

            set
            {
                _GrossWeight = value;
            }
        }

        public decimal NetWeight
        {
            get
            {
                return _NetWeight;
            }

            set
            {
                _NetWeight = value;
            }
        }


        public decimal TareWeightTon
        {
            get
            {
                return _TareWeightTon;
            }

            set
            {
                _TareWeightTon = value;
            }
        }

        public decimal NetWeightTon
        {
            get
            {
                return _NetWeightTon;
            }

            set
            {
                _NetWeightTon = value;
            }
        }
        public decimal GrossWeightTon
        {
            get
            {
                return _GrossWeightTon;
            }

            set
            {
                _GrossWeightTon = value;
            }
        }

        public decimal LoadQty
        {
            get
            {
                return _LoadQty;
            }

            set
            {
                _LoadQty = value;
            }
        }

        public string UOM
        {
            get
            {
                return _UOM;
            }

            set
            {
                _UOM = value;
            }
        }

        public decimal Quantity
        {
            get
            {
                return _Quantity;
            }

            set
            {
                _Quantity = value;
            }
        }

        public int Id_Col
        {
            get
            {
                return _Id_Col;
            }

            set
            {
                _Id_Col = value;
            }
        }
    }
}
