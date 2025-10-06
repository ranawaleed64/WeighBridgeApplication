using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WBA.BEntities
{
    public class clsDocumentDetail
    {
        private string _ManifestNo;
        private string _IsFarmerDriver;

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
    }
}
