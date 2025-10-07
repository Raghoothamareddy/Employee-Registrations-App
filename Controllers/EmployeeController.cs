using Employee_Registration_App.Models;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Registration_App.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                // Save the employee to the database or perform other actions
                return RedirectToAction("Acknowledgement");
            }

            return View(employee);
        }

        public IActionResult Acknowledgement()
        {
            return View();
        }
    }
}
