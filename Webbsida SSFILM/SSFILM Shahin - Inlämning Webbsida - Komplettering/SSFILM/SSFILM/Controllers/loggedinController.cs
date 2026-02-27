// Controllers/loggedinController.cs
// Hanterar den inloggade användarens sida och filmlistor
// Källa för Entity Framework: Microsoft. (2024). Entity Framework Core. https://docs.microsoft.com/ef/core/

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SSFILM.Models;

namespace SSFILM.Controllers
{
    /// Controller för inloggad användares sida
    /// Hämtar användarens filmlistor från databasen och skickar till vyn
    public class LoggedinController : Controller
    {
        /// GET: Visar inloggad sida med användarens filmlistor
        /// READ-operation: Hämtar data från databasen med Entity Framework
        public IActionResult Loggedin()
        {
            // Hämta användarnamn från session
            var username = HttpContext.Session.GetString("Username");
            
            // Om ingen är inloggad, omdirigera till login
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("login", "login");
            }
            
            // Skicka användarnamn till vyn
            ViewBag.Username = username;
            
            // READ: Hämta användarens filmlistor från databasen med Entity Framework
            // Microsoft, (u.å.).
            using (var dbContext = new UsersDbContext())
            {
                // Include() laddar relaterad Movie-data (eager loading)
                var userMovieLists = dbContext.UserMovieLists
                    .Include(uml => uml.Movie)  // Laddar filmdata från Movies-tabellen
                    .Where(uml => uml.Username == username)
                    .ToList();
                
                // Dela upp i olika listor baserat på ListType
                ViewBag.Favorites = userMovieLists
                    .Where(uml => uml.ListType == "favorites")
                    .Select(uml => uml.Movie)
                    .ToList();
                
                ViewBag.Watchlist = userMovieLists
                    .Where(uml => uml.ListType == "watchlist")
                    .Select(uml => uml.Movie)
                    .ToList();
                
                ViewBag.Completed = userMovieLists
                    .Where(uml => uml.ListType == "completed")
                    .Select(uml => uml.Movie)
                    .ToList();
            }
            
            return View();
        }
        
        /// POST: Lägger till film i användarens lista
        /// CREATE-operation: Sparar data i databasen
        [HttpPost]
        public IActionResult AddToList(int tmdbId, string title, string posterPath, string listType)
        {
            var username = HttpContext.Session.GetString("Username");
            
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("login", "login");
            }
            
            using (var dbContext = new UsersDbContext())
            {
                // Kolla om filmen redan finns i Movies-tabellen
                var movie = dbContext.Movies.FirstOrDefault(m => m.TmdbId == tmdbId);
                
                // CREATE: Om filmen inte finns, skapa den
                if (movie == null)
                {
                    movie = new Movie
                    {
                        TmdbId = tmdbId,
                        Title = title,
                        PosterPath = posterPath,
                        Overview = "",
                        Genre = "Unknown",
                        Rating = 0
                    };
                    
                    dbContext.Movies.Add(movie);
                    dbContext.SaveChanges(); // Spara i databasen
                }
                
                // Kolla om koppling redan finns
                var exists = dbContext.UserMovieLists.Any(uml => 
                    uml.Username == username && 
                    uml.MovieId == movie.MovieId && 
                    uml.ListType == listType);
                
                // CREATE: Skapa koppling om den inte finns
                if (!exists)
                {
                    var userMovieList = new UserMovieList
                    {
                        Username = username,
                        MovieId = movie.MovieId,
                        ListType = listType,
                        AddedDate = DateTime.Now
                    };
                    
                    dbContext.UserMovieLists.Add(userMovieList);
                    dbContext.SaveChanges(); // Spara i databasen
                }
            }
            
            // Omdirigera tillbaka till samma sida (PRG-pattern)
            // Microsoft, (u.å.). 
            return RedirectToAction("Loggedin");
        }
        
        /// POST: Tar bort film från användarens lista
        /// DELETE-operation
        [HttpPost]
        public IActionResult RemoveFromList(int tmdbId, string listType)
        {
            var username = HttpContext.Session.GetString("Username");
            
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("login", "login");
            }
            
            using (var dbContext = new UsersDbContext())
            {
                // Hitta filmen
                var movie = dbContext.Movies.FirstOrDefault(m => m.TmdbId == tmdbId);
                
                if (movie != null)
                {
                    // DELETE: Ta bort kopplingen
                    var userMovie = dbContext.UserMovieLists.FirstOrDefault(uml =>
                        uml.Username == username &&
                        uml.MovieId == movie.MovieId &&
                        uml.ListType == listType);
                    
                    if (userMovie != null)
                    {
                        dbContext.UserMovieLists.Remove(userMovie);
                        dbContext.SaveChanges(); // Spara ändringen
                    }
                }
            }
            
            return RedirectToAction("Loggedin");
        }
    }
}
