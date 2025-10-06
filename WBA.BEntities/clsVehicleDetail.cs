using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WBA.BEntities
{
    public class clsVehicleDetail
    {
        private string _IsFarmerDriver;
        private string _VehcileNo;
        private string _DriverName;
        private string _DriverCNIC;
        private string _DriverTel;
        private string _DriverAddress;
        private string _ManifestNo;
        private decimal _PerTon;
        private decimal _LoadedTon;
        private decimal _CustomFee;
        private decimal _TestFee;
        private string _LogSuppCode;
        private string _LogSuppName;
        private string _TestInvoiceNo;
        private string _Remarks;
        public string IsFarmerDriver
        {
            get
            {
                return _IsFarmerDriver;
            }

            set
            {
                _IsFarmerDriver = value;
            }
        }

        public string VehcileNo
        {
            get
            {
                return _VehcileNo;
            }

            set
            {
                _VehcileNo = value;
            }
        }

        public string DriverName
        {
            get
            {
                return _DriverName;
            }

            set
            {
                _DriverName = value;
            }
        }

        public string DriverCNIC
        {
            get
            {
                return _DriverCNIC;
            }

            set
            {
                _DriverCNIC = value;
            }
        }

        public string DriverTel
        {
            get
            {
                return _DriverTel;
            }

            set
            {
                _DriverTel = value;
            }
        }

        public string DriverAddress
        {
            get
            {
                return _DriverAddress;
            }

            set
            {
                _DriverAddress = value;
            }
        }

        public string ManifestNo
        {
            get
            {
                return _ManifestNo;
            }

            set
            {
                _ManifestNo = value;
            }
        }

        public decimal PerTon
        {
            get
            {
                return _PerTon;
            }

            set
            {
                _PerTon = value;
            }
        }

        public decimal LoadedTon
        {
            get
            {
                return _LoadedTon;
            }

            set
            {
                _LoadedTon = value;
            }
        }

        public decimal CustomFee
        {
            get
            {
                return _CustomFee;
            }

            set
            {
                _CustomFee = value;
            }
        }

        public decimal TestFee
        {
            get
            {
                return _TestFee;
            }

            set
            {
                _TestFee = value;
            }
        }

        public string LogSuppCode
        {
            get
            {
                return _LogSuppCode;
            }

            set
            {
                _LogSuppCode = value;
            }
        }

        public string LogSuppName
        {
            get
            {
                return _LogSuppName;
            }

            set
            {
                _LogSuppName = value;
            }
        }

        public string TestInvoiceNo
        {
            get
            {
                return _TestInvoiceNo;
            }

            set
            {
                _TestInvoiceNo = value;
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
    }
}
