using EmployeeManagerApp.Models;      // <- add this at the top if missing
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }   // your existing line(s)

        public DbSet<Equipment> Equipment { get; set; }  // <- paste here
    }
}