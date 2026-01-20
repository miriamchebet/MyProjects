using EMS.Data.Configurations;
using EMS.Models;
using EMS.Models.Accounts;
using EMS.Models.Admin;
using EMS.Models.Estate;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EMS.Data
{    
    public class ApplicationDbContext : IdentityDbContext
    {
        //internal readonly object HouseUnit;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Estate Management
        public DbSet<HouseUnit> Units { get; set; }
        public DbSet<Resident> Residents { get; set; }
        public DbSet<Homeowner> Owners { get; set; }
        public DbSet<Ownership> Ownership { get; set; }
        public DbSet<OwnershipDocument> Documents { get; set; }
        public DbSet<Member> members { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Visit> Visits { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Payable> Payables { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<UtilityCharge> UtilityCharges { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Block> Blocks { get; set; }
        public DbSet<Bills> Bills { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ConfigureEstateModels();

            modelBuilder.Entity<Ownership>()
                .HasKey(hh => new { hh.HomeownerId, hh.HouseUnitId });

            modelBuilder.Entity<Ownership>()
                .HasOne(hh => hh.Homeowner)
                .WithMany(h => h.OwnedUnits)
                .HasForeignKey(hh => hh.HomeownerId);

            modelBuilder.Entity<Ownership>()
                .HasOne(hh => hh.HouseUnit)
                .WithMany(h => h.Owners)
                .HasForeignKey(hh => hh.HouseUnitId);

            modelBuilder.Entity<OwnershipDocument>()
            .HasOne(d => d.Ownership)
            .WithMany(hh => hh.Documents)
            .HasForeignKey(d => new { d.HomeownerId, d.HouseUnitId });

            modelBuilder.Entity<Block>()
               .HasMany(b => b.HouseUnits)
               .WithOne(u => u.Blocks)
               .HasForeignKey(u => u.BlockId);


            modelBuilder.Entity<HouseUnit>()
                .HasOne(u => u.PrincipalResident)
                .WithMany() // not reverse-nav
                .HasForeignKey(u => u.PrincipalResidentId)
                .OnDelete(DeleteBehavior.SetNull); // if resident is deleted, clear FK

            modelBuilder.Entity<Invoice>()
     .HasMany(i => i.UtilityCharges)   
     .WithOne(u => u.Invoice)          
     .HasForeignKey(u => u.InvoiceId)
      .OnDelete(DeleteBehavior.Restrict); 
     //.OnDelete(DeleteBehavior.Cascade); 

        }
    }

}
