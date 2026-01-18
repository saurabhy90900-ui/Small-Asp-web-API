using EmployeeApi.Models;
using Microsoft.EntityFrameworkCore;
namespace EmployeeApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // base.OnModelCreating(modelBuilder);
            // modelBuilder.Entity<Emp>(e =>
            // {
            //     e.HashOne(x => x.manager)
            //     .WithMany(x => x.Emp)
            //     .HashForeignKey(x => x.mid)
            //     .OnDelete(DeleteBehaviour.Restrict);
            // });

        }
    }
}