using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AspNetMvcCrud.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int Age { get; set; }

        public string Email { get; set; }
        public string Address { get; set; }

        public decimal Salary{ get; set; }

        public string ImageUrl { get; set; } 

        [ForeignKey("Dept")]
        public int DeptId { get; set; }
        public Department Dept { get; set; } // by default forienKey DeptId



    }
}
