using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WBA.BEntities
{
   public class clsHeaderInfo
    {
        private int _DocNo;
        private int _PONo;
        private int _GRPONo;
        private DateTime _DocDate;
        private string _AddUser;
        private int _UserCode;
        private string _Scale;
        private string _Status;
        private string _CardCode;
        private string _CardName;
        private string _VehcileNo;
        private string _DriverName;
        private string _DriverCNIC;
        private string _DriverTel;
        private string _DriverAddress;
        private string _DriverDoc;
        private DateTime _VehicleArrDate;
        private string _VehicleArrTime;
        private DateTime _VehicleDisDate;
        private string _VehicleDisTime;
        private string _Remarks1;
        private string _Remarks2;
        private string _StatusRemarks;
        private string _Remarks;
        private string _Station;
        private decimal _Hectoliter;
        private decimal _Sedimentation;
        private decimal _Moisture;
        private decimal _Protein;
        private string _IsFarmerDriver;
        private decimal _Gluten;
        private decimal _ModifiedDelayedSed;
        private decimal _ForeignMaterial;
        private decimal _OtherVariants;
        private decimal _Shruken;
        private decimal _MoldDamag;
        private decimal _DurumWheat;
        private decimal _Barley;
        private decimal _Sunn;
        private decimal _StorageInsect;
        private string _ManifestNumber;
        private decimal _ExpSecondWt;
        private decimal _TareWeight;
        private decimal _GrossWeight;
        private decimal _NetWeight;
        private decimal _LoadQty;
        private decimal _TotalDispatchQty;
        private decimal _BalanceQty;
        private decimal _Deduction;
        private decimal _StdNetWeight;
        private string _LogisiticSupplier;
        private string _LoadSupplier;
        private decimal _PerTonLog;
        private decimal _TotalLog;
        private decimal _WheatLoadedTons;
        private decimal _CustomFee;
        private decimal _TestFee;
        private decimal _VendorQty;
        private string _TestInvoiceNo;
        private string _BPLId;
        private string _TrfBPLId;
        private string _IsTrfRequired;
        private string _ExemptionNo;
        private string _SOItemCode;
        private int _YardTypeId;
        private int _BargeId;
        private string _TransCode;
        private int _PackerId;
        private int _FShift;
        private int _SShift;
        private string _IsPromotion;
        private decimal _PromWeigh;
        private string _MSONO;
        private int _flgMulti;
        private List<clsDetailInfo> lstDetailInfo;
        private List<string> _clstBulkerSeals = new List<string>();
        public int DocNo
        {
            get
            {
                return _DocNo;
            }

            set
            {
                _DocNo = value;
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

        

        public string Scale
        {
            get
            {
                return _Scale;
            }

            set
            {
                _Scale = value;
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
        public string CardCode
        {
            get
            {
                return _CardCode;
            }

            set
            {
                _CardCode = value;
            }
        }

        public string CardName
        {
            get
            {
                return _CardName;
            }

            set
            {
                _CardName = value;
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


        public DateTime VehicleArrDate
        {
            get
            {
                return _VehicleArrDate;
            }

            set
            {
                _VehicleArrDate = value;
            }
        }

        public string VehicleArrTime
        {
            get
            {
                return _VehicleArrTime;
            }

            set
            {
                _VehicleArrTime = value;
            }
        }

        public DateTime VehicleDisDate
        {
            get
            {
                return _VehicleDisDate;
            }

            set
            {
                _VehicleDisDate = value;
            }
        }

        public string VehicleDisTime
        {
            get
            {
                return _VehicleDisTime;
            }

            set
            {
                _VehicleDisTime = value;
            }
        }

        public string Remarks1
        {
            get
            {
                return _Remarks1;
            }

            set
            {
                _Remarks1 = value;
            }
        }

        public string Remarks2
        {
            get
            {
                return _Remarks2;
            }

            set
            {
                _Remarks2 = value;
            }
        }

        public string StatusRemarks
        {
            get
            {
                return _StatusRemarks;
            }

            set
            {
                _StatusRemarks = value;
            }
        }

        public string IsFarmerDriver
        {
            get
            { return _IsFarmerDriver; }
            set
            {this._IsFarmerDriver = value; }

        }
        public decimal Hectoliter
        {
            get { return _Hectoliter; }
            set { _Hectoliter = value; }
        }
        public decimal Sedimentation
        {
            get { return _Sedimentation; }
            set { _Sedimentation = value; }
        }
        public decimal Moisture
        {
            get { return _Moisture; }
            set { _Moisture = value; }
        }
        public decimal Protein
        {
            get { return _Protein; }
            set { _Protein = value; }
        }

        public decimal Gluten
        {
            get { return _Gluten; }
            set { _Gluten = value; }
        }

        public decimal ModifiedDelyaedSed
        {
            get { return _ModifiedDelayedSed; }
            set { _ModifiedDelayedSed = value; }
        }

        public decimal ForeignMaterials
        {
            get { return _ForeignMaterial; }
            set { _ForeignMaterial = value; }
        }
        public decimal OtherVariants
        {
            get { return _OtherVariants; }
            set { _OtherVariants = value; }
        }

        public decimal Shruken
        {
            get { return _Shruken; }
            set { _Shruken = value; }
        }

        public decimal MoldDamage
        {
            get { return _MoldDamag; }
            set { _MoldDamag = value; }
        }
        public decimal DurumWheat
        {
            get { return _DurumWheat; }
            set { _DurumWheat = value; }
        }
        public decimal Barley
        {
            get { return _Barley; }
            set { _Barley = value; }
        }
        public decimal Sunn
        {
            get { return _Sunn; }
            set { _Sunn = value; }
        }
        public decimal StorageInsectDamage
        {
            get { return _StorageInsect; }
            set { _StorageInsect = value; }
        }
        public decimal ExpectedSecondWt
        {
            get { return _ExpSecondWt; }
            set { _ExpSecondWt = value; }
        }
        public string ManifestNo
        {
            get
            {
                return _ManifestNumber;
            }

            set
            {
                _ManifestNumber = value;
            }
        }

        public decimal NetWeight
        {
            get { return _NetWeight; }
            set { _NetWeight = value; }
        }

        public decimal Deduction
        {
            get { return _Deduction; }
            set { _Deduction = value; }
        }

        public string LogisticSupplier
        {
            get
            {
                return _LogisiticSupplier;
            }

            set
            {
                _LogisiticSupplier = value;
            }
        }
        public decimal PerTonLog
        {
            get { return _PerTonLog; }
            set { _PerTonLog = value; }
        }
        public decimal WheatLoadedTons
        {
            get { return _WheatLoadedTons; }
            set { _WheatLoadedTons = value; }
        }
        public decimal CustomFee
        {
            get { return _CustomFee; }
            set { _CustomFee = value; }
        }
        public decimal TestFee
        {
            get { return _TestFee; }
            set { _TestFee = value; }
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

        public List<clsDetailInfo> LstDetailInfo
        {
            get
            {
                return lstDetailInfo;
            }

            set
            {
                lstDetailInfo = value;
            }
        }

        public string AddUser
        {
            get
            {
                return _AddUser;
            }

            set
            {
                _AddUser = value;
            }
        }

        public int UserCode
        {
            get
            {
                return _UserCode;
            }

            set
            {
                _UserCode = value;
            }
        }

        public string Station
        {
            get
            {
                return _Station;
            }

            set
            {
                _Station = value;
            }
        }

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

        public int GRPONo
        {
            get
            {
                return _GRPONo;
            }

            set
            {
                _GRPONo = value;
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

        public decimal TotalLog
        {
            get {  return _TotalLog; }
            set { this._TotalLog = value; }
        }

        public string LoadSupplier
        {
            get
            {
                return _LoadSupplier;
            }

            set
            {
                _LoadSupplier = value;
            }
        }

        public decimal StdNetWeight
        {
            get
            {
                return _StdNetWeight;
            }

            set
            {
                _StdNetWeight = value;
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

        public string BPLId
        {
            get
            {
                return _BPLId;
            }

            set
            {
                _BPLId = value;
            }
        }

        public string TrfBPLId
        {
            get
            {
                return _TrfBPLId;
            }

            set
            {
                _TrfBPLId = value;
            }
        }

        public string IsTrfRequired
        {
            get
            {
                return _IsTrfRequired;
            }

            set
            {
                _IsTrfRequired = value;
            }
        }

        public string ExemptionNo
        {
            get
            {
                return _ExemptionNo;
            }

            set
            {
                _ExemptionNo = value;
            }
        }

        public int YardTypeId
        {
            get
            {
                return _YardTypeId;
            }

            set
            {
                _YardTypeId = value;
            }
        }

        public int BargeId
        {
            get
            {
                return _BargeId;
            }

            set
            {
                _BargeId = value;
            }
        }

        public string TransCode
        {
            get
            {
                return _TransCode;
            }

            set
            {
                _TransCode = value;
            }
        }

        public int PackerId
        {
            get
            {
                return _PackerId;
            }

            set
            {
                _PackerId = value;
            }
        }

        public List<string> ClstBulkerSeals
        {
            get
            {
                return _clstBulkerSeals;
            }

            set
            {
                _clstBulkerSeals = value;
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

        public decimal BalanceQty
        {
            get
            {
                return _BalanceQty;
            }

            set
            {
                _BalanceQty = value;
            }
        }
       

        public decimal TotalDispatchQty
        {
            get
            {
                return _TotalDispatchQty;
            }

            set
            {
                _TotalDispatchQty = value;
            }
        }

        public string DriverDoc
        {
            get
            {
                return _DriverDoc;
            }

            set
            {
                _DriverDoc = value;
            }
        }

        public string SOItemCode
        {
            get
            {
                return _SOItemCode;
            }

            set
            {
                _SOItemCode = value;
            }
        }

        public int FShift
        {
            get
            {
                return _FShift;
            }

            set
            {
                _FShift = value;
            }
        }

        public int SShift
        {
            get
            {
                return _SShift;
            }

            set
            {
                _SShift = value;
            }
        }

        //Promotion
        public string ISPROMOTION
        {
            get
            {
                return _IsPromotion;
            }

            set
            {
                _IsPromotion = value;
            }
        }

        public decimal PROMWEIGHT
        {
            get { return _PromWeigh; }
            set { _PromWeigh = value; }
        }


        public string MSONO
        {
            get
            {
                return _MSONO;
            }

            set
            {
                _MSONO = value;
            }
        }

        public int FlgMulti
        {
            get
            {
                return _flgMulti;
            }

            set
            {
                _flgMulti = value;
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
    }
}
