
using Microsoft.EntityFrameworkCore;
using University.Models;

namespace Diamond.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Student> students { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Server=DELL;Database=Schedule;TrustServerCertificate=True;Trusted_Connection=True");
        }
    }
}
