using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspNetMvcCrud.Models;
using AspNetMvcCrud.Repository;
using AspNetMvcCrud.ViewModel;

namespace AspNetMvcCrud.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRepo employeeRepo;
        private readonly IDepartmentRepo departmentRepo;
        public EmployeeController(IDepartmentRepo _departmentRepo, IEmployeeRepo _employeeRepo)
        {
            departmentRepo = _departmentRepo;
            employeeRepo = _employeeRepo;        
        }


        // Employee/index
        public IActionResult index()
        {
            List<Employee> EmployeeList = employeeRepo.GetAllWithDepartment();

            return View(EmployeeList);
        }

        // Employee/Add
        public IActionResult Add()
        {
            ViewBag.Departments = new SelectList(
                //  _storeContext.Departments.ToList(),
                departmentRepo.GetAll(),
                "Id",
                "Name"
                );
            // ViewBag.departments = _storeContext.Departments.ToList();

            return View();
        }



        [HttpPost]
        public IActionResult SaveAdd(EmployeeViewModel employeeViewModel)
        {
            

            if (ModelState.IsValid)
            {
                var employee = new Employee
                {
                    Name = employeeViewModel.Name,
                    Age = employeeViewModel.Age.Value,
                    Email = employeeViewModel.Email,
                    Address = employeeViewModel.Address,
                    Salary = employeeViewModel.Salary.Value,
                    DeptId = employeeViewModel.DeptId,
                    ImageUrl = string.IsNullOrEmpty(employeeViewModel.ImageUrl) ? "default.jpg" : employeeViewModel.ImageUrl
                };
                employeeRepo.Add(employee);
                employeeRepo.Save(); 
                return RedirectToAction("Index");

            }
            ViewBag.Departments = new SelectList(
              //  _storeContext.Departments.ToList(),
              departmentRepo.GetAll(),
              "Id",
              "Name",
              employeeViewModel.DeptId

            );
           // ViewBag.departments = _storeContext.Departments.ToList();
            return View("Add", employeeViewModel);
        }



        public IActionResult Edit(int id)
        {
            Employee employee = employeeRepo.GetById(id); 

            EmployeeViewModel employeeViewModel = new EmployeeViewModel
            {
                Name = employee.Name,
                Age = employee.Age,
                Email = employee.Email,
                Address = employee.Address,
                Salary = employee.Salary,
                DeptId = employee.DeptId,
                ImageUrl = employee.ImageUrl
            };
            ViewBag.EmployeeId = employee.Id;

            ViewBag.Departments = new SelectList(departmentRepo.GetAll(), "Id", "Name");
           // ViewBag.Departments = _storeContext.Departments.ToList();
            return View(employeeViewModel);

        }




        [HttpPost]
        public IActionResult SaveEdit(EmployeeViewModel employeeViewModel, int id)
        {
           
            if (ModelState.IsValid)
            {
                Employee employee = employeeRepo.GetById(id);
                employee.Name = employeeViewModel.Name;
                employee.Age = employeeViewModel.Age.Value;
                employee.Email = employeeViewModel.Email;
                employee.Address = employeeViewModel.Address;
                employee.Salary = employeeViewModel.Salary.Value;
                employee.DeptId = employeeViewModel.DeptId;
                employee.ImageUrl = string.IsNullOrEmpty(employeeViewModel.ImageUrl) ? "default.jpg" : employeeViewModel.ImageUrl;

                employeeRepo.Save();
                return RedirectToAction("Index");
            }
            ViewBag.Departments = new SelectList(
              //  _storeContext.Departments.ToList(),
                  departmentRepo.GetAll(),
                "Id",
                "Name" , 
                employeeViewModel.DeptId
            );

           // ViewBag.departments = _storeContext.Departments.ToList();
            ViewBag.EmployeeId = id;
            return View("Edit", employeeViewModel);
        }


        // Employee/Delete
        public IActionResult Delete(int id)
        {
            employeeRepo.Delete(id);
            employeeRepo.Save();
            return RedirectToAction("Index");
        }




    }
}
