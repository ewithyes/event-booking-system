using EventBookingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Services
{
    public interface IAttendeeService 
    {
        void Add(Attendee a);
        void Delete(Attendee a);
        List<Attendee> GetAll();
        void Update(Attendee a);
        Attendee? FindById(int id);
        Attendee? FindByUsername(string username);
        bool UsernameExists(string username);
    }
}
