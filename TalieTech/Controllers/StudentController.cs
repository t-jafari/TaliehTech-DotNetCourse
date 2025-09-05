using Microsoft.AspNetCore.Mvc;

namespace TalieTech.Controllers
{
    public class StudentController:Controller
    {
        public IActionResult Index()
        {  
            return View(); 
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
       

    }
   
}
public class StudentViewModel
{
    public string Name { get; set; }
    public int Age { get; set; }
}