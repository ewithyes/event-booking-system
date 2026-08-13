using EventBookingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IGenericRepository<Order> _genericRepository;
        public OrderRepository(IGenericRepository<Order> genericRepository)
        {
            _genericRepository = genericRepository;
        }

        public void Add(Order o)
        {
            _genericRepository.Add(o);
        }

        public void Delete(Order o)
        {
            _genericRepository.Delete(o);
        }

        public Order? FindById(int id)
        {
            return _genericRepository.FindById(id);                 
        }

        public List<Order>? GetAll()
        {
            return _genericRepository.GetAll();
        }

        public void Update(Order o)
        {
            _genericRepository.Update(o);
        }
    }
}
