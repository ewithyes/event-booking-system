using EventBookingSystem.Core.Enums;
using EventBookingSystem.Core.Models;
using EventBookingSystem.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;

        public OrderService(IOrderRepository repository)
        {
            _repository = repository;
        }

        public void Add(Order o)
        {
            _repository.Add(o);
        }
        public void Delete(Order o)
        {
            _repository.Delete(o);
        }

        public Order? FindById(int id)
        {
            return _repository.FindById(id);
        }

        public List<Order> GetAll()
        {
            return _repository.GetAll();
        }
        public void Update(Order o)
        {
            _repository.Update(o);
        }

        public List<Order> GetByAttendeeId(int attendeeId)
        {
            var orders = _repository.GetAll();
            return orders.Where(o => o.AttendeeId == attendeeId).ToList();
        }

        public List<Order> GetByConventionId(int conventionId)
        {
            var orders = _repository.GetAll();
            return orders.Where(o => o.ConventionId == conventionId).ToList();
        }

        public Order CreateOrder(Attendee attendee, Convention convention, AccessPass? accessPass, List<AddOn> addOns)
        {
            if (attendee == null)
            {
                throw new ArgumentNullException(nameof(attendee));
            }
            if (convention == null)
            {
                throw new ArgumentNullException(nameof(convention));
            }
            if (addOns == null)
            {
                addOns = new List<AddOn>();
            }

            ValidateOrder(convention, accessPass, addOns);

            var reservedAddOns = new List<AddOn>();
            bool passReserved = false;

            try
            {
                if (accessPass != null)
                {
                    accessPass.Reserve();
                    passReserved = true;
                }

                foreach (var addOn in addOns)
                {
                    addOn.Reserve();
                    reservedAddOns.Add(addOn);
                }

                var order = new Order
                {
                    Attendee = attendee,
                    AttendeeId = attendee.Id,
                    Convention = convention,
                    ConventionId = convention.Id,
                    AccessPass = accessPass,
                    AccessPassId = accessPass?.Id,
                    AddOns = addOns,
                    CreatedAt = DateTime.Now,
                    Status = OrderStatus.Confirmed
                };

                _repository.Add(order);
                return order;
            }
            catch
            {
                if (passReserved)
                {
                    accessPass!.Release();
                }
                foreach (var addOn in reservedAddOns)
                {
                    addOn.Release();
                }
                throw;
            }
        }

        private void ValidateOrder(Convention convention, AccessPass? accessPass, List<AddOn> addOns)
        {
            if (accessPass == null && addOns.Count == 0)
            {
                throw new InvalidOperationException("Order must contain an access pass or at least one add-on.");
            }
            if (accessPass == null && addOns.Any(a=>!a.CanBePurchasedWithoutPass()))
            {
                throw new InvalidOperationException("Selected add-ons require an access pass.");
            }
            if (accessPass != null && accessPass.ConventionId != convention.Id)
            {
                throw new InvalidOperationException("Selected access pass does not belong to this convention.");
            }
            if (addOns.GroupBy(a => a.Id).Any(group => group.Count() > 1))
            {
                throw new InvalidOperationException("The same add-on cannot be added more than once to an order.");
            }
            if (accessPass != null && (accessPass.ValidFrom.Date < convention.StartDate.Date || accessPass.ValidUntil.Date > convention.EndDate.Date))
            {
                throw new InvalidOperationException("Access pass validity period must be within the convention dates.");
            }
            foreach (var addOn in addOns)
            {
                if (addOn.GuestId <= 0)
                {
                    throw new InvalidOperationException("Every add-on must belong to a guest.");
                }
                if (addOn.Guest != null && addOn.Guest.ConventionId != convention.Id)
                {
                    throw new InvalidOperationException("Selected add-on does not belong to this convention.");
                }
                if (accessPass != null && !IsDateCompatible(accessPass, addOn))
                {
                    throw new InvalidOperationException("Selected add-on date is not covered by this pass.");
                }
                if (addOn.Date != null && (addOn.Date.Value.Date < convention.StartDate.Date || addOn.Date.Value.Date > convention.EndDate.Date))
                {
                    throw new InvalidOperationException("Add-on date must be within the convention dates.");
                }
            }
        }
        private bool IsDateCompatible(AccessPass accessPass, AddOn addOn)
        {
            if (addOn.CanBePurchasedWithoutPass())
            {
                return true;
            }

            if (addOn.Date == null)
            {
                return false;
            }

            return accessPass.IsValidOn(addOn.Date.Value);
        }
        public void CancelOrder(int id)
        {
            var order = _repository.FindById(id);

            if (order == null)
            {
                throw new InvalidOperationException($"Order with ID {id} was not found.");
            }
            if (order.Status == OrderStatus.Canceled)
            {
                throw new InvalidOperationException("Order is already canceled.");
            }

            order.AccessPass?.Release();

            foreach (var addOn in order.AddOns)
            {
                addOn.Release();
            }

            order.Status = OrderStatus.Canceled;

            _repository.Update(order);
        }
        public int GetOrderCountByStatus(int conventionId, OrderStatus status)
        {
            var orders = _repository.GetAll();
            return orders.Count(o =>o.ConventionId == conventionId && o.Status == status);
        }

    }
}
