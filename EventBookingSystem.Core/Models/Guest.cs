using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Models
{
    public class Guest
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ConventionId { get; set; }
        public Convention Convention { get; set; }
        public List<AddOn> AddOns { get; set; } = new();
    }
}
