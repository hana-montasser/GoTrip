using GoTrip.Data;
using GoTrip.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoTrip.Controllers
{
    [Authorize]
    public class FavoritesController : Controller
    {
        private readonly GoTripContext _db;

        public FavoritesController(GoTripContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var userId = AuthHelper.GetUserId(HttpContext) ?? 0;
            var saved = _db.Favorites
                .Include(f => f.Destination)
                .Where(f => f.UserId == userId)
                .Select(f => f.Destination)
                .ToList();

            ViewBag.FavoriteIds = saved.Select(d => d.Id).ToHashSet();
            ViewBag.Trips = _db.Trips
                .Include(t => t.Destination)
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToList();
            return View(saved);
        }
    }
}
