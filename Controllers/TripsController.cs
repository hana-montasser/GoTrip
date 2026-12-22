using GoTrip.Data;
using GoTrip.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoTrip.Controllers
{
    public class TripsController : Controller
    {
        private readonly GoTripContext _db;

        public TripsController(GoTripContext db)
        {
            _db = db;
        }

        public IActionResult Plan()
        {
            ViewBag.Destinations = _db.Destinations.OrderBy(d => d.Name).ToList();
            return View();
        }

        [Authorize]
        public IActionResult Details(int id)
        {
            var userId = AuthHelper.GetUserId(HttpContext) ?? 0;
            var trip = _db.Trips
                .Include(t => t.Destination)
                .Include(t => t.Flight)
                .Include(t => t.Hotel)
                .Include(t => t.TripActivities)
                    .ThenInclude(a => a.Activity)
                .FirstOrDefault(t => t.Id == id && t.UserId == userId);

            if (trip == null)
            {
                return NotFound();
            }

            return View(trip);
        }
    }
}
