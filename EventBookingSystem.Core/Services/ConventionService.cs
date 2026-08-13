using EventBookingSystem.Core.Enums;
using EventBookingSystem.Core.Models;
using EventBookingSystem.Core.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Services
{
    public class ConventionService : IConventionService
    {
        private readonly IConventionRepository _repository;
        private readonly IOrderRepository _orderRepository;
        public ConventionService(IConventionRepository repository, IOrderRepository orderRepository)
        {
            _repository = repository;
            _orderRepository = orderRepository;
        }

        public void Add(Convention c)
        {
            _repository.Add(c);
        }

        public void Delete(Convention c)
        {
            _repository.Delete(c);
        }

        public IEnumerable<Convention> FilterByDuration(int duration)
        {
            if (duration<=0)
            {
                throw new ArgumentException("Duration must be greater than zero.");
            }
            var conventions = _repository.GetAll();
            return conventions.Where(c=>c.GetDuration() == duration);

        }

        public IEnumerable<Convention> FilterByLocation(string location)
        {
            if (string.IsNullOrWhiteSpace(location))
            {
                return new List<Convention>();
            }
            var conventions = _repository.GetAll();
            return conventions.Where(c=>c.Location.ToLower() == location.ToLower());

        }

        public Convention? FindById(int id)
        {
            return _repository.FindById(id);
        }

        public List<Convention> GetAll()
        {
            return _repository.GetAll();    
        }

        public IEnumerable<Convention> Search(string word)
        {
            if (string.IsNullOrWhiteSpace(word))
            {
                return new List<Convention>();
            }
            var conventions = _repository.GetAll();
            return conventions.Where(c=>c.Title.ToLower().Contains(word.ToLower()));
        }

        public void Update(Convention c)
        {
            _repository.Update(c);
        }
        public int GetAvailableCapacity(int id)
        {
            var convention = _repository.FindById(id);
            if (convention == null)
            {
                throw new InvalidOperationException($"Convention with ID {id} was not found.");
            }
            int taken = _orderRepository.GetAll().Count(o=>o.ConventionId == id && o.Status != Enums.OrderStatus.Canceled);
            return convention.Capacity - taken;
        }

        public Guest? GetMostPopularGuest(int id)
        {
            var convention = _repository.FindById(id);
            if (convention == null)
            {
                throw new InvalidOperationException(
                    $"Convention with ID {id} was not found.");
            }
            return convention.Guests.Where(g=>g.AddOns.Sum(a=>a.BookedCount)>0).OrderByDescending(g=>g.AddOns.Sum(a=>a.BookedCount)).FirstOrDefault();
                
        }
        public double GetRevenue(int id)
        {
            var convention = _repository.FindById(id);
            if (convention == null)
            {
                throw new InvalidOperationException($"Convention with ID {id} was not found.");
            }
            return _orderRepository.GetAll().Where(o => o.ConventionId == id && o.Status == OrderStatus.Confirmed).Sum(o => o.TotalPrice);
        }
        public List<Convention> GetAllWithGuests()
        {
            return _repository.GetAllWithGuests();
        }
    }
}
