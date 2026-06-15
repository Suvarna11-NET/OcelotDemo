using CustomerWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerWebApi
{
    public class CustomerDbContext : DbContext
    {

        public CustomerDbContext(
    DbContextOptions<CustomerDbContext> dbContextOptions)
    : base(dbContextOptions)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>()
.ToTable("Customer", "dbo");
        }
    }
}