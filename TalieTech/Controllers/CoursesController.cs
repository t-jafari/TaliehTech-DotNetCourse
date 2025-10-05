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
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Courses.Include(c => c.Subject);
            return View(await appDbContext.ToListAsync());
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

        // GET: Courses/Create
        public async Task<IActionResult> Create()
        {
            ViewData["Categories"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            // Subjects list is initially empty
            ViewData["Subjects"] = new SelectList(Enumerable.Empty<Subject>(), "Id", "Name");
            //ViewData["SubjectId"] = new SelectList(_context.Subjects, "Id", "Name");
            return View();
        }

        // POST: Courses/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,SubjectId")] Course course)
        {
            if (ModelState.IsValid)
            {
                _context.Add(course);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            // If ModelState is invalid, repopulate the dropdown lists
            ViewData["Categories"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            if (course.SubjectId > 0)
            {
                var categoryId = await _context.Subjects.Where(s => s.Id == course.SubjectId)
                    .Select(s => s.CategoryId)
                    .FirstOrDefaultAsync();
                ViewData["Subjects"] = new SelectList(await _context.Subjects.Where(s => s.CategoryId == categoryId)
                    .ToListAsync(), "Id", "Name", course.SubjectId);
            }
            else
            {
                ViewData["Subjects"] = new SelectList(Enumerable.Empty<Subject>(), "Id", "Name");
            }
                //ViewData["SubjectId"] = new SelectList(_context.Subjects, "Id", "Name", course.SubjectId);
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

        // GET: Courses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses
                .Include(c => c.Subject)
                .ThenInclude(c => c.Category)
                .FirstOrDefaultAsync(course => course.Id == id);
            if (course == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", course.Subject.CategoryId);

            ViewData["SubjectId"] = new SelectList(
                _context.Subjects.Where(s => s.CategoryId == course.Subject.CategoryId),
                "Id",
                "Name",
                course.SubjectId);
            return View(course);
        }

        // POST: Courses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,SubjectId")] Course course)
        {
            if (id != course.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(course);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CourseExists(course.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            // If ModelState is invalid, repopulate the dropdown lists
            ViewData["Categories"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            if (course.SubjectId > 0)
            {
                var categoryId = await _context.Subjects.Where(s => s.Id == course.SubjectId)
                    .Select(s => s.CategoryId)
                    .FirstOrDefaultAsync();
                ViewData["Subjects"] = new SelectList(await _context.Subjects.Where(s => s.CategoryId == categoryId)
                    .ToListAsync(), "Id", "Name", course.SubjectId);
            }
            else
            {
                ViewData["Subjects"] = new SelectList(Enumerable.Empty<Subject>(), "Id", "Name");
            }
            //ViewData["SubjectId"] = new SelectList(_context.Subjects, "Id", "Name", course.SubjectId);
            return View(course);
        }

        // GET: Courses/Delete/5
        public async Task<IActionResult> Delete(int? id)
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

        // POST: Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CourseExists(int id)
        {
            return _context.Courses.Any(e => e.Id == id);
        }
    }
}
