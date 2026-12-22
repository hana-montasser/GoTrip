using GoTrip.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoTrip.Controllers
{
    public class FlightsController : Controller
    {
        private readonly GoTripContext _db;

        public FlightsController(GoTripContext db)
        {
            _db = db;
        }

        public IActionResult Index(string destinationId)
        {
            var flights = _db.Flights.Include(f => f.Destination).AsQueryable();
            if (!string.IsNullOrWhiteSpace(destinationId))
            {
                flights = flights.Where(f => f.DestinationId == destinationId);
            }

            ViewBag.DestinationId = destinationId ?? "";
            ViewBag.Destinations = _db.Destinations.OrderBy(d => d.Name).ToList();
            return View(flights.OrderBy(f => f.ToCity).ThenBy(f => f.Price).ToList());
        }
    }
}
