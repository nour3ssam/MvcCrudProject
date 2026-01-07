namespace AspNetMvcCrud.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string  Name { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string ImgUrl { get; set; }

        //public ICollection<Course> Courses { get; set; }
        public ICollection<CourseStudent> CourseStudents { get; set; }
    }
}
