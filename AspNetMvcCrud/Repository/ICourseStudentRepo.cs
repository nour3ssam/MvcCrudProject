using AspNetMvcCrud.Models;

namespace AspNetMvcCrud.Repository
{
    public interface ICourseStudentRepo
    {
        public List<CourseStudent> GetStudentsById(int id);
        public List<CourseStudent> GetCoursesById(int id );
        public CourseStudent Find(int StudentId , int CourseId);

    }
}
