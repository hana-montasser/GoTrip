using System.Diagnostics;
using GoTrip.Data;
using GoTrip.Helpers;
using GoTrip.Models;
using Microsoft.AspNetCore.Mvc;

namespace GoTrip.Controllers
{
    public class HomeController : Controller
    {
        private readonly GoTripContext _db;

        public HomeController(GoTripContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var featured = _db.Destinations.Take(6).ToList();
            ViewBag.FavoriteIds = GetFavoriteIds();
            ViewBag.AllDestinations = _db.Destinations.OrderBy(d => d.Name).ToList();
            return View(featured);
        }

        public IActionResult About()
        {
            ViewBag.DestinationCount = _db.Destinations.Count();
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View(new ContactMessage());
        }

        [HttpPost]
        public IActionResult Contact(ContactMessage model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.CreatedAt = DateTime.Now;
            _db.ContactMessages.Add(model);
            _db.SaveChanges();
            TempData["Success"] = "Thank you. Your message was saved.";
            return RedirectToAction("Contact");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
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
