using Microsoft.AspNetCore.Mvc;
using TalieTech.Data;

namespace TalieTech.Controllers
{

    public class BascketController : Controller
    {
        private readonly AppDbContext _context;

        public BascketController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Categories
        public async Task<IActionResult> Checkout()
        {
            return View();
        }

    }
}
