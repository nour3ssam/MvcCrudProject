using System.ComponentModel.DataAnnotations.Schema;

namespace AspNetMvcCrud.Models
{
    public class CourseStudent
    {
        [ForeignKey("student")]
        public int StudentId { get; set; }
        [ForeignKey("Course")]
        public int CourseId { get; set; }
        public int StudentDegreeInCourse { get; set; }

        public Student student { get; set; }
        public Course Course { get; set; }
   


    }
}
