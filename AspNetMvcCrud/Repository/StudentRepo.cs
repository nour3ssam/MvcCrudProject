using AspNetMvcCrud.Models;

namespace AspNetMvcCrud.Repository
{
    public class StudentRepo : IStudentRepo
    {
        private readonly StoreContext _storeContext;
        public StudentRepo(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }
        public void Add(Student student)
        {
            _storeContext.Students.Add(student);

        }
        public void Update(Student student)
        {
            _storeContext.Students.Update(student);

        }
        public void Delete(int id)
        {
            Student student = GetById(id);
            _storeContext.Students.Remove(student);

        }
        public List<Student> GetAll()
        {
            return _storeContext.Students.ToList();

        }

        public Student GetById(int id)
        {
            return _storeContext.Students.FirstOrDefault(d => d.Id == id);

        }
        public void Save()
        {
            _storeContext.SaveChanges();
        }
    }
}

