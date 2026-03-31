using Microsoft.AspNetCore.Mvc;
using MVC06.Models;
namespace MVC06.Controllers
{
    public class Partial_View_EmployeeController : Controller
    {
        public IActionResult Index()
        {
            var employees = new List<Partial_View_Employee>
            {
                new Partial_View_Employee { Id = 1, Name = "Ali", Department = "IT" },
                new Partial_View_Employee { Id = 2, Name = "Sara", Department = "HR" }
            };

            return View(employees);
        }



        #region ViewBag vs ViewData

        public IActionResult ViewBagDemo()
        {
            ViewBag.Message = "Hello from ViewBag";
            ViewData["DataMessage"] = "Hello from ViewData";

            return View();
        }

        #endregion

        #region TempData

        public IActionResult SetTempData()
        {
            TempData["Message"] = "Saved successfully!";
            return RedirectToAction("ShowTempData");
        }

        public IActionResult ShowTempData()
        {
            return View();
        }

        #endregion
    }
}
