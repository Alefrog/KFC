using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursach
{
    public abstract class CAddonGroup
    {
        public string GroupName { get; protected set; }
        public List<CAddon> AvailableOptions { get; protected set; }
        public bool IsRequired { get; protected set; }
        protected CAddonGroup(string name, bool isRequired = false)
        {
            GroupName = name;
            AvailableOptions = new List<CAddon>();
            IsRequired = isRequired;
        }
    }
}
