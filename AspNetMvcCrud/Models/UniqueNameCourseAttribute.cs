using AspNetMvcCrud.ViewModel;
using System.ComponentModel.DataAnnotations;

namespace AspNetMvcCrud.Models
{
    public class UniqueNameCourseAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            StoreContext storeContext = new StoreContext();
            if (value == null)
            {
                return ValidationResult.Success;
            }

            else
            {
                var courseVM = (CourseViewModel)validationContext.ObjectInstance;
                string course = value.ToString();
                var courseDB = storeContext.Courses.FirstOrDefault(d => d.Name == course && d.Id != courseVM.Id);
                if (courseDB != null)
                {
                    return new ValidationResult(ErrorMessage = "Name is already taken");
                }
                else
                {
                    return ValidationResult.Success;
                }
            }


         
        }
    }
}
