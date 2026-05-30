using Microsoft.AspNetCore.Mvc;

namespace PremierBank.Controllers
{
    public class HomeController : Controller
    {
        [Route("/Home/Error/{statusCode?}")]
        public IActionResult Error(int? statusCode)
        {
            Response.StatusCode = statusCode ?? 500;
            ViewBag.StatusCode = statusCode ?? 500;
            return View("Error");
        }
    }
}
