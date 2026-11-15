using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursach
{
    public class CBurgerItem: CItem
    {
        public CBurgerItem() {
            AvailableAddons = new List<CAddonGroup>();
            AvailableAddons.Add(new CMultiChoiceAddonGroup("Добавки к бургеру"));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Сыр", 30));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Бекон", 50));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Лук", 20));
            TimeToServe = 180f;
        }
        public CBurgerItem(string name, string description, string imagePath, int price) : base(name, description, imagePath, price) 
        {
            AvailableAddons = new List<CAddonGroup>();
            AvailableAddons.Add(new CMultiChoiceAddonGroup("Добавки к бургеру"));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Сыр", 30));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Бекон", 50));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Лук", 20));
            TimeToServe = 180f; 
        }
    }
}
