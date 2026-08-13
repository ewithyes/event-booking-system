using EventBookingSystem.Core.Models;
using EventBookingSystem.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Services
{
    public class AttendeeService : IAttendeeService
    {
        private readonly IAttendeeRepository _repository;
        public AttendeeService(IAttendeeRepository repository)
        {
            _repository = repository;
        }

        public void Add(Attendee a)
        {
            _repository.Add(a);
        }

        public void Delete(Attendee a)
        {
            _repository.Delete(a);
        }

        public Attendee? FindById(int id)
        {
            return _repository.FindById(id);    
        }

        public List<Attendee> GetAll()
        {
            return _repository.GetAll();
        }

        public void Update(Attendee a)
        {
            _repository.Update(a);
        }
        public Attendee? FindByUsername(string username)
        {
            var attendee = _repository.GetAll();
            return attendee.FirstOrDefault(a => a.Username.ToLower() == username.ToLower());
        }
        public bool UsernameExists(string username)
        {
            var attendee= _repository.GetAll();
            return attendee.Any(a => a.Username.ToLower().Equals(username.ToLower()));
        }
    }
}
