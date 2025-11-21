using API_G02.Entities;
using Microsoft.EntityFrameworkCore;

namespace API_G02.Data.DbContexts
{
    public class SocietyDbContext:DbContext
    {
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }

        // Don't create   ASK 
        public SocietyDbContext(DbContextOptions options):base(options)
        {
            
        }
    }
}
