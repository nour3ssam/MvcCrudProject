using AspNetMvcCrud.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AspNetMvcCrud.ViewModel
{
    public class EmployeeViewModel
    {
        [Required(ErrorMessage = "The Name field is required.")]
        [MaxLength(20 , ErrorMessage ="Name Must be less than 20 letter ")]
        [MinLength(2, ErrorMessage = "Name Must be More than 1 letter ")]
        public string Name { get; set; }

        [Required(ErrorMessage = "The Age field is required.")]
        [Range(minimum: 20, maximum: 50 , ErrorMessage ="Out Of Range")]
        public int? Age { get; set; }

        [Required(ErrorMessage = "The Email field is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "The Address field is required.")]
        [RegularExpression("^(Cairo|cairo|Giza|giza|Alexandria|alexandria|Assuit|assuit|Sohag|sohag)$",
         ErrorMessage = "City must be inside Egypt.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "The Salary field is required.")]
        [Range(minimum: 5000, maximum: 100000, ErrorMessage = "Out Of Range")]
        public decimal? Salary { get; set; }

        [RegularExpression(@".*\.(jpg|png)$", ErrorMessage = "Only .jpg or .png files are allowed")]
        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "The Department Name field is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "You must choose one department")]
        public int DeptId { get; set; }
    }
}
