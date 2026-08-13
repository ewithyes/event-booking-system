using EventBookingSystem.Core.Models;
using EventBookingSystem.Core.Repositories;

namespace EventBookingSystem.Core.Repositories {
    public class ConventionRepository : IConventionRepository
    {
        private readonly IGenericRepository<Convention> _genericRepository;
        public ConventionRepository(IGenericRepository<Convention> genericRepository)
        {
            _genericRepository = genericRepository;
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
    }
}