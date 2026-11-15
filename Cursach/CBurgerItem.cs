using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursach
{
    public class CBurgerItem: CItem
    {
        public CBurgerItem() { }
        public CBurgerItem(string name, string description, string imagePath, int price) : base(name, description, imagePath, price) { TimeToServe = 180f; }
    }
}
