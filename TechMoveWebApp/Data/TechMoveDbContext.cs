using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TechMoveWebApp.Models;

namespace TechMoveWebApp.Data
{
    // Inherit from IdentityDbContext instead of DbContext
    public class TechMoveDbContext : IdentityDbContext
    {
        public TechMoveDbContext(DbContextOptions<TechMoveDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }
        public DbSet<ContractFile> ContractFiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // This base call is completely mandatory for Identity to work
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ServiceRequest>()
                .Property(s => s.LocalCost)
                .HasColumnType("decimal(10, 2)");

            modelBuilder.Entity<Contract>()
                .ToTable(t => t.HasCheckConstraint("CK_Contract_Status", "[Status] IN ('Draft', 'Active', 'Expired')"));
        }
    }
}