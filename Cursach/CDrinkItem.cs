using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Cursach
{
    public class CDrinkItem : CItem
    {
        [JsonInclude] public bool isCold { get; private set; }
        public CDrinkItem()
        {
            AvailableAddons = new List<CAddonGroup>();
            AvailableAddons.Add(new CSingleChoiceAddonGroup("Объём", true));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Маленький", 0));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Средний", 50));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Большой", 100));
        }
        public CDrinkItem(string name, string description, string imagePath, int price, bool isCold) : base(name, description, imagePath, price)
        { 
            this.isCold = isCold;
            TimeToServe = 60f;
            AvailableAddons = new List<CAddonGroup>();
            AvailableAddons.Add(new CSingleChoiceAddonGroup("Объём", true));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Маленький", 0));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Средний", 50));
            AvailableAddons[0].AvailableOptions.Add(new CAddon("Большой", 100));
        }
    }
}
