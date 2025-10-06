using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WBA.BEntities
{
    public class clsParameterMasterD
    {
        private string _LineNum;
        private string _ParamCode;
        private string _ParamName;
        private string _MinValue;
        private string _MaxValue;
        private string _StdValue;
        private string _Result;
        private string _Remarks;
        private int _Id_Col;
        public string ParamCode
        {
            get
            {
                return _ParamCode;
            }

            set
            {
                _ParamCode = value;
            }
        }

        public string ParamName
        {
            get
            {
                return _ParamName;
            }

            set
            {
                _ParamName = value;
            }
        }

        public string MinValue
        {
            get
            {
                return _MinValue;
            }

            set
            {
                _MinValue = value;
            }
        }

        public string MaxValue
        {
            get
            {
                return _MaxValue;
            }

            set
            {
                _MaxValue = value;
            }
        }

        public string StdValue
        {
            get
            {
                return _StdValue;
            }

            set
            {
                _StdValue = value;
            }
        }


        public string Result
        {
            get
            {
                return _Result;
            }

            set
            {
                _Result = value;
            }
        }

        public string LineNum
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
