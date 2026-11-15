using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursach
{
    public abstract class CItem
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public string ImagePath {get; private set;}
        public int Price { get; private set; }
        
        public abstract void GetCoockingTime()
        {

        }
    }
}
