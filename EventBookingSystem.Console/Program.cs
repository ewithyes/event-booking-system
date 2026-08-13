using EventBookingSystem.ConsoleApp.Menus;
using EventBookingSystem.Core.Data;
using EventBookingSystem.Core.Models;
using EventBookingSystem.Core.Repositories;
using EventBookingSystem.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using EventBookingSystem.ConsoleApp.Data;

internal class Program
{
    public static void Main(string[] args)
    {
        var serviceProvider = new ServiceCollection()
            .AddDbContext<DatabaseContext>()

            .AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>))

            .AddScoped<IConventionRepository, ConventionRepository>()
            .AddScoped<IGuestRepository, GuestRepository>()
            .AddScoped<IAttendeeRepository, AttendeeRepository>()
            .AddScoped<IOrderRepository, OrderRepository>()

            .AddScoped<IConventionService, ConventionService>()
            .AddScoped<IGuestService, GuestService>()
            .AddScoped<IAttendeeService, AttendeeService>()
            .AddScoped<IOrderService, OrderService>()

            .BuildServiceProvider();

        // automatska migracija,,, ai-generated - nisam se prije susrela sa ovim 
        using (var scope = serviceProvider.CreateScope())
        {
            var context = scope.ServiceProvider
                .GetRequiredService<DatabaseContext>();

            context.Database.Migrate();
        }

        var attendeeService = serviceProvider.GetRequiredService<IAttendeeService>();

        DemoData.SeedDemoAttendee(attendeeService);
        var admin = DemoData.CreateDefaultAdmin();

        var adminMenu = new AdminMenu(
            serviceProvider.GetRequiredService<IConventionService>(),
            serviceProvider.GetRequiredService<IGuestService>(),
            serviceProvider.GetRequiredService<IOrderService>(),
            serviceProvider.GetRequiredService<DatabaseContext>());

        var attendeeMenu = new AttendeeMenu(
            serviceProvider.GetRequiredService<IConventionService>(),
            serviceProvider.GetRequiredService<IOrderService>(),
            serviceProvider.GetRequiredService<DatabaseContext>());

        var mainMenu = new MainMenu(admin, attendeeService, adminMenu, attendeeMenu);

        mainMenu.Run();
    }
}