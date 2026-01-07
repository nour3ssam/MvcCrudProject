using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AspNetMvcCrud.Models;
using AspNetMvcCrud.Repository;
using AspNetMvcCrud.ViewModel;

namespace AspNetMvcCrud.Controllers
{
    [Authorize]
    public class CourseController : Controller
    {
        private readonly ICourseRepo _courseRepo;
        public CourseController(ICourseRepo courseRepo)
        {
            _courseRepo = courseRepo;
        }


        public IActionResult UniqueName(string Name, int Id)
        {
            bool exists = _courseRepo.IsUniqueName(Name, Id);
            if (exists)
            {
                return Json(false);
            }

            return Json(true);
        }

        public IActionResult MinDegree(int MinDegree, int? Degree)
        {
            if (Degree == null)
                return Json("You must Enter Degree first");

            if (MinDegree > Degree)
                return Json("MinDegree cannot be bigger than Full Degree");

            if (Degree == 0 && MinDegree == 0)
                return Json("Both Degree and MinDegree cannot be 0");

            return Json(true); 
        

        }

        // Course/index
        public IActionResult index()
        {
            List<Course> courses = _courseRepo.GetAll();
            return View(courses);
        }

        // Course/Add
        public IActionResult Add()
        {
            return View();
        }



        [HttpPost]
        public IActionResult SaveAdd(CourseViewModel courseCourseViewModel)
        {
            if (ModelState.IsValid)
            {
                Course course = new Course
                {
                    Name = courseCourseViewModel.Name,
                    Degree = courseCourseViewModel.Degree,
                    MinDegree = courseCourseViewModel.MinDegree,
                    Hours = courseCourseViewModel.Hours,
            

                };

                _courseRepo.Add(course);
                _courseRepo.Save(); 
                return RedirectToAction("Index");
            }


            return View("Add", courseCourseViewModel);
        }



        public IActionResult Edit(int id)
        {
            Course course = _courseRepo.GetById(id);
            CourseViewModel courseCourseViewModel = new CourseViewModel
            {
                Id = course.Id,
                Name = course.Name,
                Degree = course.Degree,
                MinDegree = course.MinDegree,
                Hours = course.Hours,
            };
            return View(courseCourseViewModel);
        }




        [HttpPost]
        public IActionResult SaveEdit(CourseViewModel courseViewModel, int id)
        {

            if (ModelState.IsValid)
            {
                Course OldCourse = _courseRepo.GetById(id); 
                OldCourse.Name = courseViewModel.Name;
                OldCourse.Degree = courseViewModel.Degree;
                OldCourse.MinDegree = courseViewModel.MinDegree;
                OldCourse.Hours = courseViewModel.Hours;
                _courseRepo.Save();
                return RedirectToAction("Index");
            }
            return View("Edit", courseViewModel);
        }


        // Department/Delete
        public IActionResult Delete(int id)
        {
            _courseRepo.Delete(id);
            _courseRepo.Save();
            return RedirectToAction("Index");
        }





    }
}
