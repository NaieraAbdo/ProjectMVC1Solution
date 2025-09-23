using Microsoft.AspNetCore.Mvc;
using ProjectMVC1.BLL.Interfaces;
using ProjectMVC1.BLL.Repositories;
using ProjectMVC1.DAL.Models;

namespace ProjectMVC1.PL.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRepo employeeRepo;
        private readonly IDepartmentRepo departmentRepo;

        public EmployeeController(IEmployeeRepo employeeRepo,IDepartmentRepo departmentRepo)
        {
            this.employeeRepo = employeeRepo;
            this.departmentRepo = departmentRepo;
        }
        public IActionResult Index()
        {
            var employees = employeeRepo.GetAll();
            return View(employees);
        }

        public IActionResult Create()
        {
            ViewBag.depts = departmentRepo.GetAll();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                employeeRepo.Add(employee);
                return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }

        public IActionResult Details(int? id)
        {
            if (id is null)
                return BadRequest();
            var employee = employeeRepo.GetById(id.Value);
            if (employee is null)
                return NotFound();
            return View(employee);
        }

        public IActionResult Edit(int? id)
        {
            if (id is null)
                return BadRequest();
            var employee = employeeRepo.GetById(id.Value);
            if (employee is null)
                return NotFound();
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Employee employee, [FromRoute]int id)
        {
            if (id != employee.Id)
                return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
                    employeeRepo.Update(employee);
                    return RedirectToAction(nameof(Index));
                }
                catch (System.Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }

            }
            return View(employee); 
        }

        public IActionResult Delete(int? id)
        {
            if(id is null)
                return BadRequest();
            var employee = employeeRepo.GetById(id.Value);
            if (employee is null)
                return NotFound();
            return View(employee);
        }

        [HttpPost]
        public IActionResult Delete(Employee employee)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    employeeRepo.Delete(employee);
                    return RedirectToAction(nameof(Index));
                }
                catch (System.Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            return View(employee);
        }
    }
}
