using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursach
{
    public class CCashierManager
    {
        private List<IPurchasable> Cart;
        public int TotalPrice { get; private set; }
        event Action<IPurchasable> ItemAddedToCart;
        event Action CartCleared;
        event Action<int> TotalPriceChanged;

        public void AddItem(IPurchasable item)
        {
            Cart.Add(item);
        }
        public void RemoveItem(IPurchasable item)
        {
            Cart.Remove(item);
        }
        public void ClearCart()
        {
            Cart.Clear();
        }
        public void CreateOrder()
        {

        }
    }

}
