using EventBookingSystem.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Models
{
    public class Order
    {
        public int Id { get; set; }
        public Attendee Attendee { get; set; }
        public int AttendeeId { get; set; }
        public Convention Convention { get; set; }
        public int ConventionId { get; set; }
        public DateTime CreatedAt { get; set; }
        public AccessPass? AccessPass { get; set; }
        public int? AccessPassId { get; set; }
        public List<AddOn> AddOns { get; set; } = new();
        public OrderStatus Status { get; set; }
        public double TotalPrice => (AccessPass?.GetPrice() ?? 0) + AddOns.Sum(x => x.Price);

    }
}
