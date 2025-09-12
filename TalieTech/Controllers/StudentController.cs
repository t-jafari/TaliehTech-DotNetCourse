using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TalieTech.Data;
using TalieTech.Models;

namespace TalieTech.Controllers
{
    public class StudentController:Controller
    {
        private readonly AppDbContext _db;
        public StudentController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index(string? q)
        {
            var query = _db.Students.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(s => s.Name.Contains(q));

            var list = await query.OrderBy(s => s.Id).ToListAsync();
            return View(list);
          
        }

        public IActionResult ByViewData()
        {
            ViewData["Name"] = "Ali";
            ViewData["Age"] = 30;
            return View();
        }
        public IActionResult ByViewBag()
        {
            ViewBag.Name = "Reza";
            ViewBag.Age = 20;
            return View();
        }
        public IActionResult ByTempData()
        {
            TempData["Message"] = "اطلاعات با موفقیت ثبت شد";
            return RedirectToAction("ShowTempData");
        }
        public IActionResult ShowTempData()
        {
            return View();
        }
        public IActionResult ByModel()
        {
            var student = new StudentViewModel
            {
                Name = "Talie",
                Age = 30
            };
            return View(student);
        }

        // GET: /Students/Create
        public IActionResult Create() => View();

        // POST: /Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Students.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

    }
    public class StudentViewModel
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }
}
