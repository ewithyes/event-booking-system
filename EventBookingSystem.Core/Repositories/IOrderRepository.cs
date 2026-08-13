using EventBookingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Repositories
{
    public interface IOrderRepository
    {
        void Add(Order o);
        void Delete(Order o);
        void Update(Order o);
        List<Order>? GetAll();
        Order? FindById(int id);
    }
}
