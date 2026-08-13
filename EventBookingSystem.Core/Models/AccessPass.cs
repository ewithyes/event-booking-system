using EventBookingSystem.Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;
using EventBookingSystem.Core.Strategies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Models
{
    public abstract class AccessPass : IAccessPass
    {
        public int Id { get; set; }
        public string Name { get; protected set; }
        public double BasePrice { get; protected set; }
        public DateTime ValidFrom { get; protected set; }
        public DateTime ValidUntil { get; protected set; }
        public int ConventionId { get; set; }
        public Convention Convention {  get; set; }
        public int Capacity { get; private set; }
        public int SoldCount { get; private set; }
        protected AccessPass(int id, string name, double basePrice, DateTime validFrom, DateTime validUntil, int capacity)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Pass name cannot be empty.");
            }
            if (basePrice < 0)
            {
                throw new ArgumentException("Pass price cannot be negative.");
            }
            if (validUntil.Date < validFrom.Date)
            {
                throw new ArgumentException("Pass end date cannot be before its start date.");
            }
            if (capacity <= 0)
            {
                throw new ArgumentException("Pass capacity must be greater than zero.");
            }

            Id = id;
            Name = name;
            BasePrice = basePrice;
            ValidFrom = validFrom.Date;
            ValidUntil = validUntil.Date;
            Capacity = capacity;
        }

        [NotMapped]
        public IPricingStrategy PricingStrategy { get; protected set; } = new RegularPricingStrategy();

        public double GetPrice()
        {
            int numberOfDays = (ValidUntil.Date - ValidFrom.Date).Days + 1;
            return PricingStrategy.CalculatePrice(BasePrice, numberOfDays);
        }
        public bool IsValidOn(DateTime date)
        {
            var targetDate = date.Date;
            return (targetDate >= ValidFrom.Date && targetDate <= ValidUntil.Date);
        }
        public void Reserve()
        {
            if (SoldCount >= Capacity)
            {
                throw new InvalidOperationException("No more access passes are available.");
            }
            SoldCount++;
        }

        public void Release()
        {
            if (SoldCount > 0)
            {
                SoldCount--;
            }
        }

        public abstract PanelAccessType GetPanelAccess();

        public abstract bool HasPriorityAccess();
    }
}
