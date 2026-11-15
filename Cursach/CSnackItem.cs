using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursach
{
    public class CSnackItem:CItem
    {
        public CSnackItem()
        {
            AvailableAddons = new List<CAddonGroup>();
            AvailableAddons.Add(new CSingleChoiceAddonGroup("Размер", true));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Маленькая", 0));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Средняя", 50));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Большая", 100));

            AvailableAddons.Add(new CMultiChoiceAddonGroup("Соусы"));
            AvailableAddons[1].AvailableOptions.Add(new CAddon("Сырный", 20));
            AvailableAddons[1].AvailableOptions.Add(new CAddon("Терияки", 20));
            AvailableAddons[1].AvailableOptions.Add(new CAddon("Чесночный", 20));
        }
        public CSnackItem(string name, string description, string imagePath, int price) : base(name, description, imagePath, price)
        {
            AvailableAddons = new List<CAddonGroup>();
            AvailableAddons.Add(new CSingleChoiceAddonGroup("Размер", true));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Маленькая", 0));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Средняя", 50));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Большая", 100));

            AvailableAddons.Add(new CMultiChoiceAddonGroup("Соусы"));
            AvailableAddons[1].AvailableOptions.Add(new CAddon("Сырный", 20));
            AvailableAddons[1].AvailableOptions.Add(new CAddon("Терияки", 20));
            AvailableAddons[1].AvailableOptions.Add(new CAddon("Чесночный", 20));
            TimeToServe = 120f; 
        }
    }
}
