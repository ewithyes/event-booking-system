using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EventBookingSystem.Core.Models;

namespace EventBookingSystem.Core.Repositories
{
    public interface IConventionRepository
    {
        void Add(Convention c);
        void Delete(Convention c);
        List<Convention>? GetAll();
        Convention? FindById(int id);
        void Update(Convention c);
        List<Convention> GetAllWithGuests(); // rjesava ef nav problem prikazivanja veze cons - guests kada se ponovo pokrene app

    }
}
