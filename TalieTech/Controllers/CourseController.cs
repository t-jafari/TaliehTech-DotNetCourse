using Microsoft.AspNetCore.Mvc;

namespace TalieTech.Controllers
{
    public class CourseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
