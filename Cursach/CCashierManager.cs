using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursach
{
    public class CCashierManager
    {
        private List<CCartItem> Cart = new List<CCartItem>();
        public int TotalPrice { get; private set; }
        public event Action<CCartItem> ItemAddedToCart;
        public event Action CartCleared;
        public event Action<int> TotalPriceChanged;
        public event Action<CCartItem> ItemRemoved;
        public void AddItem(CItem item)
        {
            var existingItem = Cart.FirstOrDefault(x => x.Item == item);

            if (existingItem != null)
            {
                existingItem.IncreaseQuantity();
                ItemAddedToCart?.Invoke(existingItem);
            }
            else
            {
                var newItem = new CCartItem(item);
                Cart.Add(newItem);
                ItemAddedToCart?.Invoke(newItem);
            }

            RecalculateTotalPrice();
        }
        public void RemoveItem(CItem item)
        {
            var existingItem = Cart.FirstOrDefault(x => x.Item == item);
            if (existingItem != null)
            {
                existingItem.DecreaseQuantity();
                if (existingItem.Quantity <= 0)
                {
                    Cart.Remove(existingItem);
                }
                ItemRemoved?.Invoke(existingItem);
            }
            RecalculateTotalPrice();
            }
        public void RemoveItemCompletely(CItem item)
        {
            var existingItem = Cart.FirstOrDefault(x => x.Item == item);
            if (existingItem != null)
            {
                existingItem.ClearQuantity();
                Cart.Remove(existingItem);
                ItemRemoved?.Invoke(existingItem);
                RecalculateTotalPrice();
            }
        }
        public void ClearCart()
        {
            Cart.Clear();
            CartCleared?.Invoke();
        }
        public void CreateOrder()
        {

        }
        private void RecalculateTotalPrice()
        {
            TotalPrice = 0;
            foreach (var tovar in Cart)
            {
                TotalPrice += tovar.TotalPrice;
            }
            TotalPriceChanged?.Invoke(TotalPrice);
        }
    }

}
