using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SSFILM.Models;
using Microsoft.EntityFrameworkCore;
namespace SSFILM.Controllers
{
    public class UsersController : Controller
    {
        // Visa alla användare (för test/admin)
        public IActionResult Index()
        {
            using (var dbContext = new UsersDbContext()) 
            {
                List<Users> anvandare = dbContext.Users.ToList();
                return View(anvandare);
            }
        }
        
        // Konto skapande
        [HttpPost]   // Microsoft, (u.å.).
        public IActionResult Signup([FromBody] SignupRequest request)
        {
            try
            {
                using (var dbContext = new UsersDbContext())
                {
                    // Validering
                    if (string.IsNullOrWhiteSpace(request.Email) || 
                        string.IsNullOrWhiteSpace(request.Username) || 
                        string.IsNullOrWhiteSpace(request.Password))
                    {
                        return Json(new { success = false, message = "Alla fält måste fyllas i!" });   // Microsoft, (u.å.).
                    }
                    
                    // Kolla om email redan finns
                    if (dbContext.Users.Any(u => u.Email == request.Email))
                    {
                        return Json(new { success = false, message = "Email är redan registrerad!" });
                    }
                    
                    // Kolla om användarnamn redan finns
                    if (dbContext.Users.Any(u => u.Username == request.Username))
                    {
                        return Json(new { success = false, message = "Användarnamnet är redan taget!" });
                    }
                    
                    // Skapa ny användare
                    var user = new Users
                    {
                        Email = request.Email,
                        Username = request.Username,
                        Password = request.Password,
                        CreatedDate = DateTime.Now
                    };
                    
                    dbContext.Users.Add(user);
                    dbContext.SaveChanges();
                    
                    // Sätt session
                    HttpContext.Session.SetInt32("UserId", user.UserId);    // Microsoft, (u.å.). 
                    HttpContext.Session.SetString("Username", user.Username);
                    
                    return Json(new { 
                        success = true, 
                        message = "Registrering lyckades!",
                        userId = user.UserId,
                        username = user.Username 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Ett fel uppstod: " + ex.Message });
            }
        }
        
        // Inloggning
        [HttpPost]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            try
            {
                using (var dbContext = new UsersDbContext())
                {
                    // Validering
                    if (string.IsNullOrWhiteSpace(request.EmailOrUsername) || 
                        string.IsNullOrWhiteSpace(request.Password))   // Microsoft, (u.å.).
                    {
                        return Json(new { success = false, message = "Fyll i alla fält!" });
                    }
                    
                    // Hitta användare (via email eller username)
                    var user = dbContext.Users
                        .FirstOrDefault(u => 
                            (u.Email == request.EmailOrUsername || u.Username == request.EmailOrUsername) 
                            && u.Password == request.Password);
                    
                    if (user == null)
                    {
                        return Json(new { success = false, message = "Fel email/användarnamn eller lösenord!" });
                    }
                    
                    // Sätt session
                    HttpContext.Session.SetInt32("UserId", user.UserId);
                    HttpContext.Session.SetString("Username", user.Username);
                    
                    return Json(new { 
                        success = true, 
                        message = "Inloggning lyckades!",
                        userId = user.UserId,
                        username = user.Username 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Ett fel uppstod: " + ex.Message });
            }
        }
        
        // Hämtar inloggad användare 
        
        [HttpGet]
        public IActionResult GetCurrentUser()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var username = HttpContext.Session.GetString("Username");
            
            if (userId.HasValue && !string.IsNullOrEmpty(username))
            {
                return Json(new { 
                    success = true, 
                    userId = userId.Value,
                    username = username,
                    isLoggedIn = true
                });
            }
            
            return Json(new { success = false, isLoggedIn = false });
        }
        
        // Utloggning
        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Json(new { success = true, message = "Utloggad!" });
        }
        
        // Ta bort konto
        [HttpPost]
        public IActionResult DeleteAccount()
        {
            try
            {
                var userId = HttpContext.Session.GetInt32("UserId");
                
                if (!userId.HasValue)
                {
                    return Json(new { success = false, message = "Du måste vara inloggad!" });
                }
                
                using (var dbContext = new UsersDbContext())
                {
                    var user = dbContext.Users.Find(userId.Value);
                    
                    if (user == null)
                    {
                        return Json(new { success = false, message = "Användare hittades inte!" });
                    }
                    
                    dbContext.Users.Remove(user);
                    dbContext.SaveChanges();
                    
                    HttpContext.Session.Clear();

                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Ett fel uppstod: " + ex.Message });
            }
        }
    }
    
    // Request models
    public class SignupRequest
    {
        public string Email { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
    
    public class LoginRequest
    {
        public string EmailOrUsername { get; set; }
        public string Password { get; set; }
    }
    
    
    
}