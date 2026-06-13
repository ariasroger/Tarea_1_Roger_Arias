using Microsoft.AspNetCore.Mvc;
using Tarea_1_Roger_Arias.DAL;

namespace Tarea_1_Roger_Arias.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeDAL _employeeDAL;

        public EmployeeController(EmployeeDAL employeeDAL)
        {
            _employeeDAL = employeeDAL;
        }

        public IActionResult Index(
            string name,
            int? departmentId,
            string jobTitle,
            int? shiftId,
            bool onlyActive = false)
        {
            var employees = _employeeDAL.GetEmployees(
                name,
                departmentId,
                jobTitle,
                shiftId,
                onlyActive);

            return View(employees);
        }
    }
}