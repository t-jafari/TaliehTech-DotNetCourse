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
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var student = await _db.Students
                                        .Include(s => s.StudentCourses)
                                        .ThenInclude(sc => sc.Course)
                                        .FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return NotFound();

            ViewData["Categories"] = await _db.Categories.ToListAsync();
            return View(student);
        }
        [HttpGet]
        public async Task<JsonResult> GetSubjects(int categoryId)
        {
            var subjects = await _db.Subjects
                                         .Where(s => s.CategoryId == categoryId)
                                         .Select(s => new { s.Id, s.Name })
                                         .ToListAsync();
            return Json(subjects);
        }

        [HttpGet]
        public async Task<JsonResult> GetCourses(int subjectId)
        {
            var courses = await _db.Courses
                                        .Where(c => c.SubjectId == subjectId)
                                        .Select(c => new { c.Id, c.Title })
                                        .ToListAsync();
            return Json(courses);
        }
        [HttpPost]
        public async Task<IActionResult> AddCourses(int studentId, int[] SelectedCourseIds)
        {
            var existing = _db.StudentCourses.Where(sc => sc.StudentId == studentId);
            var newCourses = SelectedCourseIds.Except(existing.Select(e => e.CourseId));

            foreach (var cid in newCourses)
                _db.StudentCourses.Add(new StudentCourse { StudentId = studentId, CourseId = cid });

            await _db.SaveChangesAsync();
            TempData["Success"] = "دوره‌ها با موفقیت اضافه شدند.";
            return RedirectToAction(nameof(Edit), new { id = studentId });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveCourse(int studentId, int courseId)
        {
            var sc = await _db.StudentCourses.FirstOrDefaultAsync(x => x.StudentId == studentId && x.CourseId == courseId);
            if (sc != null)
            {
                _db.StudentCourses.Remove(sc);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Edit), new { id = studentId });
        }

    }

    public class StudentViewModel
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }
}
