using EventBookingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Repositories
{
    public class AttendeeRepository : IAttendeeRepository
    {
        private readonly IGenericRepository<Attendee> _genericRepository;
        public AttendeeRepository(IGenericRepository<Attendee> genericRepository)
        {
            _genericRepository = genericRepository;
        }

        public void Add(Attendee a)
        {
            _genericRepository.Add(a);
        }

        public void Delete(Attendee a)
        {
            _genericRepository.Delete(a);
        }

        public Attendee? FindById(int id)
        {
            return _genericRepository.FindById(id);
        }

        public List<Attendee>? GetAll()
        {
            return _genericRepository.GetAll();
        }

        public void Update(Attendee a)
        {
            _genericRepository.Update(a);
        }
    }
}
