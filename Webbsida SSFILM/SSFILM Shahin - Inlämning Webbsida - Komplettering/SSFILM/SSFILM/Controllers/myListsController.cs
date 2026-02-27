using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SSFILM.Models;

namespace SSFILM.Controllers
{
    /*
     * MyListsController - Ny controller för att visa användarens filmlistor
     * Microsoft. (u.å.).
     */
    public class MyListsController : Controller
    {
        /*
          Mylists() - Hämtar filmlistor från databasen och skickar till View
          Microsoft. (u.å.). 
         */
        public IActionResult Mylists()
        {
            // Hämta användarnamn från Session för att identifiera inloggad användare
            var username = HttpContext.Session.GetString("Username");
            
            // Om ingen är inloggad, skicka till login-sidan
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("login", "login");
            }

            // Skapa DbContext för databasåtkomst
            using (var dbContext = new UsersDbContext())
            {
                /*
                 * Hämta alla filmlistor för användaren med EAGER LOADING
                 * Microsoft. (u.å.). 
                 */
                var userLists = dbContext.UserMovieLists
                    .Include(uml => uml.Movie) // Eager loading av Movie via foreign key
                    .Where(uml => uml.Username == username) // Filtrera på inloggad användare
                    .ToList();

                /*
                 Separera filmerna i olika listor baserat på ListType
                 Microsoft. (u.å.). 
                 */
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

                /*
                 * Skicka data till View med ViewBag (fungerar som Model)
                 Microsoft. (u.å.). 
                 */
                ViewBag.Favorites = favorites;
                ViewBag.Watchlist = watchlist;
                ViewBag.Completed = completed;
                ViewBag.Username = username;

                // Returnera View 
                return View(); // Returnerar Views/MyLists/Mylists.cshtml
            }
        }
    }
}