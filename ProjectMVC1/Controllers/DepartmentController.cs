using Microsoft.AspNetCore.Mvc;
using ProjectMVC1.BLL.Interfaces;
using ProjectMVC1.DAL.Models;

namespace ProjectMVC1.PL.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentRepo departmentRepo;

        public DepartmentController(IDepartmentRepo departmentRepo )
        {
            this.departmentRepo = departmentRepo;
        }
        public IActionResult Index()
        {
            var departments = departmentRepo.GetAll();
            return View(departments);
        }

        //1.Action for view form 
         public IActionResult Create()
        {
            return View();
        }

        //2.Action to save data to DB
        [HttpPost]
        public IActionResult Create(Department department)
        {
            if (ModelState.IsValid)
            {
                departmentRepo.Add(department);
                return RedirectToAction(nameof(Index));
            }
            else return View(department);
        }

        public IActionResult Details(int? id)
        {
            if(id is null)
            {
                return BadRequest();
            }
            var department = departmentRepo.GetById(id.Value);
            //Must check if it's null
            if (department is null)
                return NotFound();
            return View(department);
        }

        public IActionResult Edit(int? id )
        {
            if(id is null)
                return BadRequest();
            var department = departmentRepo.GetById(id.Value);
            if (department is null)
                return NotFound();
            return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Department department, [FromRoute]int id)
        {
            if (id != department.Id)
                return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
                    departmentRepo.Update(department);
                    return RedirectToAction(nameof(Index));
                }
                catch (System.Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            return View(department);

        }

        public IActionResult Delete(int? id)
        {
            if (id is null)
                return BadRequest();
            var department = departmentRepo.GetById(id.Value);
            if (department is null)
                return NotFound();
            return View(department);
        }

        [HttpPost]
        public IActionResult Delete(Department department)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    departmentRepo.Delete(department);
                    return RedirectToAction(nameof(Index));
                }
                catch (System.Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            return View(department);

        }
    }
}
