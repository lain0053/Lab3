using Microsoft.AspNetCore.Mvc;
using Lab3.Models;

namespace Lab3.Controllers
{
    public class WorkshopsController : Controller
    {
        private static List<Rsvp> registrations = new List<Rsvp>
        {
            new Rsvp { FullName = "David Lainez", NeedsAccommodation = false, WorkshopTitle = "Routing Basics" },
            new Rsvp { FullName = "Gabriel Aguirre", NeedsAccommodation = true, WorkshopTitle = "EF Core Intro" },
            new Rsvp { FullName = "Mya Lagui", NeedsAccommodation = false, WorkshopTitle = "Razor Essentials" }
        };

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult RsvpForm()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Confirm(Rsvp model)
        {
            ViewData["Message"] = "Thanks for registering, {model.FullName}!";
            registrations.Add(model);
            return View(model);
        }

        public IActionResult Registrations()
        {
            return View(registrations);
        }
    }
}
