using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursach
{
    public class COrder
    {
        public int Id { get; private set; }
        public List<CCartItem> Items { get; private set; }
        public DateTime CreatedTime { get; private set; }
        public double TotalTimeToServe { get; private set; }
        public double TimeLeft { get; set; }
        public string Status { get; set; }

        public COrder(int id, List<CCartItem> items)
        {
            Id = id;
            Items = items;
            CreatedTime = DateTime.Now;
            TotalTimeToServe = items.Sum(cartItem => cartItem.Item.TimeToServe * cartItem.Quantity);
            if (TotalTimeToServe < 10) TotalTimeToServe = 10;
            TimeLeft = TotalTimeToServe;
            Status = "Готовится";
        }
        public override string ToString()
        {
            return $"Заказ #{Id} (Готовить: {TotalTimeToServe} сек.)";
        }
    }
}
