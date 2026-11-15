using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursach
{
    public class CCartItem
    {
        public CItem Item { get; private set; }
        public int Quantity { get; private set; }
        public int TotalPrice => Item.Price * Quantity;
        public CCartItem(CItem item)
        {
            Item = item;
            Quantity = 1;
        }
        public void IncreaseQuantity()
        {
            Quantity++;
        }
        public void DecreaseQuantity()
        {
            if (Quantity > 0)
            {
                Quantity--;
            }
        }
        public override string ToString()
        {
            return $"{Item.Name} *{Quantity} = {TotalPrice} руб.";
        }
        public void ClearQuantity()
        {
            Quantity = 0;
        }
    }
}
