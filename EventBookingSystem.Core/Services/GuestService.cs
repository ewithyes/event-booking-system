using EventBookingSystem.Core.Models;
using EventBookingSystem.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Services
{
    public class GuestService : IGuestService
    {
        private readonly IGuestRepository _repository;
        public GuestService(IGuestRepository repository) 
        {
            _repository = repository;
        }

        public void Add(Guest g)
        {
            _repository.Add(g);
        }

        public void Delete(Guest g)
        {
           _repository.Delete(g);
        }

        public Guest? FindById(int id)
        {
            return _repository.FindById(id);
        }

        public List<Guest> GetAll()
        {
            return _repository.GetAll();
        }

        public IEnumerable<Guest> GetGuestsByConvention(int id)
        {
            var guests = _repository.GetAll();
            return guests.Where(g => g.ConventionId == id);
        }

        public void Update(Guest g)
        {
            _repository.Update(g);
        }
    }
}
