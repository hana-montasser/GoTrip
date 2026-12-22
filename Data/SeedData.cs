using System.Text.Json;
using GoTrip.Models;

namespace GoTrip.Data
{
    // Fills the database from Data/seed.json the first time the app starts.
    public static class SeedData
    {
        public static void Initialize(GoTripContext db, IWebHostEnvironment env)
        {
            if (db.Destinations.Any())
            {
                return;
            }

            var path = Path.Combine(env.ContentRootPath, "Data", "seed.json");
            if (!File.Exists(path))
            {
                return;
            }

            var json = File.ReadAllText(path);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var seed = JsonSerializer.Deserialize<SeedFile>(json, options);
            if (seed == null || seed.destinations == null)
            {
                return;
            }

            foreach (var item in seed.destinations)
            {
                var destination = new Destination
                {
                    Id = item.id,
                    Name = item.name,
                    Country = item.country,
                    Region = item.region,
                    Type = item.type,
                    Budget = item.budget,
                    DailyBudget = item.dailyBudget,
                    ImageKey = item.image,
                    Description = item.description,
                    Highlights = item.highlights == null ? "" : string.Join("|", item.highlights)
                };
                db.Destinations.Add(destination);

                if (item.activities == null)
                {
                    continue;
                }

                foreach (var activity in item.activities)
                {
                    db.Activities.Add(new TravelActivity
                    {
                        Id = activity.id,
                        DestinationId = item.id,
                        Name = activity.name,
                        Category = activity.category,
                        Duration = activity.duration,
                        Price = activity.price,
                        Description = activity.description,
                        ImageKey = activity.image
                    });
                }
            }

            db.SaveChanges();

            if (seed.flights != null)
            {
                foreach (var flight in seed.flights)
                {
                    var destination = db.Destinations.Local.FirstOrDefault(d => d.Name == flight.to)
                        ?? db.Destinations.FirstOrDefault(d => d.Name == flight.to);
                    if (destination == null)
                    {
                        continue;
                    }

                    db.Flights.Add(new Flight
                    {
                        Id = flight.id,
                        DestinationId = destination.Id,
                        Airline = flight.airline,
                        Code = flight.code,
                        FromCity = flight.from,
                        ToCity = flight.to,
                        Depart = flight.depart,
                        Arrive = flight.arrive,
                        Duration = flight.duration,
                        Stops = flight.stops,
                        Price = flight.price,
                        ImageUrl = flight.image
                    });
                }
            }

            if (seed.hotels != null)
            {
                foreach (var hotel in seed.hotels)
                {
                    var destination = db.Destinations.Local.FirstOrDefault(d => d.Name == hotel.city)
                        ?? db.Destinations.FirstOrDefault(d => d.Name == hotel.city);
                    if (destination == null)
                    {
                        continue;
                    }

                    db.Hotels.Add(new Hotel
                    {
                        Id = hotel.id,
                        DestinationId = destination.Id,
                        Name = hotel.name,
                        City = hotel.city,
                        Stars = hotel.stars,
                        Price = hotel.price,
                        Rating = hotel.rating,
                        Tag = hotel.tag,
                        ImageUrl = hotel.image,
                        Features = hotel.features == null ? "" : string.Join(", ", hotel.features)
                    });
                }
            }

            db.SaveChanges();
        }

        private class SeedFile
        {
            public List<SeedDestination> destinations { get; set; }
            public List<SeedFlight> flights { get; set; }
            public List<SeedHotel> hotels { get; set; }
        }

        private class SeedDestination
        {
            public string id { get; set; }
            public string name { get; set; }
            public string country { get; set; }
            public string region { get; set; }
            public string type { get; set; }
            public string budget { get; set; }
            public int dailyBudget { get; set; }
            public string image { get; set; }
            public string description { get; set; }
            public List<string> highlights { get; set; }
            public List<SeedActivity> activities { get; set; }
        }

        private class SeedActivity
        {
            public string id { get; set; }
            public string name { get; set; }
            public string category { get; set; }
            public string duration { get; set; }
            public int price { get; set; }
            public string description { get; set; }
            public string image { get; set; }
        }

        private class SeedFlight
        {
            public string id { get; set; }
            public string airline { get; set; }
            public string code { get; set; }
            public string from { get; set; }
            public string to { get; set; }
            public string depart { get; set; }
            public string arrive { get; set; }
            public string duration { get; set; }
            public string stops { get; set; }
            public int price { get; set; }
            public string image { get; set; }
        }

        private class SeedHotel
        {
            public string id { get; set; }
            public string name { get; set; }
            public string city { get; set; }
            public int stars { get; set; }
            public int price { get; set; }
            public double rating { get; set; }
            public string tag { get; set; }
            public string image { get; set; }
            public List<string> features { get; set; }
        }
    }
}
