using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursach
{
    public class CMenuItems
    {
        private List<CItem> items = new List<CItem>();

        public void DeleteItemByIndex(int index)
        {
            items.RemoveAt(index);
        }
        public void AddItem(CItem item) 
        {
            for (int i = 0; i < items.Count(); i++)
            {
                if (items[i].Name == item.Name)
                {
                    throw new Exception("Вы создаёте два блюда с одинаковыми названиями!");
                }
            }
            items.Add(item);
        }
        public void ModificationItem(CItem item, int index)
        {
            items[index] = item;  
        }
        public List<CItem> GetAllItems()
        {
            return items;
        }
    }
}
