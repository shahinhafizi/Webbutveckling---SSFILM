using Microsoft.AspNetCore.Mvc;

namespace ssFILMS.Controllers;

public class loginController : Controller
{
    // GET
    public IActionResult login()
    {
        return View();
    }
}