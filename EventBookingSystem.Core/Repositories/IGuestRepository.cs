using EventBookingSystem.Core.Models;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EventBookingSystem.Core.Models;

namespace EventBookingSystem.Core.Repositories
{
    public interface IGuestRepository
    {
        void Add(Guest g);
        void Delete(Guest g);
        List<Guest>? GetAll();
        Guest? FindById(int id);
        void Update(Guest g);
    }
}
