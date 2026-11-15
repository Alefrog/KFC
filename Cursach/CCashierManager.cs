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
        public event Action<COrder> OrderCreated;
        private int _orderCounter = 1;
        public void AddItem(CItem item, List<CAddon> addons)
        {
            if (addons == null) addons = new List<CAddon>();
            var existingItem = Cart.FirstOrDefault(x => x.Item == item && x.SelectedAddons.Count == addons.Count && x.SelectedAddons.All(a => addons.Contains(a)));

            if (existingItem != null)
            {
                existingItem.IncreaseQuantity();
                ItemAddedToCart?.Invoke(existingItem);
            }
            else
            {
                var newItem = new CCartItem(item);
                newItem.SetAddons(addons);
                Cart.Add(newItem);
                ItemAddedToCart?.Invoke(newItem);
            }

            RecalculateTotalPrice();
        }
        public void IncreaseItemQuantity(CCartItem cartItem)
        {
            cartItem.IncreaseQuantity();
            ItemAddedToCart?.Invoke(cartItem);
            RecalculateTotalPrice();
        }

        public void DecreaseItemQuantity(CCartItem cartItem)
        {
            cartItem.DecreaseQuantity();
            if (cartItem.Quantity <= 0)
            {
                Cart.Remove(cartItem);
                ItemRemoved?.Invoke(cartItem);
            }
            else
            {
                ItemRemoved?.Invoke(cartItem);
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
            TotalPrice = 0;
            TotalPriceChanged?.Invoke(TotalPrice);
        }
        public void CreateOrder()
        {
            if (Cart.Count == 0) return;
            var order = new COrder(_orderCounter++, Cart.ToList());
            ClearCart();
            OrderCreated?.Invoke(order);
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
