using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursach
{
    public class CDrinkItem : CItem
    {
        private bool isCold;
        public CDrinkItem(string name, string description, string imagePath, int price, bool isCold) : base(name, description, imagePath, price)
        { 
            this.isCold = isCold;
            TimeToServe = 60f;
        }
    }
}
