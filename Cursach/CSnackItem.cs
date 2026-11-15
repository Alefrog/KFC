using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursach
{
    public class CSnackItem:CItem
    {
        public CSnackItem() { }
        public CSnackItem(string name, string description, string imagePath, int price) : base(name, description, imagePath, price) { TimeToServe = 120f; }
    }
}
