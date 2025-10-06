using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WBA.BEntities
{
    public class clsWBSetupDO
    {
        private string _WBLocation;
        private string _WBLocName;
        private string _Scale1;
        private string _Scale2;
        private string _PortName1;
        private string _PortName2;
        private int _vLength;
        private string _StartChar;
        private int _BaudRate;
        private int _DataBits;
        private string _Parity;
        private int _StopBits;
        private string _AddUser;
        private int _UserCode;

        public string WBLocation
        {
            get
            { return _WBLocation; }
            set
            { _WBLocation = value; }
        }
        public string WBLocName
        {
            get
            { return _WBLocName; }
            set
            { _WBLocName = value; }
        }
        public string Scale1
        {
            get
            { return _Scale1; }
            set
            { _Scale1 = value; }
        }
        public string Scale2
        {
            get
            { return _Scale2; }
            set
            { _Scale2 = value; }
        }

        public string PortName1
        {
            get
            { return _PortName1; }
            set
            { _PortName1 = value; }
        }
        public string PortName2
        {
            get
            { return _PortName2; }
            set
            { _PortName2 = value; }
        }
        public int vLength
        {
            get
            { return _vLength; }
            set
            { _vLength = value; }
        }

        public string StartChar
        {
            get
            { return _StartChar; }
            set
            { _StartChar = value; }
        }
        public int BaudRate
        {
            get
            { return _BaudRate; }
            set
            { _BaudRate = value; }
        }
        public int DataBits
        {
            get
            { return _DataBits; }
            set
            { _DataBits = value; }
        }

        public int StopBits
        {
            get
            { return _StopBits; }
            set
            { _StopBits = value; }
        }

        public string Parity
        {
            get
            { return _Parity; }
            set
            { _Parity = value; }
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
    }
}
