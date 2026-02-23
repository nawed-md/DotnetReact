using Domain;

namespace Persistence;

public class DbInitializer
{
    public static async Task SeedData(AppDbContext context)
    {
        if (context.Activities.Any()) return;

        var activities = new List<Activity>
        {
            new() {
                Title = "Past Activity 1",
                Date = DateTime.Now.AddMonths(-2),
                Description = "Activity 2 months ago",
                Category = "drinks",
                City = "London",
                Venue = "The Lamb and Flag, 33, Rose Street, Seven Dials, Covent Garden, London WC2 1EN, United Kingdom",
                Latitude = 51.51171665,
                Longitude = -0.1256611057818921,
            },
            new() {
                Title = "Past Activity 2",
                Date = DateTime.Now.AddMonths(-1),
                Description = "Activity 1 month ago",
                Category = "culture",
                City = "Paris",
                Venue = "The Louvre, Rue de Rivoli, Paris, France",
                Latitude = 48.8606111,
                Longitude = 2.337644,
            },
            new() {
                Title = "Future Activity 1",
                Date = DateTime.Now.AddMonths(1),
                Description = "Activity 1 month in future",
                Category = "music",
                City = "London",
                Venue = "O2 Arena, Peninsula Square, London, United Kingdom",
                Latitude = 51.503038,
                Longitude = 0.003154,
            },
            new() {
                Title = "Future Activity 2",
                Date = DateTime.Now.AddMonths(2),
                Description = "Activity 2 months in future",
                Category = "food",
                City = "Rome",
                Venue = "Piazza Navona, Rome, Italy",
                Latitude = 41.899167,
                Longitude = 12.473333,
            },
            new() {
                Title = "Future Activity 3",
                Date = DateTime.Now.AddMonths(3),
                Description = "Activity 3 months in future",
                Category = "drinks",
                City = "Madrid",
                Venue = "Puerta del Sol, Madrid, Spain",
                Latitude = 40.416775,
                Longitude = -3.703790,
            },
            new() {
                Title = "Future Activity 4",
                Date = DateTime.Now.AddMonths(4),
                Description = "Activity 4 months in future",
                Category = "culture",
                City = "Berlin",
                Venue = "Brandenburg Gate, Pariser Platz, Berlin, Germany",
                Latitude = 52.516275,
                Longitude = 13.377704,
            },
            new() {
                Title = "Future Activity 5",
                Date = DateTime.Now.AddMonths(5),
                Description = "Activity 5 months in future",
                Category = "music",
                City = "Vienna",
                Venue = "St. Stephen's Cathedral, Stephansplatz, Vienna, Austria",
                Latitude = 48.208174,
                Longitude = 16.373819,
            },
            new() {
                Title = "Future Activity 6",
                Date = DateTime.Now.AddMonths(6),
                Description = "Activity 6 months in future",
                Category = "food",
                City = "Prague",
                Venue = "Old Town Square, Prague, Czech Republic",
                Latitude = 50.087465,
                Longitude = 14.421254,
            },
            new() {
                Title = "Future Activity 7",
                Date = DateTime.Now.AddMonths(7),
                Description = "Activity 7 months in future",
                Category = "drinks",
                City = "Amsterdam",
                Venue = "Dam Square, Amsterdam, Netherlands",
                Latitude = 52.373056,
                Longitude = 4.892222,
            },
            new() {
                Title = "Future Activity 8",
                Date = DateTime.Now.AddMonths(8),
                Description = "Activity 8 months in future",
                Category = "culture",
                City = "Brussels",
                Venue = "Grand Place, Brussels, Belgium",
                Latitude = 50.846667,
                Longitude = 4.352222,
            }
        };

        context.Activities.AddRange(activities);
        await context.SaveChangesAsync();
    }
}
