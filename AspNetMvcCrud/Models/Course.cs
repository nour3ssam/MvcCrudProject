using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace AspNetMvcCrud.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Degree { get; set; }
        public int MinDegree { get; set; }
        public int Hours { get; set; }

        // public ICollection<Student> Students { get; set; }

        public ICollection<CourseStudent> CourseStudents { get; set; }
    }
}
