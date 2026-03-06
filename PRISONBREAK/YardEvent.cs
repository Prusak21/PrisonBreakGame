using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRISONBREAK
{
    class YardEvent
    {
        public string Description { get; set; }
        public Action<Player> OnEvent { get; set; }

        public YardEvent(string description, Action<Player> onEvent)
        {
            Description = description;
            OnEvent = onEvent;
        }
        
    }
}
