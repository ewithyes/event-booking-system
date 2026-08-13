using EventBookingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Services
{
    public interface IGuestService
    {
        void Add(Guest g);
        void Delete(Guest g);
        List<Guest> GetAll();
        Guest? FindById(int id);
        void Update(Guest g);
        IEnumerable<Guest> GetGuestsByConvention(int id);
    }
}
