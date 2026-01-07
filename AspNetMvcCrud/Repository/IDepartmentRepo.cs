using AspNetMvcCrud.Models;

namespace AspNetMvcCrud.Repository
{
    public interface IDepartmentRepo
    {
        public void Add(Department department);

        public void Update(Department department);

        public void Delete(int id);

        public List<Department> GetAll();

        public Department GetById(int id);

        public void Save();
        public bool IsUniqueName(string name, int id);


    }
}
