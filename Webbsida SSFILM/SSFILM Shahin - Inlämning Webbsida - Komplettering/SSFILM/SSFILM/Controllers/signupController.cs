//Controllers/signupController.cs
// Hanterar användarregistrering
// CREATE-operation: Skapar ny användare i databasen

using Microsoft.AspNetCore.Mvc;
using SSFILM.Models;

namespace SSFILM.Controllers
{
    /// Controller för registrering av nya användare
    public class SignupController : Controller
    {
        /// GET: Visar signup-formulär
        public IActionResult Signup()
        {
            return View();
        }
        
        /// POST: Skapar ny användare i databasen
        /// CREATE-operation med Entity Framework
        [HttpPost]
        public IActionResult Signup(string email, string username, string password, string repeatPassword)
        {
            // Validering
            if (string.IsNullOrWhiteSpace(email) || 
                string.IsNullOrWhiteSpace(username) || 
                string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Alla fält måste fyllas i!";
                return View();
            }
            
            if (password != repeatPassword)
            {
                ViewBag.Error = "Lösenorden matchar inte!";
                return View();
            }
            
            if (password.Length < 4)
            {
                ViewBag.Error = "Lösenordet måste vara minst 4 tecken!";
                return View();
            }
            
            // CREATE: Spara i databasen med Entity Framework
            using (var dbContext = new UsersDbContext())
            {
                // Kolla om användaren redan finns
                if (dbContext.Users.Any(u => u.Email == email))
                {
                    ViewBag.Error = "Email är redan registrerad!";
                    return View();
                }
                
                if (dbContext.Users.Any(u => u.Username == username))
                {
                    ViewBag.Error = "Användarnamnet är redan taget!";
                    return View();
                }
                
                // Skapa ny användare
                var user = new Users
                {
                    Email = email,
                    Username = username,
                    Password = password,
                    CreatedDate = DateTime.Now
                };
                
                // Lägg till i databasen
                dbContext.Users.Add(user);
                dbContext.SaveChanges(); // Sparar i databasen
                
                // Sätt session
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("Username", user.Username);
            }
            
            // Omdirigera till loggedin
            return RedirectToAction("Loggedin", "Loggedin");
        }
    }
}