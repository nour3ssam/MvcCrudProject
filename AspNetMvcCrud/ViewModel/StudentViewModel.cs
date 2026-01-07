using System.ComponentModel.DataAnnotations;

namespace AspNetMvcCrud.ViewModel
{
    public class StudentViewModel
    {
        [Required(ErrorMessage = "The Name field is required.")]
        [MaxLength(20, ErrorMessage = "Name Must be less than 20 letter ")]
        [MinLength(2, ErrorMessage = "Name Must be More than 1 letter ")]
        public string Name { get; set; }

        [Required(ErrorMessage = "The Age field is required.")]
        [Range(minimum: 20, maximum: 50, ErrorMessage = "Out Of Range")]
        public int? Age { get; set; }

        [Required(ErrorMessage = "The Email field is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "The Address field is required.")]
        [RegularExpression("^(Cairo|cairo|Giza|giza|Alexandria|alexandria|Assuit|assuit|Sohag|sohag)$",
         ErrorMessage = "City must be inside Egypt.")]
        public string Address { get; set; }


        [RegularExpression(@".*\.(jpg|png)$", ErrorMessage = "Only .jpg or .png files are allowed")]
        public string? ImageUrl { get; set; }

       
    }
}
