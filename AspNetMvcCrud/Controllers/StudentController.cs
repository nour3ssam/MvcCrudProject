using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using AspNetMvcCrud.Models;
using AspNetMvcCrud.Repository;
using AspNetMvcCrud.ViewModel;
using System.Collections.Generic;
using System.Drawing;
using System.Xml.Linq;

namespace AspNetMvcCrud.Controllers
{
    [Authorize]
    public class StudentController : Controller
    {
     

        private readonly IStudentRepo studentRepo;
        private readonly ICourseRepo courseRepo;
        private readonly ICourseStudentRepo courseStudentRepo;


        public StudentController(IStudentRepo _studentRepo, ICourseRepo _courseRepo , ICourseStudentRepo _courseStudentRepo)
        {
            courseStudentRepo = _courseStudentRepo;
            studentRepo = _studentRepo;
            courseRepo = _courseRepo;
        }


        //  Student/ShowResult?StudentId=1&CourseId=6
        public IActionResult ShowResult(int StudentId, int CourseId)
        {
            CourseStudent courseStudent = courseStudentRepo.Find(StudentId, CourseId);

            Student student = studentRepo.GetById(StudentId);
            Course course = courseRepo.GetById(CourseId);

            StudentNameWithCourseNameViewModel studentNameWithCourseNameViewModel = new StudentNameWithCourseNameViewModel();
            studentNameWithCourseNameViewModel.StudentName = student.Name;
            studentNameWithCourseNameViewModel.CourseName = course.Name;
            studentNameWithCourseNameViewModel.Degree = courseStudent.StudentDegreeInCourse;
            studentNameWithCourseNameViewModel.FullDegree = course.Degree;
            studentNameWithCourseNameViewModel.MinDegree = course.MinDegree;


            if (studentNameWithCourseNameViewModel.Degree >= course.MinDegree)
            {
                studentNameWithCourseNameViewModel.color = "green";
                studentNameWithCourseNameViewModel.Status = "Pass";
            }
            else
            {
                studentNameWithCourseNameViewModel.color = "red";
                studentNameWithCourseNameViewModel.Status = "Fail";
            }
            return View(studentNameWithCourseNameViewModel);

        }

        //  Student/GetCourseResults?Id=2
        //  Student/GetCourseResults/2

        public IActionResult GetCourseResults(int Id)
        {
            Course course = courseRepo.GetById(Id);
            ViewBag.CourseName = course.Name;

            List<StudentNameWithCourseNameViewModel> studentNameWithCourseNameViewModel = new List<StudentNameWithCourseNameViewModel>();

            List<CourseStudent> CourseStudent = courseStudentRepo.GetCoursesById(Id);
            
            foreach (var item in CourseStudent)
            {
                Student _student = studentRepo.GetById(item.StudentId);
                bool isPassed = item.StudentDegreeInCourse >= course.MinDegree;
                studentNameWithCourseNameViewModel.Add(new StudentNameWithCourseNameViewModel
                {
                    MinDegree = course.MinDegree,
                    FullDegree=course.Degree,
                    CourseName = course.Name,
                    StudentName = _student.Name,
                    Degree = item.StudentDegreeInCourse,
                    Status = isPassed ? "Pass" : "Fail",
                    color = isPassed ? "green": "red",
                });
            }
            return View(studentNameWithCourseNameViewModel);

        }




        //  Student/GetStudentResults/1
        public IActionResult GetStudentResults(int Id)
        {
            Student student = studentRepo.GetById(Id);
            ViewBag.StudentName = student.Name;

            List<StudentNameWithCourseNameViewModel> studentNameWithCourseNameViewModel = new List<StudentNameWithCourseNameViewModel>();

            List<CourseStudent> CourseStudent = courseStudentRepo.GetStudentsById(Id);
            foreach (var item in CourseStudent)
            {
                Course _Course = courseRepo.GetById(item.CourseId);
                bool isPassed = item.StudentDegreeInCourse >= _Course.MinDegree;
                studentNameWithCourseNameViewModel.Add(new StudentNameWithCourseNameViewModel
                {
                    MinDegree = _Course.MinDegree,
                    FullDegree = _Course.Degree,
                    CourseName = _Course.Name,
                    Degree = item.StudentDegreeInCourse,
                    Status = isPassed ? "Pass" : "Fail",
                    color = isPassed ? "green" : "red",
                });
            }
            return View(studentNameWithCourseNameViewModel);


        }





        // Student/index
        public IActionResult index()
        {
            List<Student> students = studentRepo.GetAll(); 
            return View(students);
        }

        // Student/Add
        public IActionResult Add()
        {
            return View();
        }



        [HttpPost]
        public IActionResult SaveAdd(StudentViewModel studentViewModel)
        {
            if (ModelState.IsValid)
            {
                var student = new Student
                {
                    Name = studentViewModel.Name,
                    Age = studentViewModel.Age.Value,
                    Email = studentViewModel.Email,
                    Address = studentViewModel.Address,
                    ImgUrl = string.IsNullOrEmpty(studentViewModel.ImageUrl) ? "default.jpg" : studentViewModel.ImageUrl
                };

                studentRepo.Add(student);
                studentRepo.Save();
                return RedirectToAction("Index");
            }

            return View("Add", studentViewModel);
        }



        public IActionResult Edit(int id)
        {
            Student student = studentRepo.GetById(id);
            StudentViewModel studentViewModel = new StudentViewModel
            {
                Name = student.Name,
                Age = student.Age,
                Email = student.Email,
                Address = student.Address, 
                ImageUrl = student.ImgUrl
            };
            ViewBag.StudentId = student.Id;
            return View(studentViewModel);

        }




        [HttpPost]
        public IActionResult SaveEdit(StudentViewModel studentViewModel, int id)
        {
            if (ModelState.IsValid)
            {
                Student student = studentRepo.GetById(id); 
                student.Name = studentViewModel.Name;
                student.Age = studentViewModel.Age.Value;
                student.Email = studentViewModel.Email;
                student.Address = studentViewModel.Address;
                student.ImgUrl = string.IsNullOrEmpty(studentViewModel.ImageUrl) ? "default.jpg" : studentViewModel.ImageUrl;

                studentRepo.Save();
                return RedirectToAction("Index");
            }
            ViewBag.StudentId = id;
            return View("Edit", studentViewModel);
           
        }


        // Department/Delete
        public IActionResult Delete(int id)
        {
            studentRepo.Delete(id);
            studentRepo.Save();
            return RedirectToAction("Index");
        }




    }
}
