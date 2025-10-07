using EMS.Models.Estate;
using Microsoft.EntityFrameworkCore;

namespace EMS.Data.Configurations
{
    public static class ModelBuilderExtensions
    {
        public static void ConfigureEstateModels(this ModelBuilder modelBuilder)
        {
            // HouseUnit → PrincipalResident (1-to-1 optional)
            modelBuilder.Entity<HouseUnit>()
                .HasOne(u => u.PrincipalResident)
                .WithMany()
                .HasForeignKey(u => u.PrincipalResidentId)
                .OnDelete(DeleteBehavior.SetNull); // If resident is deleted, clear ref

            // Resident → HouseUnit (required)
            modelBuilder.Entity<Resident>()
                .HasOne(r => r.HouseUnit)
                .WithMany(u => u.Residents)
                .HasForeignKey(r => r.HouseUnitId)
                .OnDelete(DeleteBehavior.Cascade);

            // Resident.CreatedBy FK to ApplicationUser.Id (optional)
            modelBuilder.Entity<Resident>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
