using AspNetMvcCrud.Models;

namespace AspNetMvcCrud.Repository
{
    public interface IStudentRepo
    {
        public void Add(Student student);
        public void Update(Student student);
        public void Delete(int id);
        public List<Student> GetAll();
        public Student GetById(int id);
        public void Save();
    }
}
