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

            var departments = new List<Department>
            {
                new Department { Id = 1, Name = "IT" },
                new Department { Id = 2, Name = "HR" }
            };


            var employees1 = new List<Partial_View_Employee>
            {
               new Partial_View_Employee { Id = 1, Name = "Ali", Department = departments1[0] },
               new Partial_View_Employee { Id = 2, Name = "Sara", Department = departments1[1] }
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

        #region Create Employee Action

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Partial_View_Employee emp)
        {
            // Normally save to DB
            return RedirectToAction("Index");
        }

        #endregion

        #region Part 06 Refactor Index - Details Employee Action

        public IActionResult Details(int id)
        {
            var emp = new Partial_View_Employee
            {
                Id = id,
                Name = "Ali",
                Department = new Department { Name = "IT" }
            };

            return View(emp);
        }

        #endregion

    }
}
