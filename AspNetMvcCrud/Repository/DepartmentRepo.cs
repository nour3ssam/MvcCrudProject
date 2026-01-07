using Microsoft.EntityFrameworkCore;
using AspNetMvcCrud.Models;

namespace AspNetMvcCrud.Repository
{
    public class DepartmentRepo : IDepartmentRepo
    {
        private readonly StoreContext _storeContext;
        public DepartmentRepo(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }
        public void Add(Department department)
        {
            _storeContext.Departments.Add(department);

        }
        public void Update(Department department)
        {
            _storeContext.Departments.Update(department);

        }
        public void Delete(int id)
        {
            Department department = GetById(id);
            _storeContext.Departments.Remove(department);

        }
        public List<Department> GetAll()
        {
            return _storeContext.Departments.ToList();

        }
        public Department GetById(int id)
        {
            return _storeContext.Departments.FirstOrDefault(d => d.Id == id);

        }
        public void Save()
        {
            _storeContext.SaveChanges();
        }
        public bool IsUniqueName(string name, int id)
        {
            return _storeContext.Departments.Any(d => d.Name == name && d.Id != id);
        }
    }
}
