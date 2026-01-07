using Microsoft.AspNetCore.Mvc;
using AspNetMvcCrud.Models;
using System.ComponentModel.DataAnnotations;

namespace AspNetMvcCrud.ViewModel
{
    public class DepartmentViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "The Name field is required.")]
        [UniqueNameDepartment] // server side
        [Remote(action:"UniqueName",controller:"Department", AdditionalFields = nameof(Id), ErrorMessage = "Name is already taken")]
        public string Name { get; set; }

        [Required(ErrorMessage = "The City field is required.")]
        [RegularExpression("^(Cairo|cairo|Giza|giza|Alexandria|alexandria|Assuit|assuit|Sohag|sohag)$",
         ErrorMessage = "City must be inside Egypt.")]
        public string City { get; set; }
    }
}
