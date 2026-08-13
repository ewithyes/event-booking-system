using EventBookingSystem.Core.Models;
using EventBookingSystem.Core.Services;

namespace EventBookingSystem.ConsoleApp.Data
{
    public static class DemoData
    {
        public static Admin CreateDefaultAdmin()
        {
            return new Admin(0, "System Admin", "admin@comiccon.com","admin");
        }
        public static void SeedDemoAttendee(IAttendeeService attendeeService)
        {

            const string demoUsername = "demo";

            if (attendeeService.UsernameExists(demoUsername))
            {
                return;
            }

            var demoAttendee = new Attendee(
                0,
                "Demo Attendee",
                "demo@comiccon.com",
                demoUsername
            );

            attendeeService.Add(demoAttendee);
        }
    }
}