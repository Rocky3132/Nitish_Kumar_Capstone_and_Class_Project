using Microsoft.EntityFrameworkCore;

namespace WebApplication3.Models
{
    public class StudentContext:DbContext

    {
       public  StudentContext(DbContextOptions<StudentContext> options) : base(options) { }
        public DbSet<Student> students { get; set; }
        public DbSet<Parent> parents { get; set; }
        public DbSet<Admin> admins { get; set; }
        public DbSet<Professor> professors { get; set; }
        public DbSet<Subject> subjects { get; set; }  
 
        

    }
}
