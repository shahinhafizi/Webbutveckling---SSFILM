using Microsoft.AspNetCore.Mvc;

namespace ssFILMS.Controllers;

public class discoverController : Controller
{
    // GET
    public IActionResult discover()
    {
        return View();
    }
}