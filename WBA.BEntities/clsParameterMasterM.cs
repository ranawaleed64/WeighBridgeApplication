using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WBA.BEntities
{
    public class clsParameterMasterM
    {
        private string _DocNO;
        private string _ItemCode;
        private string _ItemName;
        private string _Remarks;
        private decimal _FirstWeight;
        private decimal _SampleQty;
        private decimal _Exp2ndWeight;
        private decimal _NetWeight;
        private decimal _QCDeduction;
        private string _Status;
        private string _WhsCode;
        private int _cnt;
        private DateTime _DocDate;
        private List<clsParameterMasterD> _lst;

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

        public string Remarks
        {
            get
            {
                return _Remarks;
            }

            set
            {
                _Remarks = value;
            }
        }

        public List<clsParameterMasterD> Lst
        {
            get
            {
                return _lst;
            }

            set
            {
                _lst = value;
            }
        }

        public int Cnt
        {
            get
            {
                return _cnt;
            }

            set
            {
                _cnt = value;
            }
        }

        public decimal FirstWeight
        {
            get
            {
                return _FirstWeight;
            }

            set
            {
                _FirstWeight = value;
            }
        }

 

        public decimal SampleQty
        {
            get
            {
                return _SampleQty;
            }

            set
            {
                _SampleQty = value;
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

        public string Status
        {
            get
            {
                return _Status;
            }

            set
            {
                _Status = value;
            }
        }

        public DateTime DocDate
        {
            get
            {
                return _DocDate;
            }

            set
            {
                _DocDate = value;
            }
        }

        public decimal Exp2ndWeight
        {
            get
            {
                return _Exp2ndWeight;
            }

            set
            {
                _Exp2ndWeight = value;
            }
        }

        public string DocNO
        {
            get
            {
                return _DocNO;
            }

            set
            {
                _DocNO = value;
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

        public decimal QCDeduction
        {
            get
            {
                return _QCDeduction;
            }

            set
            {
                _QCDeduction = value;
            }
        }
    }
}
