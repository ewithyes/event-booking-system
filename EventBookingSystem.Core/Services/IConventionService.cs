using EventBookingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Services
{
    public interface IConventionService
    {
        void Add(Convention c);
        void Delete(Convention c);
        List<Convention> GetAll();
        Convention? FindById(int id);
        void Update(Convention c);
        IEnumerable<Convention> FilterByLocation(string location);
        IEnumerable<Convention> FilterByDuration(int duration);
        IEnumerable<Convention> Search(string word);
        int GetAvailableCapacity(int id);
        Guest? GetMostPopularGuest(int id);
        double GetRevenue(int id);
        List<Convention> GetAllWithGuests();





    }
}
