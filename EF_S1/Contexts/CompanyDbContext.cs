using Microsoft.EntityFrameworkCore;
using EF_S1.Models; 

namespace EF_S1.Contexts
{
    public class CompanyDbContext : DbContext
    {
        public CompanyDbContext() : base()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured) 
            {
                optionsBuilder.UseSqlServer("Server=.;Database=CompanyDbG01;Trusted_Connection=True;");
            }
        }

        public DbSet<Employee> Employees { get; set; }
    }
}
