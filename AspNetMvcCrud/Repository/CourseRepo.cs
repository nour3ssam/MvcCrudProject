using AspNetMvcCrud.Models;

namespace AspNetMvcCrud.Repository
{
    public class CourseRepo : ICourseRepo
    {
        private readonly StoreContext _storeContext;
        public CourseRepo(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }


        public void Add(Course course)
        {
            _storeContext.Courses.Add(course);

        }
        public void Update(Course course)
        {
            _storeContext.Courses.Update(course);

        }
        public void Delete(int id)
        {
            Course course = GetById(id);
            _storeContext.Courses.Remove(course);

        }
        public List<Course> GetAll()
        {
            return _storeContext.Courses.ToList();

        }
        public Course GetById(int id)
        {
            return _storeContext.Courses.FirstOrDefault(d => d.Id == id);

        }
        public void Save()
        {
            _storeContext.SaveChanges();
        }
        public bool IsUniqueName(string name, int id)
        {
            return _storeContext.Courses.Any(d => d.Name == name && d.Id != id);
        }
    }
}

