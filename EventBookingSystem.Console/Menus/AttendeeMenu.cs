using EventBookingSystem.Core.Data;
using EventBookingSystem.Core.Models;
using EventBookingSystem.Core.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.ConsoleApp.Menus
{
    public class AttendeeMenu
    {
        private readonly IConventionService _conventionService;
        private readonly IOrderService _orderService;
        private readonly DatabaseContext _context; //nisam implementirala repozitorij (i servis) za svaku klasu koja će se koristiti, pa je ovaj dio neophodan za db vezu

        public AttendeeMenu(IConventionService conventionService, IOrderService orderService, DatabaseContext context)
        {
            _conventionService = conventionService;
            _orderService = orderService;
            _context = context;
        }

        public void Run(Attendee attendee)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("==================================");
                Console.WriteLine("          ATTENDEE MENU");
                Console.WriteLine("==================================");
                Console.WriteLine($"Logged in as: {attendee.Name}");
                Console.WriteLine();

                Console.WriteLine("1. Browse conventions");
                Console.WriteLine("2. Book convention");
                Console.WriteLine("3. My orders");
                Console.WriteLine("4. Cancel order");
                Console.WriteLine("0. Logout");

                Console.WriteLine();
                Console.Write("Choose an option: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewConventions();
                        break;

                    case "2":
                        BookConvention(attendee);
                        break;

                    case "3":
                        ViewMyOrders(attendee);
                        break;

                    case "4":
                        CancelOrder(attendee);
                        break;

                    case "0":
                        return;

                    default:
                        ShowMessage("Invalid option.");
                        break;
                }
            }
        }

        private void ViewConventions()
        {
            Console.Clear();
            Console.WriteLine("=== AVAILABLE CONVENTIONS ===");
            Console.WriteLine();

            var conventions = _conventionService.GetAll();

            if (!conventions.Any())
            {
                Console.WriteLine("No conventions available.");
                Pause();
                return;
            }

            foreach (var convention in conventions)
            {
                Console.WriteLine(
                    $"{convention.Id} - {convention.Title} | " +
                    $"{convention.Location} | " +
                    $"{convention.StartDate:d} - {convention.EndDate:d}");
            }

            Pause();
        }

        private void BookConvention(Attendee attendee)
        {
            Console.Clear();
            Console.WriteLine("=== BOOK CONVENTION ===");
            Console.WriteLine();

            var conventions = _conventionService.GetAll();

            if (!conventions.Any())
            {
                ShowMessage("No conventions available.");
                return;
            }

            foreach (var c in conventions)
            {
                Console.WriteLine(
                    $"{c.Id} - {c.Title}");
            }

            Console.WriteLine();
            Console.Write("Convention ID: ");

            if (!int.TryParse(Console.ReadLine(), out var conventionId))
            {
                ShowMessage("Invalid convention ID.");
                return;
            }

            var convention =
                _conventionService.FindById(conventionId);

            if (convention == null)
            {
                ShowMessage("Convention was not found.");
                return;
            }

            var accessPass = SelectAccessPass(convention);

            var addOns = SelectAddOns(convention);

            try
            {
                var order = _orderService.CreateOrder(
                    attendee,
                    convention,
                    accessPass,
                    addOns
                );

                ShowMessage(
                    $"Order #{order.Id} created successfully. " +
                    $"Total: {order.TotalPrice:0.00}");
            }
            catch (InvalidOperationException ex)
            {
                ShowMessage($"Booking failed: {ex.Message}");
            }
        }

        private AccessPass? SelectAccessPass(Convention convention)
        {
            Console.Clear();

            Console.WriteLine($"=== PASSES - {convention.Title} ===");
            Console.WriteLine();

            var passes = _context.AccessPasses
                .Where(p => p.ConventionId == convention.Id)
                .ToList();

            if (!passes.Any())
            {
                Console.WriteLine("No access passes available.");
                Console.WriteLine();
                Console.WriteLine(
                    "You may still purchase a Send-In add-on.");
                Pause();

                return null;
            }

            foreach (var pass in passes)
            {
                Console.WriteLine(
                    $"{pass.Id} - {pass.Name} | " +
                    $"{pass.ValidFrom:d} - {pass.ValidUntil:d} | " +
                    $"{pass.GetPrice():0.00} | " +
                    $"Available: {pass.Capacity - pass.SoldCount}");
            }

            Console.WriteLine();
            Console.WriteLine(
                "Enter pass ID, or 0 to continue without a pass:");

            if (!int.TryParse(Console.ReadLine(), out var passId))
                return null;

            if (passId == 0)
                return null;

            var selectedPass =
                passes.FirstOrDefault(p => p.Id == passId);

            if (selectedPass == null)
            {
                ShowMessage("Pass was not found.");
                return null;
            }

            return selectedPass;
        }

        private List<AddOn> SelectAddOns(Convention convention)
        {
            Console.Clear();

            Console.WriteLine($"=== ADD-ONS - {convention.Title} ===");
            Console.WriteLine();

            var addOns = _context.AddOns
                .Include(a => a.Guest)
                .Where(a =>
                    a.Guest.ConventionId == convention.Id)
                .ToList();

            if (!addOns.Any())
            {
                Console.WriteLine("No add-ons available.");
                Pause();

                return new List<AddOn>();
            }

            foreach (var addOn in addOns)
            {
                var date =
                    addOn.Date.HasValue
                        ? addOn.Date.Value.ToString("d")
                        : "Send-In";

                Console.WriteLine(
                    $"{addOn.Id} - " +
                    $"{addOn.Guest.Name} | " +
                    $"{addOn.Type} | " +
                    $"{date} | " +
                    $"{addOn.Price:0.00} | " +
                    $"Available: {addOn.Capacity - addOn.BookedCount}");
            }

            Console.WriteLine();
            Console.WriteLine(
                "Enter add-on IDs separated by commas.");
            Console.WriteLine(
                "Press Enter if you do not want any add-ons.");

            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return new List<AddOn>();

            var selectedIds = input
                .Split(',')
                .Select(value => value.Trim())
                .Where(value => int.TryParse(value, out _))
                .Select(int.Parse)
                .Distinct()
                .ToList();

            return addOns
                .Where(a => selectedIds.Contains(a.Id))
                .ToList();
        }

        private void ViewMyOrders(Attendee attendee)
        {
            Console.Clear();

            Console.WriteLine("=== MY ORDERS ===");
            Console.WriteLine();

            var orders =
                _orderService.GetByAttendeeId(attendee.Id);

            if (!orders.Any())
            {
                Console.WriteLine("You do not have any orders.");
                Pause();
                return;
            }

            foreach (var order in orders)
            {
                Console.WriteLine(
                    $"Order #{order.Id} | " +
                    $"Convention ID: {order.ConventionId} | " +
                    $"Status: {order.Status} | " +
                    $"Total: {order.TotalPrice:0.00}");
            }

            Pause();
        }

        private void CancelOrder(Attendee attendee)
        {
            Console.Clear();

            Console.WriteLine("=== CANCEL ORDER ===");
            Console.WriteLine();

            var orders =
                _orderService.GetByAttendeeId(attendee.Id)
                    .Where(o =>
                        o.Status != Core.Enums.OrderStatus.Canceled)
                    .ToList();

            if (!orders.Any())
            {
                ShowMessage("You do not have any active orders.");
                return;
            }

            foreach (var o in orders)
            {
                Console.WriteLine(
                    $"{o.Id} - " +
                    $"Convention ID: {o.ConventionId} | " +
                    $"Total: {o.TotalPrice:0.00}");
            }

            Console.WriteLine();
            Console.Write("Order ID: ");

            if (!int.TryParse(Console.ReadLine(), out var orderId))
            {
                ShowMessage("Invalid order ID.");
                return;
            }

            var order =
                orders.FirstOrDefault(o => o.Id == orderId);

            if (order == null)
            {
                ShowMessage(
                    "You can only cancel one of your own active orders.");
                return;
            }

            try
            {
                _orderService.CancelOrder(orderId);

                ShowMessage(
                    $"Order #{orderId} was canceled.");
            }
            catch (InvalidOperationException ex)
            {
                ShowMessage(ex.Message);
            }
        }

        private void ShowMessage(string message)
        {
            Console.WriteLine();
            Console.WriteLine(message);
            Pause();
        }

        private void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}