using EventBookingSystem.Core.Enums;
using EventBookingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Services
{
    public interface IOrderService
    {
        void Add(Order o);
        void Delete(Order o);
        void Update(Order o);
        List<Order> GetAll();
        Order? FindById(int id);
        Order CreateOrder(Attendee attendee, Convention convention, AccessPass? accessPass, List<AddOn> addOns);
        void CancelOrder(int id);
        List<Order> GetByAttendeeId(int attendeeId);
        List<Order> GetByConventionId(int conventionId);
        int GetOrderCountByStatus(int conventionId, OrderStatus status);
    }
}
