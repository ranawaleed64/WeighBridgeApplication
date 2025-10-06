using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WBA.BEntities
{
    public class clsRights
    {
        private string _FormName;
        private string _AuthType;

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

        public string AuthType
        {
            get
            {
                return _AuthType;
            }

            set
            {
                _AuthType = value;
            }
        }
    }
}
