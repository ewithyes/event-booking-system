using EventBookingSystem.Core.Models;
using EventBookingSystem.Core.Services;

namespace EventBookingSystem.ConsoleApp.Menus
{
    public class MainMenu
    {
        private readonly Admin _admin;
        private readonly IAttendeeService _attendeeService;
        private readonly AdminMenu _adminMenu;
        private readonly AttendeeMenu _attendeeMenu;

        public MainMenu(Admin admin, IAttendeeService attendeeService, AdminMenu adminMenu, AttendeeMenu attendeeMenu)
        {
            _admin = admin;
            _attendeeService = attendeeService;
            _adminMenu = adminMenu;
            _attendeeMenu = attendeeMenu;
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("==================================");
                Console.WriteLine("       EVENT BOOKING SYSTEM");
                Console.WriteLine("==================================");
                Console.WriteLine();

                Console.WriteLine("1. Login");
                Console.WriteLine("2. Register as attendee");
                Console.WriteLine("0. Exit");

                Console.WriteLine();
                Console.Write("Choose an option: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Login();
                        break;

                    case "2":
                        Register();
                        break;

                    case "0":
                        return;

                    default:
                        ShowMessage("Invalid option.");
                        break;
                }
            }
        }

        private void Login()
        {
            Console.Clear();

            Console.WriteLine("=== LOGIN ===");
            Console.WriteLine();

            Console.Write("Username: ");
            var username = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(username))
            {
                ShowMessage("Username cannot be empty.");
                return;
            }

            if (_admin.Username.ToLower().Equals(username.ToLower()))
            {
                _adminMenu.Run(_admin);
                return;
            }

            var attendee = _attendeeService.FindByUsername(username);

            if (attendee == null)
            {
                ShowMessage("User was not found.");
                return;
            }

            _attendeeMenu.Run(attendee);
        }

        private void Register()
        {
            Console.Clear();

            Console.WriteLine("=== ATTENDEE REGISTRATION ===");
            Console.WriteLine();

            Console.Write("Name: ");
            var name = Console.ReadLine();

            Console.Write("Email: ");
            var email = Console.ReadLine();

            Console.Write("Username: ");
            var username = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(username))
            {
                ShowMessage("Username cannot be empty.");
                return;
            }

            if (_admin.Username.ToLower().Equals(username.ToLower()) || _attendeeService.UsernameExists(username))
            {
                ShowMessage("Username is already taken.");
                return;
            }

            try
            {
                var attendee = new Attendee(
                    0,
                    name ?? "",
                    email ?? "",
                    username
                );

                _attendeeService.Add(attendee);

                ShowMessage(
                    $"Registration successful. Welcome, {attendee.Name}!");
            }
            catch (ArgumentException ex)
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