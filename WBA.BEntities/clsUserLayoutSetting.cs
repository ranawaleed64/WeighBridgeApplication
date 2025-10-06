using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WBA.BEntities
{
   public class clsUserLayoutSetting
    {
        private string _UserCode;
        private string _FormName;
        private string _LayoutName;
        private string _ItemCode;
        private string _CardCode;
        private Int32 _Id_Col;
        public string UserCode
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

        public string FormName
        {
            get
            {
                return _FormName;
            }

            set
            {
                _FormName = value;
            }
        }

        public string LayoutName
        {
            get
            {
                return _LayoutName;
            }

            set
            {
                _LayoutName = value;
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
