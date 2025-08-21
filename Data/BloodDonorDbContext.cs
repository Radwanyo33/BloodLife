using Microsoft.EntityFrameworkCore;

namespace BloodDonor.Mvc.Data
{
    public class BloodDonorDbContext : DbContext
    {
        public BloodDonorDbContext(DbContextOptions<BloodDonorDbContext> options)
            : base(options)
        {
        }
        public DbSet<Models.BloodDonor> BloodDonors { get; set; }
        public DbSet<Models.Donation> Donations { get; set; }
       /* protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Models.BloodDonor>()
                .HasMany(d => d.Donations)
                .WithOne()
                .HasForeignKey(d => d.BloodDonorId);
        }*/
    }
}
