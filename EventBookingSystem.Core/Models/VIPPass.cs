using EventBookingSystem.Core.Enums;
using EventBookingSystem.Core.Strategies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Models
{
    public class VIPPass : AccessPass
    {
        public VIPPass(int id, double basePrice, DateTime validFrom, DateTime validUntil, int capacity) : base (id, "VIP Pass", basePrice, validFrom, validUntil, capacity)
        {
            if (validFrom.Date != validUntil.Date)
            {
                throw new ArgumentException(
                    "General Pass can only be valid for one day.");
            }
            PricingStrategy = new RegularPricingStrategy();
        }

        public override PanelAccessType GetPanelAccess()
        {
            return PanelAccessType.Guaranteed;
        }  

        public override bool HasPriorityAccess()
        {
            return true;
        }
    }
}
