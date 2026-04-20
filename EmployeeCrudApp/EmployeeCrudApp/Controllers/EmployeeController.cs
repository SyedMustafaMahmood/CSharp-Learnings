using Microsoft.AspNetCore.Mvc;
using EmployeeCrudApp.Models;

namespace EmployeeCrudApp.Controllers
{
    public class EmployeeController : Controller
    {
        public static List<Employee> employees = new List<Employee>()
        {
            new Employee { Id = 1, Name = "John", Department = "HR", Salary = 25000 },
            new Employee { Id = 2, Name = "David", Department = "IT", Salary = 40000 }
        };

        public IActionResult Index()
        {
            return View(employees);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            emp.Id = employees.Max(x => x.Id) + 1;

            employees.Add(emp);

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var emp = employees.FirstOrDefault(x => x.Id == id);

            return View(emp);
        }

        [HttpPost]
        public IActionResult Edit(Employee updatedEmp)
        {
            var emp = employees.FirstOrDefault(x => x.Id == updatedEmp.Id);

            if (emp != null)
            {
                emp.Name = updatedEmp.Name;
                emp.Department = updatedEmp.Department;
                emp.Salary = updatedEmp.Salary;
            }

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var emp = employees.FirstOrDefault(x => x.Id == id);

            if (emp != null)
            {
                employees.Remove(emp);
            }

            return RedirectToAction("Index");
        }
    }
}