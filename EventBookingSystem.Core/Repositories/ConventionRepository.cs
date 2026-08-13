using EventBookingSystem.Core.Data;
using EventBookingSystem.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace EventBookingSystem.Core.Repositories
{
    public class ConventionRepository : IConventionRepository
    {
        private readonly IGenericRepository<Convention> _genericRepository;
        private readonly DatabaseContext _context; // nastavlja rjesavanje problema pomenutog u interfejsu

        public ConventionRepository(
            IGenericRepository<Convention> genericRepository,
            DatabaseContext context)
        {
            _genericRepository = genericRepository;
            _context = context;
        }

        public void Add(Convention c)
        {
            _genericRepository.Add(c);
        }

        public void Delete(Convention c)
        {
            _genericRepository.Delete(c);
        }

        public Convention? FindById(int id)
        {
            return _genericRepository.FindById(id);
        }

        public List<Convention>? GetAll()
        {
            return _genericRepository.GetAll();
        }

        public void Update(Convention c)
        {
            _genericRepository.Update(c);
        }

        public List<Convention> GetAllWithGuests()
        {
            return _context.Conventions.Include(c => c.Guests).ToList();
        }
    }
}