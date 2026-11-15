using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursach
{
    public class CAddon: IPurchasable
    {
        public string Name { get; private set; }
        public int Price { get; private set; }
        public CAddon(string name, int price)
        {
            Name = name;
            Price = price;
        }

    }
}
