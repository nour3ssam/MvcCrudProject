using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AspNetMvcCrud.Models;
using AspNetMvcCrud.Repository;
using AspNetMvcCrud.ViewModel;

namespace AspNetMvcCrud.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        // StoreContext _storeContext = new StoreContext();

        private readonly IDepartmentRepo departmentRepo;
        public DepartmentController(IDepartmentRepo _departmentRepo)
        {
            departmentRepo = _departmentRepo;
        }

        public IActionResult UniqueName(string Name, int Id)
        {
            bool exists = departmentRepo.IsUniqueName(Name, Id);
            if (exists)
            {
                return Json(false);
            }

            return Json(true);
        }


        // Department/index
        [Authorize]
        public IActionResult index()
        {
            List<Department> departmentList = departmentRepo.GetAll();

            return View(departmentList);
        }

        [Authorize]
        // Department/Add
        public IActionResult Add()
        {
            return View();
        }


        [HttpPost]
        public IActionResult SaveAdd(DepartmentViewModel departmentViewModel)
        {
            if (ModelState.IsValid)
            {
                Department department = new Department
                {
                    Name = departmentViewModel.Name,
                    City = departmentViewModel.City,

                };
 
                departmentRepo.Add(department);
                departmentRepo.Save();
                return RedirectToAction("Index");
            }


            return View("Add", departmentViewModel);
        }


        [Authorize]
        public IActionResult Edit(int id) {
            Department department = departmentRepo.GetById(id);

            DepartmentViewModel departmentViewModel = new DepartmentViewModel {
                Id = department.Id,
                Name = department.Name ,
                City = department.City
            };

            return View(departmentViewModel);
        }


        [HttpPost]
        public IActionResult SaveEdit(DepartmentViewModel departmentViewModel, int id)
        {
            if (ModelState.IsValid)
            {
                Department OldDepartment = departmentRepo.GetById(id);
                OldDepartment.Name = departmentViewModel.Name;
                OldDepartment.City = departmentViewModel.City;
                departmentRepo.Save();
                return RedirectToAction("Index");
            }
            return View("Edit",departmentViewModel);
     
        }

 
        // Department/Delete
        public IActionResult Delete(int id ) {
            departmentRepo.Delete(id);
             departmentRepo.Save();
            return RedirectToAction("Index");
        }












    }
}
