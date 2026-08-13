using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Strategies
{
    public class BundlePricingStrategy : IPricingStrategy
    {
        private readonly double discountPercentage;
        public BundlePricingStrategy(double discount) 
        { 
            if (discount < 0 || discount > 1)
            {
                throw new ArgumentOutOfRangeException(nameof(discount), "Discount must be between 0 and 1.");
            }
            this.discountPercentage = discount; 
        }
        public double CalculatePrice(double basePrice, int numberOfDays)
        {
            return basePrice * numberOfDays * (1 - discountPercentage);
        }
    }
}
