using E2E.Library.Models;
using Microsoft.EntityFrameworkCore;

namespace E2E.CustomerService.Data
{
    public class CustomerDbContext : DbContext
    {
        public CustomerDbContext(DbContextOptions<CustomerDbContext> options)
            : base(options)
        {
        }

        public DbSet<CustomerModel> Customers => Set<CustomerModel>();

        public DbSet<CustomerAddressModel> CustomerAddresses =>
            Set<CustomerAddressModel>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CustomerModel>()
                .HasMany(c => c.Addresses)
                .WithOne(a => a.Customer)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CustomerModel>()
                .HasIndex(c => c.IdentityUserId)
                .IsUnique();
        }

    }
}
