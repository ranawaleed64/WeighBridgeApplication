using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WBS.DAL;

namespace WBA.Controller
{
    public class ObjectCreationController
    {
        private ObjectCreationDBHandler objDBHandler;
        public ObjectCreationController()
        {
            objDBHandler = new ObjectCreationDBHandler();
        }
    }
}
