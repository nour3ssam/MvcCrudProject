using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using AspNetMvcCrud.ViewModel;
using System.Linq;
using System.ComponentModel.DataAnnotations;

namespace AspNetMvcCrud.Models
{
    public class UniqueNameDepartmentAttribute : ValidationAttribute
    {
      
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            StoreContext storeContext =new StoreContext();
            if (value == null)
            {
                return ValidationResult.Success;
            }

            else
            {
                var departmentVM = (DepartmentViewModel)validationContext.ObjectInstance;
                string department = value.ToString();
                var departmentDB = storeContext.Departments.FirstOrDefault(d => d.Name == department && d.Id != departmentVM.Id);
                if (departmentDB != null)
                {
                    return new ValidationResult(ErrorMessage = "Name is already taken");
                }
                else
                {
                    return ValidationResult.Success;
                }
            }


            // Genaric code not implement 

            //var VM = validationContext.ObjectInstance;
            //var currentId = VM.GetType().GetProperty("Id")?.GetValue(VM);

            ////var idProperty = validationContext.ObjectType.GetProperty("Id");
            ////var currentId = idProperty?.GetValue(validationContext.ObjectInstance) ?? 0;

            //string ValueName = value.ToString();

            //// var dbset = storeContext.Set<EntityType>();
            //var dbset = storeContext.Set(EntityType).AsQueryable().Cast<object>().ToList();
            //foreach (var entity in dbset)
            //{
            //    var nameProp = entity.GetType().GetProperty("Name")?.GetValue(entity)?.ToString();
            //    var idProp = entity.GetType().GetProperty("Id")?.GetValue(entity);

            //    if (nameProp == ValueName && idProp != currentId)
            //    {
            //        return new ValidationResult(ErrorMessage ?? "Name is already taken");
            //    }
            //}
            //return ValidationResult.Success;

        }
    }
}
