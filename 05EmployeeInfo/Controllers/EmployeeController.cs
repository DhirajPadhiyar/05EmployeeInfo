using Microsoft.AspNetCore.Mvc;
using _05EmployeeInfo.Models;

namespace _05EmployeeInfo.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult EmployeeInfo()
        {
            Employee employee = new Employee()
            {
                employeeID = 1,
                employeeName = "Dhiraj Padhiyar",
                employeeDepartment = "IT",
                employeeSalary = "$15,000"
            };

            Employee employee1 = new Employee()
            {
                employeeID = 2,
                employeeName = "John Doe",
                employeeDepartment = "HR",
                employeeSalary = "$12,000"
            };

            ViewBag.Employee1 = employee;
            ViewBag.Employee2 = employee1;
            return View();
        }
    }
}
