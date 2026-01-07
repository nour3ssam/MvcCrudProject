using AspNetMvcCrud.Models;

namespace AspNetMvcCrud.Repository
{
    public interface ICourseRepo
    {
        public void Add(Course course);
        public void Update(Course course);
        public void Delete(int id);
        public List<Course> GetAll();
        public Course GetById(int id);
        public void Save();
        public bool IsUniqueName(string name, int id);

    }
}
