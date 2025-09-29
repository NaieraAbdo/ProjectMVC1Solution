using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ProjectMVC1.BLL.Helpers;
using ProjectMVC1.BLL.Interfaces;
using ProjectMVC1.BLL.Repositories;
using ProjectMVC1.DAL.Models;
using ProjectMVC1.PL.ViewModels;

namespace ProjectMVC1.PL.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public EmployeeController(IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }
        public IActionResult Index(string SearchValue)
        {
            IEnumerable<Employee> employees;
            if (string.IsNullOrEmpty(SearchValue))
                 employees = unitOfWork.EmployeeRepo.GetAll();
            else
                employees = unitOfWork.EmployeeRepo.GetEmployeesByName(SearchValue);

            var mappedEmps = mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeViewModel>>(employees);
            return View(mappedEmps);
        }

        public IActionResult Create()
        {
            //ViewBag.depts = departmentRepo.GetAll();
            return View();
        }

        [HttpPost]
        public IActionResult Create(EmployeeViewModel employeeVM)
        {
            if (ModelState.IsValid)
            {
                if(employeeVM.Image is not null)
                    DocumentSettings.UploadFile(employeeVM.Image, "Images");
                var mappedEmp = mapper.Map<EmployeeViewModel, Employee>(employeeVM);
                //employeeRepo.Add(employeeVM);
                unitOfWork.EmployeeRepo.Add(mappedEmp);
                unitOfWork.Complete();
                return RedirectToAction(nameof(Index));
            }
            //ViewBag.depts = departmentRepo.GetAll();
            return View(employeeVM);
        }

        //public IActionResult Details(int? id)
        //{
        //    if (id is null)
        //        return BadRequest();
        //    var employee = employeeRepo.GetById(id.Value);
        //    if (employee is null)
        //        return NotFound();
        //    var mappedEmp = mapper.Map<Employee, EmployeeViewModel>(employee);
        //    return View(mappedEmp);
        //}

        public IActionResult Details(int? id, string ViewName = "Details")
        {
            if (id is null)
                return BadRequest();
            var employee = unitOfWork.EmployeeRepo.GetById(id.Value);
            if (employee is null)
                return NotFound();
            var mappedEmp = mapper.Map<Employee, EmployeeViewModel>(employee);
            return View(ViewName, mappedEmp);
        }

        public IActionResult Edit(int? id)
        {
            return Details(id, "Edit");
        }
        //public IActionResult Edit(int? id )
        //{
        //    if (id is null)
        //        return BadRequest();
        //    var employee = employeeRepo.GetById(id.Value);
        //    if (employee is null)
        //        return NotFound();
        //    var mappedEmp = mapper.Map<Employee, EmployeeViewModel>(employee);
        //    ViewBag.depts = departmentRepo.GetAll();
        //    return View(mappedEmp);
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(EmployeeViewModel employeeVM, [FromRoute]int id)
        {
            if (id != employeeVM.Id)
                return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
                    var mappedEmp = mapper.Map<EmployeeViewModel, Employee>(employeeVM); 
                    //var mappedEmp = mapper.Map<Employee>(employeeVM);

                    unitOfWork.EmployeeRepo.Update(mappedEmp);
                    unitOfWork.Complete();

                    return RedirectToAction(nameof(Index));
                }
                catch (System.Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }

            }
            //ViewBag.depts = departmentRepo.GetAll();
            return View(employeeVM); 
        }

        public IActionResult Delete(int? id)
        {
            return Details(id, "Delete");
        }
        //public IActionResult Delete(int? id)
        //{
        //    if(id is null)
        //        return BadRequest();

        //    var employee = employeeRepo.GetById(id.Value);
        //    if (employee is null)
        //        return NotFound();
        //    var mappedEmp = mapper.Map<EmployeeViewModel>(employee);

        //    return View(mappedEmp);
        //}

        [HttpPost]
        public IActionResult Delete(EmployeeViewModel employeeVM, [FromRoute] int? id)
        {
            if (id != employeeVM.Id)
                return BadRequest();
            try
                {
                    var mappedEmp = mapper.Map<EmployeeViewModel, Employee>(employeeVM);
                    unitOfWork.EmployeeRepo.Delete(mappedEmp);
                    var Result = unitOfWork.Complete();
                if(Result >0 || employeeVM.ImageName is null)
                {
                    DocumentSettings.DeleteFile(employeeVM.ImageName, "Images");
                }

                return RedirectToAction(nameof(Index));
                }
                catch (System.Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                return View(employeeVM);
            }

        }
    }
}
