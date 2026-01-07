using Microsoft.AspNetCore.Mvc;
using AspNetMvcCrud.Models;
using System.ComponentModel.DataAnnotations;

namespace AspNetMvcCrud.ViewModel
{
    public class CourseViewModel
    {
         public int Id { get; set; }
        [Required(ErrorMessage = "The Name field is required.")]
        [UniqueNameDepartment] // custom attribute server side only 
        [Remote(action: "UniqueName", controller: "Course", AdditionalFields = nameof(Id), ErrorMessage = "Name is already taken")]
        public string Name { get; set; }
        [Required(ErrorMessage = "The Degree field is required.")]
        [Range(minimum: 0, maximum: 100, ErrorMessage = "Out Of Range")]
        public int Degree { get; set; }

        [Required(ErrorMessage = "The MinDegree field is required.")]
        [Range(minimum: 0, maximum: 100, ErrorMessage = "Out Of Range")]
        [Remote(action: "MinDegree", controller: "Course", AdditionalFields = "Degree" , ErrorMessage = "MinDegree is bigger than Full Degree")]
        public int MinDegree { get; set; }
        [Required(ErrorMessage = "The Hours field is required.")]
        public int Hours { get; set; }
    }
}
