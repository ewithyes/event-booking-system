using EventBookingSystem.Core.Data;
using EventBookingSystem.Core.Enums;
using EventBookingSystem.Core.Models;
using EventBookingSystem.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.ConsoleApp.Menus
{
    public class AdminMenu
    {
        private readonly IConventionService _conventionService;
        private readonly IGuestService _guestService;
        private readonly IOrderService _orderService;
        private readonly DatabaseContext _context; //nisam implementirala repozitorij i servis za svaku klasu koja će se koristiti, pa je ovaj dio neophodan za db vezu

        public AdminMenu(IConventionService conventionService, IGuestService guestService, IOrderService orderService, DatabaseContext context)
        {
            _conventionService = conventionService;
            _guestService = guestService;
            _orderService = orderService;
            _context = context;
        }

        public void Run(User admin)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("==================================");
                Console.WriteLine("            ADMIN MENU");
                Console.WriteLine("==================================");
                Console.WriteLine($"Logged in as: {admin.Name}");
                Console.WriteLine();

                Console.WriteLine("1. View conventions");
                Console.WriteLine("2. Create convention");
                Console.WriteLine("3. Add guest to convention");
                Console.WriteLine("4. Configure access pass");
                Console.WriteLine("5. Configure guest add-on");
                Console.WriteLine("6. View all orders");
                Console.WriteLine("7. Convention statistics");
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
                        CreateConvention();
                        break;

                    case "3":
                        AddGuest();
                        break;

                    case "4":
                        ConfigureAccessPass();
                        break;

                    case "5":
                        ConfigureAddOn();
                        break;

                    case "6":
                        ViewOrders();
                        break;

                    case "7":
                        ViewConventionStatistics();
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
            Console.WriteLine("=== CONVENTIONS ===");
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
                Console.WriteLine(convention);
            }

            Pause();
        }

        private void CreateConvention()
        {
            Console.Clear();
            Console.WriteLine("=== CREATE CONVENTION ===");
            Console.WriteLine();

            Console.Write("Title: ");
            var title = Console.ReadLine();

            Console.Write("Location: ");
            var location = Console.ReadLine();

            Console.Write("Start date (yyyy-MM-dd): ");
            var startInput = Console.ReadLine();

            Console.Write("End date (yyyy-MM-dd): ");
            var endInput = Console.ReadLine();

            Console.Write("Capacity: ");
            var capacityInput = Console.ReadLine();

            if (!DateTime.TryParse(startInput, out var startDate) ||
                !DateTime.TryParse(endInput, out var endDate) ||
                !int.TryParse(capacityInput, out var capacity))
            {
                ShowMessage("Invalid input.");
                return;
            }

            try
            {
                var convention = new Convention(
                    title ?? "",
                    location ?? "",
                    startDate,
                    endDate,
                    capacity
                );

                _conventionService.Add(convention);

                ShowMessage(
                    $"Convention '{convention.Title}' was created successfully.");
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message);
            }
        }

        private void AddGuest()
        {
            Console.Clear();
            Console.WriteLine("=== ADD GUEST ===");
            Console.WriteLine();

            var conventions = _conventionService.GetAll();

            if (!conventions.Any())
            {
                ShowMessage(
                    "A convention must exist before a guest can be added.");
                return;
            }

            foreach (var convention in conventions)
            {
                Console.WriteLine(
                    $"{convention.Id} - {convention.Title}");
            }

            Console.WriteLine();
            Console.Write("Convention ID: ");

            if (!int.TryParse(Console.ReadLine(), out var conventionId))
            {
                ShowMessage("Invalid convention ID.");
                return;
            }

            var conventionToUpdate =
                _conventionService.FindById(conventionId);

            if (conventionToUpdate == null)
            {
                ShowMessage("Convention was not found.");
                return;
            }

            Console.Write("Guest name: ");
            var name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowMessage("Guest name cannot be empty.");
                return;
            }

            var guest = new Guest
            {
                Name = name,
                ConventionId = conventionToUpdate.Id,
                Convention = conventionToUpdate
            };

            _guestService.Add(guest);

            ShowMessage(
                $"{guest.Name} was added to {conventionToUpdate.Title}.");
        }
        private void ConfigureAccessPass()
        {
            Console.Clear();

            Console.WriteLine("=== CONFIGURE ACCESS PASS ===");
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
                    $"{c.Id} - {c.Title} | " +
                    $"{c.StartDate:d} - {c.EndDate:d}");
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

            Console.WriteLine();
            Console.WriteLine("Pass type:");
            Console.WriteLine("1. General");
            Console.WriteLine("2. Standard");
            Console.WriteLine("3. VIP");

            Console.Write("Choose pass type: ");
            var typeChoice = Console.ReadLine();

            Console.Write("Base price: ");

            if (!double.TryParse(Console.ReadLine(), out var basePrice))
            {
                ShowMessage("Invalid price.");
                return;
            }

            Console.Write(
                $"Valid from ({convention.StartDate:yyyy-MM-dd} - " +
                $"{convention.EndDate:yyyy-MM-dd}): ");

            if (!DateTime.TryParse(
                Console.ReadLine(),
                out var validFrom))
            {
                ShowMessage("Invalid start date.");
                return;
            }

            Console.Write(
                $"Valid until ({convention.StartDate:yyyy-MM-dd} - " +
                $"{convention.EndDate:yyyy-MM-dd}): ");

            if (!DateTime.TryParse(
                Console.ReadLine(),
                out var validUntil))
            {
                ShowMessage("Invalid end date.");
                return;
            }

            Console.Write("Capacity: ");

            if (!int.TryParse(Console.ReadLine(), out var capacity))
            {
                ShowMessage("Invalid capacity.");
                return;
            }

            if (validFrom.Date < convention.StartDate.Date ||
                validUntil.Date > convention.EndDate.Date)
            {
                ShowMessage(
                    "Pass validity must be within convention dates.");
                return;
            }

            try
            {
                AccessPass pass;

                switch (typeChoice)
                {
                    case "1":
                        pass = new GeneralPass(
                            0,
                            basePrice,
                            validFrom,
                            validUntil,
                            capacity
                        );
                        break;

                    case "2":
                        pass = new StandardPass(
                            0,
                            basePrice,
                            validFrom,
                            validUntil,
                            capacity
                        );
                        break;

                    case "3":
                        pass = new VIPPass(
                            0,
                            basePrice,
                            validFrom,
                            validUntil,
                            capacity
                        );
                        break;

                    default:
                        ShowMessage("Invalid pass type.");
                        return;
                }

                pass.Convention = convention;
                pass.ConventionId = convention.Id;

                _context.AccessPasses.Add(pass);
                _context.SaveChanges();

                ShowMessage(
                    $"{pass.Name} added successfully. " +
                    $"Final price: {pass.GetPrice():0.00}");
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message);
            }
        }
        private void ConfigureAddOn()
        {
            Console.Clear();

            Console.WriteLine("=== CONFIGURE GUEST ADD-ON ===");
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

            var guests =
                _guestService
                    .GetGuestsByConvention(conventionId)
                    .ToList();

            if (!guests.Any())
            {
                ShowMessage(
                    "This convention does not have any guests.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Guests:");

            foreach (var guest in guests)
            {
                Console.WriteLine(
                    $"{guest.Id} - {guest.Name}");
            }

            Console.WriteLine();
            Console.Write("Guest ID: ");

            if (!int.TryParse(Console.ReadLine(), out var guestId))
            {
                ShowMessage("Invalid guest ID.");
                return;
            }

            var selectedGuest =
                guests.FirstOrDefault(g => g.Id == guestId);

            if (selectedGuest == null)
            {
                ShowMessage(
                    "Selected guest does not belong to this convention.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Add-on type:");
            Console.WriteLine("1. Photograph");
            Console.WriteLine("2. Autograph");
            Console.WriteLine("3. Meet & Greet");
            Console.WriteLine("4. Send-In");

            Console.Write("Choose add-on type: ");
            var typeChoice = Console.ReadLine();

            AddOnType type;

            switch (typeChoice)
            {
                case "1":
                    type = AddOnType.Photograph;
                    break;

                case "2":
                    type = AddOnType.Autograph;
                    break;

                case "3":
                    type = AddOnType.Meetup;
                    break;

                case "4":
                    type = AddOnType.SendIn;
                    break;

                default:
                    ShowMessage("Invalid add-on type.");
                    return;
            }

            Console.Write("Price: ");

            if (!double.TryParse(Console.ReadLine(), out var price))
            {
                ShowMessage("Invalid price.");
                return;
            }

            DateTime? date = null;

            if (type != AddOnType.SendIn)
            {
                Console.Write(
                    $"Date ({convention.StartDate:yyyy-MM-dd} - " +
                    $"{convention.EndDate:yyyy-MM-dd}): ");

                if (!DateTime.TryParse(
                    Console.ReadLine(),
                    out var parsedDate))
                {
                    ShowMessage("Invalid date.");
                    return;
                }

                if (parsedDate.Date < convention.StartDate.Date ||
                    parsedDate.Date > convention.EndDate.Date)
                {
                    ShowMessage(
                        "Add-on date must be within convention dates.");
                    return;
                }

                date = parsedDate;
            }

            Console.Write("Capacity: ");

            if (!int.TryParse(Console.ReadLine(), out var capacity))
            {
                ShowMessage("Invalid capacity.");
                return;
            }

            try
            {
                var addOn = new AddOn(
                    type,
                    price,
                    date,
                    capacity
                );

                addOn.Guest = selectedGuest;
                addOn.GuestId = selectedGuest.Id;

                _context.AddOns.Add(addOn);
                _context.SaveChanges();

                ShowMessage(
                    $"{type} add-on added for {selectedGuest.Name}.");
            }
            catch (ArgumentException ex)
            {
                ShowMessage(ex.Message);
            }
        }
        private void ViewOrders()
        {
            Console.Clear();
            Console.WriteLine("=== ALL ORDERS ===");
            Console.WriteLine();

            var orders = _orderService.GetAll();

            if (!orders.Any())
            {
                Console.WriteLine("No orders found.");
                Pause();
                return;
            }

            foreach (var order in orders)
            {
                Console.WriteLine(
                    $"Order #{order.Id} | " +
                    $"Attendee ID: {order.AttendeeId} | " +
                    $"Convention ID: {order.ConventionId} | " +
                    $"Status: {order.Status} | " +
                    $"Total: {order.TotalPrice:0.00}");
            }

            Pause();
        }

        private void ViewConventionStatistics()
        {
            Console.Clear();
            Console.WriteLine("=== CONVENTION STATISTICS ===");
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

            Console.WriteLine();
            Console.WriteLine($"Convention: {convention.Title}");

            Console.WriteLine(
                $"Revenue: {_conventionService.GetRevenue(conventionId):0.00}");

            Console.WriteLine(
                $"Available capacity: " +
                $"{_conventionService.GetAvailableCapacity(conventionId)}");

            var mostPopularGuest =
                _conventionService.GetMostPopularGuest(conventionId);

            Console.WriteLine(
                mostPopularGuest == null
                    ? "Most popular guest: No bookings yet"
                    : $"Most popular guest: {mostPopularGuest.Name}");

            Pause();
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
