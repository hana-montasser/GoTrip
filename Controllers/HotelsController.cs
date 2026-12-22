using GoTrip.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoTrip.Controllers
{
    public class HotelsController : Controller
    {
        private readonly GoTripContext _db;

        public HotelsController(GoTripContext db)
        {
            _db = db;
        }

        public IActionResult Index(string destinationId)
        {
            var hotels = _db.Hotels.Include(h => h.Destination).AsQueryable();
            if (!string.IsNullOrWhiteSpace(destinationId))
            {
                hotels = hotels.Where(h => h.DestinationId == destinationId);
            }

            ViewBag.DestinationId = destinationId ?? "";
            ViewBag.Destinations = _db.Destinations.OrderBy(d => d.Name).ToList();
            return View(hotels.OrderBy(h => h.City).ThenBy(h => h.Price).ToList());
        }

        public IActionResult Details(string id)
        {
            var hotel = _db.Hotels.Include(h => h.Destination).FirstOrDefault(h => h.Id == id);
            if (hotel == null)
            {
                return NotFound();
            }

            return View(hotel);
        }
    }
}
