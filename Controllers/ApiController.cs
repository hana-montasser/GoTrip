using System.Xml.Linq;
using GoTrip.Data;
using GoTrip.Helpers;
using GoTrip.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoTrip.Controllers
{
    // JSON and XML endpoints used by the JavaScript pages.
    public class ApiController : Controller
    {
        private readonly GoTripContext _db;

        public ApiController(GoTripContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult DestinationsJson(string q, string type, string budget)
        {
            var userId = AuthHelper.GetUserId(HttpContext);
            var favoriteIds = userId == null
                ? new List<string>()
                : _db.Favorites
                    .Where(f => f.UserId == userId)
                    .Select(f => f.DestinationId)
                    .ToList();

            var items = FilterDestinations(q, type, budget)
                .Include(d => d.Activities)
                .OrderBy(d => d.Name)
                .ToList();

            return Json(items.Select(d => MapDestination(d, favoriteIds)));
        }

        [HttpGet]
        public IActionResult DestinationsXml()
        {
            var items = _db.Destinations.Include(d => d.Activities).OrderBy(d => d.Name).ToList();
            var root = new XElement("destinations",
                items.Select(d => new XElement("destination",
                    new XElement("id", d.Id),
                    new XElement("name", d.Name),
                    new XElement("country", d.Country),
                    new XElement("region", d.Region),
                    new XElement("type", d.Type),
                    new XElement("budget", d.Budget),
                    new XElement("dailyBudget", d.DailyBudget),
                    new XElement("image", d.ImageKey),
                    new XElement("description", d.Description),
                    new XElement("highlights", d.Highlights),
                    new XElement("activities",
                        d.Activities.Select(a => new XElement("activity",
                            new XElement("id", a.Id),
                            new XElement("name", a.Name),
                            new XElement("category", a.Category),
                            new XElement("duration", a.Duration),
                            new XElement("price", a.Price),
                            new XElement("description", a.Description),
                            new XElement("image", a.ImageKey)
                        ))
                    )
                )));

            return Content(new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root).ToString(), "application/xml");
        }

        [HttpGet]
        public IActionResult FlightsJson(string destinationId)
        {
            var flights = _db.Flights.AsQueryable();
            if (!string.IsNullOrWhiteSpace(destinationId))
            {
                flights = flights.Where(f => f.DestinationId == destinationId);
            }

            return Json(flights.OrderBy(f => f.Price).Select(f => new
            {
                f.Id,
                f.Airline,
                f.Code,
                from = f.FromCity,
                to = f.ToCity,
                f.Depart,
                f.Arrive,
                f.Duration,
                f.Stops,
                f.Price,
                image = f.ImageUrl,
                f.DestinationId
            }).ToList());
        }

        [HttpGet]
        public IActionResult HotelsJson(string destinationId)
        {
            var hotels = _db.Hotels.AsQueryable();
            if (!string.IsNullOrWhiteSpace(destinationId))
            {
                hotels = hotels.Where(h => h.DestinationId == destinationId);
            }

            return Json(hotels.OrderBy(h => h.Price).Select(h => new
            {
                h.Id,
                h.Name,
                h.City,
                h.Stars,
                h.Price,
                h.Rating,
                h.Tag,
                image = h.ImageUrl,
                features = h.Features,
                h.DestinationId
            }).ToList());
        }

        [HttpPost]
        public IActionResult Contact([FromBody] ContactMessage model)
        {
            if (model == null)
            {
                return BadRequest(new { ok = false, message = "Please fill in the form." });
            }

            if (!TryValidateModel(model))
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return BadRequest(new { ok = false, message = errors.FirstOrDefault() ?? "Please check the form.", errors });
            }

            model.Id = 0;
            model.CreatedAt = DateTime.Now;
            _db.ContactMessages.Add(model);
            _db.SaveChanges();
            return Json(new { ok = true, message = "Thank you. Your message was saved." });
        }

        [HttpPost]
        [Authorize]
        public IActionResult Favorite([FromBody] FavoriteRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.DestinationId))
            {
                return BadRequest(new { ok = false, message = "Missing destination." });
            }

            var destination = _db.Destinations.Find(request.DestinationId);
            if (destination == null)
            {
                return NotFound(new { ok = false, message = "Destination was not found." });
            }

            var userId = AuthHelper.GetUserId(HttpContext);
            if (userId == null)
            {
                return Unauthorized(new { ok = false, message = "Please log in with your Gmail account.", loginUrl = "/Account/Login" });
            }

            var existing = _db.Favorites.FirstOrDefault(f => f.UserId == userId && f.DestinationId == request.DestinationId);
            if (existing != null)
            {
                _db.Favorites.Remove(existing);
                _db.SaveChanges();
                return Json(new { ok = true, saved = false, message = "Removed from saved places." });
            }

            _db.Favorites.Add(new Favorite
            {
                UserId = userId.Value,
                DestinationId = request.DestinationId
            });
            _db.SaveChanges();
            return Json(new { ok = true, saved = true, message = "Added to your saved places." });
        }

        [HttpPost]
        [Authorize]
        public IActionResult SaveTrip([FromBody] TripPlanRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { ok = false, message = "Please complete the trip form." });
            }

            if (!TryValidateModel(request))
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(new { ok = false, message = errors.FirstOrDefault() ?? "Please check your trip details." });
            }

            if (request.EndDate < request.StartDate)
            {
                return BadRequest(new { ok = false, message = "The end date must be after the start date." });
            }

            var destination = _db.Destinations.Include(d => d.Activities).FirstOrDefault(d => d.Id == request.DestinationId);
            var flight = _db.Flights.FirstOrDefault(f => f.Id == request.FlightId);
            var hotel = _db.Hotels.FirstOrDefault(h => h.Id == request.HotelId);

            if (destination == null)
            {
                return BadRequest(new { ok = false, message = "Please choose a destination from the list." });
            }

            if (flight == null || flight.DestinationId != destination.Id)
            {
                return BadRequest(new { ok = false, message = "Please choose a flight for this destination." });
            }

            if (hotel == null || hotel.DestinationId != destination.Id)
            {
                return BadRequest(new { ok = false, message = "Please choose a hotel for this destination." });
            }

            var userId = AuthHelper.GetUserId(HttpContext);
            if (userId == null)
            {
                return Unauthorized(new { ok = false, message = "Please log in with your Gmail account.", loginUrl = "/Account/Login" });
            }

            var allowed = destination.Activities.Select(a => a.Id).ToHashSet();
            var trip = new Trip
            {
                UserId = userId.Value,
                DestinationId = destination.Id,
                FlightId = flight.Id,
                HotelId = hotel.Id,
                StartDate = request.StartDate.Value.Date,
                EndDate = request.EndDate.Value.Date,
                Travelers = request.Travelers,
                CreatedAt = DateTime.Now
            };

            if (request.Days != null)
            {
                foreach (var day in request.Days)
                {
                    if (day.ActivityIds == null)
                    {
                        continue;
                    }

                    foreach (var activityId in day.ActivityIds.Distinct())
                    {
                        if (!allowed.Contains(activityId))
                        {
                            return BadRequest(new { ok = false, message = "One of the activities does not belong to this destination." });
                        }

                        trip.TripActivities.Add(new TripActivity
                        {
                            ActivityId = activityId,
                            DayNumber = day.Day
                        });
                    }
                }
            }

            _db.Trips.Add(trip);
            _db.SaveChanges();
            return Json(new { ok = true, id = trip.Id, url = Url.Action("Details", "Trips", new { id = trip.Id }) });
        }

        private IQueryable<Destination> FilterDestinations(string q, string type, string budget)
        {
            var items = _db.Destinations.AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var text = q.Trim().ToLower();
                items = items.Where(d => d.Name.ToLower().Contains(text) || d.Country.ToLower().Contains(text));
            }

            if (!string.IsNullOrWhiteSpace(type))
            {
                items = items.Where(d => d.Type == type);
            }

            if (!string.IsNullOrWhiteSpace(budget))
            {
                items = items.Where(d => d.Budget == budget);
            }

            return items;
        }

        private static object MapDestination(Destination d, List<string> favoriteIds)
        {
            return new
            {
                d.Id,
                d.Name,
                d.Country,
                d.Region,
                d.Type,
                d.Budget,
                d.DailyBudget,
                image = d.ImageKey,
                d.Description,
                highlights = string.IsNullOrWhiteSpace(d.Highlights)
                    ? new string[0]
                    : d.Highlights.Split('|'),
                isFavorite = favoriteIds.Contains(d.Id),
                activities = d.Activities.Select(a => new
                {
                    a.Id,
                    a.Name,
                    a.Category,
                    a.Duration,
                    a.Price,
                    a.Description,
                    image = a.ImageKey
                })
            };
        }
    }
}
