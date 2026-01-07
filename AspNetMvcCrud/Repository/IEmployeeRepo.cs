using AspNetMvcCrud.Models;

namespace AspNetMvcCrud.Repository
{
    public interface IEmployeeRepo
    {
        public void Add(Employee employee);

        public void Update(Employee employee);

        public void Delete(int id);

        public List<Employee> GetAll();

        public List<Employee> GetAllWithDepartment();

        public Employee GetById(int id);

        public void Save();
      
    }
}

