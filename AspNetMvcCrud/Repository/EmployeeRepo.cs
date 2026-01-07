using Microsoft.EntityFrameworkCore;
using AspNetMvcCrud.Models;

namespace AspNetMvcCrud.Repository
{
    public class EmployeeRepo : IEmployeeRepo
    {

        private readonly StoreContext _storeContext;
        public EmployeeRepo(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }
        public void Add(Employee employee)
        {
            _storeContext.Employees.Add(employee);

        }
        public void Update(Employee employee)
        {
            _storeContext.Employees.Update(employee);

        }
        public void Delete(int id)
        {
            Employee employee = GetById(id);
            _storeContext.Employees.Remove(employee);

        }
        public List<Employee> GetAll()
        {
            return _storeContext.Employees.ToList();

        }
        public List<Employee> GetAllWithDepartment()
        {
            return _storeContext.Employees
                           .Include(e => e.Dept)
                           .ToList();
        }
        public Employee GetById(int id)
        {
            return _storeContext.Employees.FirstOrDefault(d => d.Id == id);

        }
        public void Save()
        {
            _storeContext.SaveChanges();
        }
    }
}


