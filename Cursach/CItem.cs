using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursach
{
    public abstract class CItem
    {
        public string Name { get; protected set; }
        public string Description { get; protected set; }
        public string ImagePath {get; protected set;}
        public int Price { get; protected set; }
        public float TimeToServe { get; protected set; }
        protected CItem(string name, string description, string imagePath, int price)
        {
            Name = name;
            Description = description;
            ImagePath = imagePath;
            Price = price;
        }
    }
}
