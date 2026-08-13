using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EventBookingSystem.Core.Enums;

namespace EventBookingSystem.Core.Models
{
    public interface IAccessPass
    {
        PanelAccessType GetPanelAccess();
        bool HasPriorityAccess();
    }
}
