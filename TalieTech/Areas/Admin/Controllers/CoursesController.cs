using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TalieTech.Data;
using TalieTech.Models;

namespace TalieTech.Areas.Admin.Controllers
{
    [Area("Admin")]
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
        //[Bind("Id,Title,Description,SubjectId,ImageFile")]
        public async Task<IActionResult> Create( Course course, string? StartDatePersian)
        {
            // اگر تاریخ شمسی ارسال شده است، آن را تبدیل کن
            if (!string.IsNullOrWhiteSpace(StartDatePersian))
            {
                // تبدیل ارقام فارسی -> لاتین
                string ToLatinDigits(string s)
                {
                    if (string.IsNullOrEmpty(s)) return s;
                    var pers = "۰۱۲۳۴۵۶۷۸۹";
                    var sb = new System.Text.StringBuilder();
                    foreach (var ch in s)
                    {
                        var idx = pers.IndexOf(ch);
                        sb.Append(idx >= 0 ? (char)('0' + idx) : ch);
                    }
                    return sb.ToString();
                }

                // خروجی معمول persian-datepicker: "۱۴۰۴/۰۸/۱۳" یا با ارقام لاتین "1404/08/13"
                var latin = ToLatinDigits(StartDatePersian.Trim());

                // جداسازی سال/ماه/روز (پشتیبانی از / یا -)
                var parts = Regex.Split(latin, @"[\/\-\.]");
                if (parts.Length >= 3
                    && int.TryParse(parts[0], out int year)
                    && int.TryParse(parts[1], out int month)
                    && int.TryParse(parts[2], out int day))
                {
                    try
                    {
                        var pc = new PersianCalendar();
                        var dt = pc.ToDateTime(year, month, day, 0, 0, 0, 0);
                        course.StartDate = dt; // set the DateTime property
                    }
                    catch
                    {
                        ModelState.AddModelError("StartDatePersian", "تاریخ وارد شده نامعتبر است.");
                    }
                }
                else
                {
                    ModelState.AddModelError("StartDatePersian", "فرمت تاریخ صحیح نیست.");
                }
            }

            if (ModelState.IsValid)
            {
                // اگر فایل انتخاب شده بود
                if (course.ImageFile != null)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var extension = Path.GetExtension(course.ImageFile.FileName).ToLower();

                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("ImageFile", "فقط فایل‌های تصویری مجاز هستند (jpg, png, gif)");
                        return View(course);
                    }

                    if (course.ImageFile.Length > 2 * 1024 * 1024)
                    {
                        ModelState.AddModelError("ImageFile", "حجم فایل نباید بیشتر از ۲ مگابایت باشد");
                        return View(course);
                    }
                    // مسیر پوشه مقصد
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

                    // نام یکتا برای فایل (با GUID)
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(course.ImageFile.FileName);

                    var filePath = Path.Combine(uploadsFolder, fileName);

                    // ذخیره فایل روی سرور
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await course.ImageFile.CopyToAsync(stream);
                    }

                    // ذخیره مسیر در دیتابیس
                    course.ImagePath = "/uploads/" + fileName;
                }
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
            ViewData["CategoryId"] =  course.Subject.CategoryId;

            ViewData["SubjectId"] = course.SubjectId;
            return View(course);
        }

        // POST: Courses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,  Course course, string? StartDatePersian)
        {
            // اگر تاریخ شمسی ارسال شده است، آن را تبدیل کن
            if (!string.IsNullOrWhiteSpace(StartDatePersian))
            {
                // تبدیل ارقام فارسی -> لاتین
                string ToLatinDigits(string s)
                {
                    if (string.IsNullOrEmpty(s)) return s;
                    var pers = "۰۱۲۳۴۵۶۷۸۹";
                    var sb = new System.Text.StringBuilder();
                    foreach (var ch in s)
                    {
                        var idx = pers.IndexOf(ch);
                        sb.Append(idx >= 0 ? (char)('0' + idx) : ch);
                    }
                    return sb.ToString();
                }

                // خروجی معمول persian-datepicker: "۱۴۰۴/۰۸/۱۳" یا با ارقام لاتین "1404/08/13"
                var latin = ToLatinDigits(StartDatePersian.Trim());

                // جداسازی سال/ماه/روز (پشتیبانی از / یا -)
                var parts = Regex.Split(latin, @"[\/\-\.]");
                if (parts.Length >= 3
                    && int.TryParse(parts[0], out int year)
                    && int.TryParse(parts[1], out int month)
                    && int.TryParse(parts[2], out int day))
                {
                    try
                    {
                        var pc = new PersianCalendar();
                        var dt = pc.ToDateTime(year, month, day, 0, 0, 0, 0);
                        course.StartDate = dt; // set the DateTime property
                    }
                    catch
                    {
                        ModelState.AddModelError("StartDatePersian", "تاریخ وارد شده نامعتبر است.");
                    }
                }
                else
                {
                    ModelState.AddModelError("StartDatePersian", "فرمت تاریخ صحیح نیست.");
                }
            }
            if (id != course.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // اگر فایل انتخاب شده بود
                    if (course.ImageFile != null)
                    {
                        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                        var extension = Path.GetExtension(course.ImageFile.FileName).ToLower();

                        if (!allowedExtensions.Contains(extension))
                        {
                            ModelState.AddModelError("ImageFile", "فقط فایل‌های تصویری مجاز هستند (jpg, png, gif)");
                            return View(course);
                        }

                        if (course.ImageFile.Length > 2 * 1024 * 1024)
                        {
                            ModelState.AddModelError("ImageFile", "حجم فایل نباید بیشتر از ۲ مگابایت باشد");
                            return View(course);
                        }
                        // مسیر پوشه مقصد
                        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

                        // نام یکتا برای فایل (با GUID)
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(course.ImageFile.FileName);

                        var filePath = Path.Combine(uploadsFolder, fileName);

                        // ذخیره فایل روی سرور
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await course.ImageFile.CopyToAsync(stream);
                        }

                        // ذخیره مسیر در دیتابیس
                        course.ImagePath = "/uploads/" + fileName;
                    }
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
