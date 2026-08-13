using EventBookingSystem.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Models
{
    public class AddOn
    {
        public int Id { get; set; }
        public int GuestId { get; set; }
        public Guest Guest { get; set; }
        public AddOnType Type { get; private set; }
        public double Price { get; private set; }
        public DateTime? Date { get; private set; }
        public int Capacity { get; private set; }
        public int BookedCount { get; private set; }
        protected AddOn() 
        { 
        }
        public AddOn(AddOnType type, double price, DateTime? date, int capacity)
        {
            if (price < 0)
            {
                throw new ArgumentException("Add-on price cannot be negative.");
            }
            if (capacity <= 0)
            {
                throw new ArgumentException("Add-on capacity must be greater than zero.");
            }
            if (type != AddOnType.SendIn && date == null)
            {
                throw new ArgumentException("On-site add-ons must have a date.");
            }
            if (type == AddOnType.SendIn && date != null)
            {
                throw new ArgumentException("Send-in add-ons should not have a convention date.");
            }

            Type = type;
            Price = price;
            Date = date?.Date;
            Capacity = capacity;
        }
        public bool CanBePurchasedWithoutPass()
        {
            return Type == AddOnType.SendIn;
        }
        public void Reserve()
        {
            if (BookedCount >= Capacity)
            {
                throw new InvalidOperationException(
                    "No more slots are available for this add-on.");
            }

            BookedCount++;
        }

        public void Release()
        {
            if (BookedCount > 0)
            {
                BookedCount--;
            }
        }
    }
}
