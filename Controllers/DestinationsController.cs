using GoTrip.Data;
using GoTrip.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoTrip.Controllers
{
    public class DestinationsController : Controller
    {
        private readonly GoTripContext _db;

        public DestinationsController(GoTripContext db)
        {
            _db = db;
        }

        public IActionResult Index(string q, string type, string budget)
        {
            var items = _db.Destinations.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var text = q.Trim().ToLower();
                items = items.Where(d =>
                    d.Name.ToLower().Contains(text) ||
                    d.Country.ToLower().Contains(text));
            }

            if (!string.IsNullOrWhiteSpace(type))
            {
                items = items.Where(d => d.Type == type);
            }

            if (!string.IsNullOrWhiteSpace(budget))
            {
                items = items.Where(d => d.Budget == budget);
            }

            ViewBag.Query = q ?? "";
            ViewBag.Type = type ?? "";
            ViewBag.Budget = budget ?? "";
            ViewBag.FavoriteIds = GetFavoriteIds();
            return View(items.OrderBy(d => d.Name).ToList());
        }

        public IActionResult Details(string id)
        {
            var item = _db.Destinations
                .Include(d => d.Activities)
                .FirstOrDefault(d => d.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            ViewBag.FavoriteIds = GetFavoriteIds();
            ViewBag.IsFavorite = ((HashSet<string>)ViewBag.FavoriteIds).Contains(item.Id);
            ViewBag.Flights = _db.Flights.Where(f => f.DestinationId == item.Id).ToList();
            ViewBag.Hotels = _db.Hotels.Where(h => h.DestinationId == item.Id).ToList();
            return View(item);
        }

        private HashSet<string> GetFavoriteIds()
        {
            var userId = AuthHelper.GetUserId(HttpContext);
            if (userId == null)
            {
                return new HashSet<string>();
            }

            return _db.Favorites
                .Where(f => f.UserId == userId)
                .Select(f => f.DestinationId)
                .ToHashSet();
        }
    }
}
