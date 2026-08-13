using EventBookingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Repositories
{
    public class GuestRepository : IGuestRepository
    {
        private readonly IGenericRepository<Guest> _genericRepository;
        public GuestRepository(IGenericRepository<Guest> genericRepository)
        {
            _genericRepository = genericRepository;
        }

        public void Add(Guest g)
        {
            _genericRepository.Add(g);
        }

        public void Delete(Guest g)
        {
            _genericRepository.Delete(g);
        }

        public Guest? FindById(int id)
        {
           return  _genericRepository.FindById(id);
        }

        public List<Guest>? GetAll()
        {
           return _genericRepository.GetAll();
        }
        public void Update(Guest g)
        {
            _genericRepository.Update(g);
        }
    }
}
