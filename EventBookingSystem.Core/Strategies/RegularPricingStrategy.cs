using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Strategies
{
    public class RegularPricingStrategy : IPricingStrategy
    {
        public double CalculatePrice(double basePrice, int numberOfDays)
        {
            return basePrice*numberOfDays;
        }
    }
}
