using EventBookingSystem.Core.Enums;
using EventBookingSystem.Core.Strategies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Models
{
    public class GeneralPass : AccessPass
    {
        public GeneralPass(int id, double basePrice, DateTime validFrom, DateTime validUntil, int capacity) : base ( id, "General Pass", basePrice, validFrom, validUntil, capacity) 
        {
            PricingStrategy = new RegularPricingStrategy();  
        }

        public override PanelAccessType GetPanelAccess()
        {
            return PanelAccessType.None;
        }

        public override bool HasPriorityAccess()
        {
            return false;
        }
    }
}
