using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Cursach
{
    public abstract class CItem: IPurchasable
    {
        [JsonInclude] public string Name { get; protected set; }
        [JsonInclude] public string Description { get; protected set; }
        [JsonInclude] public string ImageName {get; protected set;}
        [JsonInclude] public int Price { get; protected set; }
        [JsonInclude] public float TimeToServe { get; protected set; }
        public List<CAddonGroup> AvailableAddons { get; protected set; }

        protected CItem(string name, string description, string imagePath, int price)
        {
            Name = name;
            Description = description;
            ImageName = imagePath;
            Price = price;
        }
        protected CItem()
        {
            AvailableAddons = new List<CAddonGroup>();
        }
        public override string ToString()
        {
            return $"{Name} - {Price} руб.";
        }
    }
}
