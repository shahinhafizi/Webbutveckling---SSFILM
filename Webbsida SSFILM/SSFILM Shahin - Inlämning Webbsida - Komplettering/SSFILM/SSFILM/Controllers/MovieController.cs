using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SSFILM.Models;

namespace SSFILM.Controllers
{
    public class MovieController : Controller
    {
        /*
          RemoveFromUserList - Ta bort film från användarens lista
          Microsoft. (u.å.).
         */
        [HttpPost]
        public IActionResult RemoveFromUserList([FromBody] RemoveMovieRequest request)
        {
            try
            {
                using (var dbContext = new UsersDbContext())
                {
                    // Hitta filmen via TmdbId
                    var movie = dbContext.Movies.FirstOrDefault(m => m.TmdbId == request.TmdbId);
            
                    if (movie == null)
                    {
                        return Json(new { success = false, message = "Film hittades inte!" });
                    }
            
                    // Hitta kopplingen i användarens lista
                    var userMovie = dbContext.UserMovieLists.FirstOrDefault(uml =>
                        uml.Username == request.Username &&
                        uml.MovieId == movie.MovieId &&
                        uml.ListType == request.ListType);
            
                    if (userMovie == null)
                    {
                        return Json(new { success = false, message = "Film finns inte i listan!" });
                    }
            
                    dbContext.UserMovieLists.Remove(userMovie);
                    dbContext.SaveChanges();
            
                    Console.WriteLine($"🗑️ {request.Username} tog bort {movie.Title} från {request.ListType}");
            
                    return Json(new { success = true, message = "Film borttagen!" });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Fel vid RemoveFromUserList: {ex.Message}");
                return Json(new { success = false, message = "Ett fel uppstod: " + ex.Message });
            }
        }
        // LÄGG TILL FILM I ANVÄNDARES LISTA (CREATE)
         //Lägger till en film i användarens lista (favorites/watchlist/completed)

        [HttpPost] // Microsoft, (u.å.).
        public IActionResult AddToUserList([FromBody] AddMovieRequest request)
        {
            try
            {
                using (var dbContext = new UsersDbContext())
                {
                    // 1. Hitta eller skapa filmen i movies-tabellen
                    var movie = dbContext.Movies.FirstOrDefault(m => m.TmdbId == request.TmdbId);
                    
                    if (movie == null)
                    {
                        // Filmen finns inte, då skapas den
                        movie = new Movie
                        {
                            TmdbId = request.TmdbId,
                            Title = request.Title,
                            PosterPath = request.PosterPath ?? "",
                            Overview = request.Overview ?? "",
                            Genre = request.Genre ?? "Unknown",
                            Rating = request.Rating,
                            ReleaseDate = request.ReleaseDate
                        };
                        
                        // Add och SaveChanges är EF Core standard för att spara data
                        dbContext.Movies.Add(movie);
                        dbContext.SaveChanges(); // Genererar MovieId automatiskt
                        
                        Console.WriteLine($" Ny film skapad: {movie.Title} (ID: {movie.MovieId})");
                    }
                    
                    // 2. Kolla om filmen redan finns i användarens lista
                    var exists = dbContext.UserMovieLists.Any(uml =>
                        uml.Username == request.Username &&
                        uml.MovieId == movie.MovieId &&
                        uml.ListType == request.ListType);
                    
                    if (exists)
                    {
                        return Json(new { success = false, message = "Film finns redan i listan!" });
                    }
                    
                    // 3. Lägg till i användarens lista
                    // Microsoft, (u.å.).
                    var userMovieList = new UserMovieList
                    {
                        Username = request.Username,
                        MovieId = movie.MovieId,
                        ListType = request.ListType,
                        AddedDate = DateTime.Now
                    };
                    
                    dbContext.UserMovieLists.Add(userMovieList);
                    dbContext.SaveChanges();
                    
                    Console.WriteLine($" {request.Username} lade till {movie.Title} i {request.ListType}");
                    
                    return Json(new { success = true, message = "Film tillagd i listan!" });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Fel vid AddToUserList: {ex.Message}");
                return Json(new { success = false, message = "Ett fel uppstod: " + ex.Message });
            }
        }
        
        //Hämtar användarens lista
        [HttpGet]
        public IActionResult GetUserLists(string username)
        {
            try
            {
                using (var dbContext = new UsersDbContext())
                {
                    var userLists = dbContext.UserMovieLists
                        .Include(uml => uml.Movie) // Inkludera filmdata
                        .Where(uml => uml.Username == username)
                        .ToList();
                    
                    var favorites = userLists
                        .Where(l => l.ListType == "favorites")
                        .Select(l => l.Movie)
                        .ToList();
                    
                    var watchlist = userLists
                        .Where(l => l.ListType == "watchlist")
                        .Select(l => l.Movie)
                        .ToList();
                    
                    var completed = userLists
                        .Where(l => l.ListType == "completed")
                        .Select(l => l.Movie)
                        .ToList();
                    
                    Console.WriteLine($" Listor för {username}: Favoriter={favorites.Count}, Watchlist={watchlist.Count}, Completed={completed.Count}");
                    
                    return Json(new
                    {
                        favorites = favorites,
                        watchlist = watchlist,
                        completed = completed
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Fel vid GetUserLists: {ex.Message}");
                return Json(new
                {
                    favorites = new List<Movie>(),
                    watchlist = new List<Movie>(),
                    completed = new List<Movie>()
                });
            }
        }
        
        
        // Hämta filmer från API
        [HttpGet]
        public IActionResult GetAllMovies()
        {
            try
            {
                using (var dbContext = new UsersDbContext())
                {
                    var movies = dbContext.Movies.OrderByDescending(m => m.Rating).ToList();
                    return Json(movies);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        
        //Visar alla filmer 
        public IActionResult ManageMovies()
        {
            using (var dbContext = new UsersDbContext())
            {
                var movies = dbContext.Movies.ToList();
                return View(movies);
            }
        }
    }
    
    // Request modeller 
    
    public class AddMovieRequest
    {
        public string Username { get; set; } = string.Empty;
        public int TmdbId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? PosterPath { get; set; }
        public string? Overview { get; set; }
        public string? Genre { get; set; }
        public double Rating { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string ListType { get; set; } = string.Empty; // "favorites", "watchlist", "completed"
    }
    
    public class RemoveMovieRequest
    {
        public string Username { get; set; } = string.Empty;
        public int TmdbId { get; set; }
        public string ListType { get; set; } = string.Empty;
    }
    
}

