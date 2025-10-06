using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WBA.BEntities
{
    public class ItemSelection
    {
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string ItemGroup { get; set; }
        public double SOBalQty { get; set; }
        public string LoadQty { get; set; }
    }
}
