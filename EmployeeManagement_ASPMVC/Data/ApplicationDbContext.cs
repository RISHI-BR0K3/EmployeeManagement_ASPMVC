using Microsoft.EntityFrameworkCore;
using EmployeeManagement_ASPMVC.Models.Entity;

namespace EmployeeManagement_ASPMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}
