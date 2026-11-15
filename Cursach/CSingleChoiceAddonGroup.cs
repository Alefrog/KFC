using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursach
{
    public class CSingleChoiceAddonGroup:CAddonGroup
    {
        public CSingleChoiceAddonGroup(string name, bool isRequired = false) : base(name, isRequired) { }
    }
}
