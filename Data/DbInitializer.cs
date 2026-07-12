using Lab3.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab3.Data

{
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context)
        {
            context.Database.Migrate();

            if (context.Rsvps.Any())
            {
                return;
            }

            var registrations = new Rsvp[]
            {
                new Rsvp { FullName = "David Lainez", NeedsAccommodation = false, WorkshopTitle = "Routing Basics" },
                new Rsvp { FullName = "Gabriel Aguirre", NeedsAccommodation = true, WorkshopTitle = "EF Core Intro" },
                new Rsvp { FullName = "Mya Lagui", NeedsAccommodation = false, WorkshopTitle = "Razor Essentials" }
            };

            context.Rsvps.AddRange(registrations);
            context.SaveChanges();
        }
    }
}
