using Microsoft.EntityFrameworkCore;
using TechMoveWebApp.Models;

namespace TechMoveWebApp.Data
{
    public class TechMoveDbContext : DbContext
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
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ServiceRequest>()
                .Property(s => s.Cost)
                .HasColumnType("decimal(10, 2)");

            modelBuilder.Entity<Contract>()
                .ToTable(t => t.HasCheckConstraint("CK_Contract_Status", "[Status] IN ('Draft', 'Active', 'Expired')"));
        }
    }
}