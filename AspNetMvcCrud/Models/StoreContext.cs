using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AspNetMvcCrud.Models
{
    public class StoreContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<CourseStudent> CourseStudent { get; set; }
          public DbSet<Course> Courses { get; set; }
           public DbSet<Student> Students { get; set; }

        public StoreContext() : base()
        {

        }
        public StoreContext(DbContextOptions options):base(options) 
        {
            
        }





        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=MyDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>()
                .HasMany(d => d.Employees)
                .WithOne(e=>e.Dept)
                .HasForeignKey(e=>e.DeptId)
                .OnDelete(DeleteBehavior.Cascade);


                modelBuilder.Entity<Employee>()
                .Property(e => e.ImageUrl)
                .HasDefaultValue("default.jpg");







            modelBuilder.Entity<CourseStudent>()
             .HasOne(cs => cs.Course)
              .WithMany(c => c.CourseStudents)
             .HasForeignKey(cs => cs.CourseId);

            modelBuilder.Entity<CourseStudent>()
                .HasOne(cs => cs.student)
                .WithMany(s => s.CourseStudents)
                .HasForeignKey(cs => cs.StudentId);

            modelBuilder.Entity<CourseStudent>()
                .HasKey(CS => new { CS.StudentId, CS.CourseId });










            base.OnModelCreating(modelBuilder);
        }


    }
}
