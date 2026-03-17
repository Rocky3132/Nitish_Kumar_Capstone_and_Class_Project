using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
namespace MyFirstApi.Model
{
    
    
        public class EmpContext :DbContext
        {
            public EmpContext(DbContextOptions<EmpContext> options) : base(options)
            {

            }
            public DbSet<Department> departments { get; set; }
            public DbSet<Employee> Employees { get; set; }
        
    }
}
