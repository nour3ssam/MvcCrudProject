using System.ComponentModel.DataAnnotations;

namespace AspNetMvcCrud.ViewModel.Identity
{
    public class RoleViewModel
    {
        [Required(ErrorMessage = "The Name field is required.")]
        [MaxLength(20, ErrorMessage = "Name Must be less than 20 letter ")]
        [MinLength(2, ErrorMessage = "Name Must be More than 1 letter ")]
        public string Name { get; set; }
    }
}
