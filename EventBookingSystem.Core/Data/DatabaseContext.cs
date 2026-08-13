using EventBookingSystem.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBookingSystem.Core.Data
{
        public class DatabaseContext : DbContext
        {
            public DbSet<Convention> Conventions { get; set; }
            public DbSet<Guest> Guests { get; set; }
            public DbSet<Attendee> Attendees { get; set; }
            public DbSet<Order> Orders {  get; set; }
            public DbSet<AccessPass> AccessPasses {  get; set; }
            public DbSet<AddOn> AddOns { get; set; }

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                var dbPath = Path.Combine(AppContext.BaseDirectory, "database.db");
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<Guest>().HasOne(g => g.Convention).WithMany(c=>c.Guests).HasForeignKey(g=>g.ConventionId);
                modelBuilder.Entity<AccessPass>().HasOne(p => p.Convention).WithMany(c => c.AccessPasses).HasForeignKey(p => p.ConventionId);
                modelBuilder.Entity<Order>().HasOne(o => o.Convention).WithMany(c=>c.Orders).HasForeignKey(o=>o.ConventionId);
                modelBuilder.Entity<Order>().HasOne(o => o.Attendee).WithMany(a => a.Orders).HasForeignKey(o => o.AttendeeId);
                modelBuilder.Entity<Order>().HasOne(o => o.AccessPass).WithMany().HasForeignKey(o=>o.AccessPassId).IsRequired(false);
                modelBuilder.Entity<AddOn>().HasOne(a => a.Guest).WithMany(g => g.AddOns).HasForeignKey(a => a.GuestId);
                modelBuilder.Entity<Order>().HasMany(o => o.AddOns).WithMany();

            modelBuilder.Entity<AccessPass>()
               .HasDiscriminator<string>("PassType")
               .HasValue<GeneralPass>("General")
               .HasValue<StandardPass>("Standard")
               .HasValue<VIPPass>("VIP");

            base.OnModelCreating(modelBuilder);
             }
        }
    }

