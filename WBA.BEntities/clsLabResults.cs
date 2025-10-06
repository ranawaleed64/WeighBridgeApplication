using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WBA.BEntities
{
    public class clsLabResults
    {
        private decimal _STDensity;

        public decimal STDensity
        {
            get
            {
                return _STDensity;
            }

            set
            {
                _STDensity = value;
            }
        }
    }
}
