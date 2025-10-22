using Microsoft.AspNetCore.Mvc;

namespace BookMyShowAPI.Controllers
{
    public class ShowDetails : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
