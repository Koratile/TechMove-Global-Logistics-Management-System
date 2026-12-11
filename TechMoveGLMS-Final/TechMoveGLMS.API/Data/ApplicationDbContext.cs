using Microsoft.EntityFrameworkCore;
using TechMoveGLMS.API.Models;

namespace TechMoveGLMS.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Fix for database triggers (from your Part 2)
            modelBuilder.Entity<Contract>()
                .ToTable(tb => tb.UseSqlOutputClause(false));
            modelBuilder.Entity<Client>()
                .ToTable(tb => tb.UseSqlOutputClause(false));
            modelBuilder.Entity<ServiceRequest>()
                .ToTable(tb => tb.UseSqlOutputClause(false));

            // Email must be unique
            modelBuilder.Entity<Client>()
                .HasIndex(c => c.Email)
                .IsUnique();

            // Status max length
            modelBuilder.Entity<Contract>()
                .Property(c => c.Status)
                .HasMaxLength(20);

            // Relationship: Client → Contracts (one-to-many)
            // DeleteBehavior.Restrict prevents deleting a client with contracts
            modelBuilder.Entity<Contract>()
                .HasOne(c => c.Client)
                .WithMany(c => c.Contracts)
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relationship: Contract → ServiceRequests (one-to-many)
            modelBuilder.Entity<ServiceRequest>()
                .HasOne(s => s.Contract)
                .WithMany(c => c.ServiceRequests)
                .HasForeignKey(s => s.ContractId)
                .OnDelete(DeleteBehavior.Restrict);

            // Decimal precision for ServiceRequest amounts
            modelBuilder.Entity<ServiceRequest>()
                .Property(sr => sr.USDAmount)
                .HasColumnType("decimal(18,2)");
            modelBuilder.Entity<ServiceRequest>()
                .Property(sr => sr.ZARAmount)
                .HasColumnType("decimal(18,2)");
            modelBuilder.Entity<ServiceRequest>()
                .Property(sr => sr.ExchangeRateUsed)
                .HasColumnType("decimal(18,4)");
        }
    }
}
