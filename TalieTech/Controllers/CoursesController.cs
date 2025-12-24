using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TalieTech.Data;
using TalieTech.Models;

namespace TalieTech.Controllers
{
  
    public class CoursesController : Controller
    {
        private readonly AppDbContext _context;

        public CoursesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Courses
        //public async Task<IActionResult> Index()
        //{
        //    var appDbContext = _context.Courses.Include(c => c.Subject);
        //    return View(await appDbContext.ToListAsync());
        //}

        public async Task<IActionResult> Index(string? q, int? categoryId, int? subjectId, int page = 1)
        {
            int pageSize = 1;

            var query = _context.Courses.Include(c => c.Subject).AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(c =>
                EF.Functions.Like(c.Title, $"%{q}%") ||
                EF.Functions.Like(c.Description, $"%{q}%"));

            if (categoryId.HasValue)
                query = query.Where(c => c.Subject != null && c.Subject.CategoryId == categoryId.Value);

            if (subjectId.HasValue)
                query = query.Where(c => c.Subject != null && c.Subject.Id == subjectId.Value);


            var totalItems = await query.CountAsync();
            var courses = await query.Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();



            var model = new CourseIndexViewModel
            {
                Courses = courses,
                SelectedCategoryId = categoryId,
                SelectedSubjectId = subjectId,
                SearchText = q,
                Page = page,
                TotalItems = totalItems,
                PageSize = pageSize
            };

            return View("~/Views/Home/Index.cshtml", model);
        }

        // GET: Courses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses
                .Include(c => c.Subject)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

       
        [HttpGet]
        public async Task<JsonResult> GetSubjectsByCategory(int categoryId)
        {
            var subjects = await _context.Subjects.Where(s => s.CategoryId == categoryId)
                .Select(s => new { s.Id, s.Name })
                .ToListAsync();
            return Json(subjects);
        }

       
    }
}
public class CourseIndexViewModel
{
    public List<Course> Courses { get; set; } = new List<Course>();
    public int? SelectedCategoryId { get; set; }
    public int? SelectedSubjectId { get; set; }
    public string? SearchText { get; set; }
    public int Page { get; set; }
    public int TotalItems { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);

}