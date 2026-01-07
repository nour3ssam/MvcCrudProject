
using AspNetMvcCrud.Models;

namespace AspNetMvcCrud.Repository
{
    public class CourseStudentRepo : ICourseStudentRepo
    {
        private readonly StoreContext _storeContext;
        public CourseStudentRepo(StoreContext storeContext)
        {
           _storeContext =  storeContext;
        }

        public CourseStudent Find(int StudentId, int CourseId)
        {
            return _storeContext.CourseStudent.Find(StudentId, CourseId);
        }

        public List<CourseStudent> GetCoursesById(int id)
        {
            return _storeContext.CourseStudent.Where(sc => sc.CourseId == id).ToList();


        }

        public List<CourseStudent> GetStudentsById(int id)
        {
            return _storeContext.CourseStudent.Where(sc => sc.StudentId == id).ToList();
        }

    }
}
