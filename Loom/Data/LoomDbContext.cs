using Microsoft.EntityFrameworkCore;
using Loom.Models;

namespace Loom.Data
{
    public class LoomDbContext : DbContext
    {
        public LoomDbContext(DbContextOptions<LoomDbContext> options) : base(options) { }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerImage> CustomerImages { get; set; }
        public DbSet<Lead> Leads { get; set; }
        public DbSet<LeadImage> LeadImages { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>() 
                .HasMany(c => c.Images)
                .WithOne(i => i.Customer)
                .HasForeignKey(i => i.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Lead>()
                .HasMany(l => l.Images)
                .WithOne(i => i.Lead)
                .HasForeignKey(i => i.LeadId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
