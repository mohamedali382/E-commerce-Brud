using Brud_Application.Server.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Brud_Application.Server.Data
{
    public class ApplicationDbContext : DbContext
    {   
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Users> Users { get; set; }
        public DbSet<Accounts> Accounts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Accounts>()
                .HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.User_id);
        }
    }
}