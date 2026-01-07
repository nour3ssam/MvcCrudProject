using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace AspNetMvcCrud.ViewModel.Identity
{
    public class AdminRegisterViewModel
    {
        [Required(ErrorMessage = "The User Name field is required.")]
        [MaxLength(20, ErrorMessage = "Name Must be less than 20 letter ")]
        [MinLength(2, ErrorMessage = "Name Must be More than 1 letter ")]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Remote(action: "RegisterValidatePassword", controller: "Account")]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "The Confirm Password field is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [Remote(action: "RegisterUniqueEmail", controller: "Account", ErrorMessage = "Email is already taken")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please select a Role.")]
        public string Role { get; set; } 





    }
}
