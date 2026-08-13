using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Models
{
    public class Convention
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Location { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<Guest> Guests { get; set; } = new();
        public List<AccessPass> AccessPasses { get; set; } = new();
        public int Capacity { get; set; }
        public List<Order> Orders { get; set; } = new();
        protected Convention()
        {
        }
        public Convention(string title, string location, DateTime startDate, DateTime endDate, int capacity)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Title cannot be empty.");
            }
            if (string.IsNullOrWhiteSpace(location))
            {
                throw new ArgumentException("Location cannot be empty.");
            }
            if (endDate <= startDate)
            {
                throw new ArgumentException("End date must be after start date.");
            }
            if (capacity <= 0)
            {
                throw new ArgumentException("Capacity must be greater than zero.");
            }

            Title = title;
            Location = location;
            StartDate = startDate;
            EndDate = endDate;
            Capacity = capacity;
        }

        public int GetDuration()
        {
            return (EndDate.Date - StartDate.Date).Days+1;
        }

        public override string? ToString()
        {
            var sb = new StringBuilder();
            sb.Append($"\nConvention: {Title}");
            sb.Append($"\nDuration: {StartDate:d} - {EndDate:d}");
            sb.Append($"\nLocation: {Location}");


            if (Guests.Any())
            {
                sb.Append($"\nGuests:{string.Join(", ", Guests.Select(g => g.Name))}");
            } else
            {
                sb.Append($"\nNo logged guests yet.");
            }
                return sb.ToString();
        }
    }
}
