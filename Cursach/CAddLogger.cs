using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursach
{
    public class CAddLogger
    {
        public event Action<string> OnLogMessage;
        public void Log(string message)
        {
            string formatted = $"[{DateTime.Now:HH:mm:ss}] {message}";
            OnLogMessage?.Invoke(formatted);
        }
    }
}
