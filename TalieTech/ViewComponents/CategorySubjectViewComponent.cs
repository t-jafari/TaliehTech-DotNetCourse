using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TalieTech.Data;
using TalieTech.Models;


namespace TalieTech.ViewComponents
{
    public class CategorySubjectViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;
        public CategorySubjectViewComponent(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync(int? selectedCategoryId = null, int? selectedSubjectId = null)
        {
            var categories = await _context.Categories.ToListAsync();
            var subjects = selectedCategoryId.HasValue
                ? await _context.Subjects.Where(s => s.CategoryId == selectedCategoryId.Value).ToListAsync()
                : new List<Subject>();

            ViewData["Categories"] = new SelectList(categories, "Id", "Name", selectedCategoryId);
            ViewData["Subjects"] = new SelectList(subjects, "Id", "Name", selectedSubjectId);
            var model = new CourseIndexViewModel
            {
               
                SelectedCategoryId = selectedCategoryId,
                SelectedSubjectId = selectedSubjectId
            };
            return View(model);
        }

    }
   

}
