using Microsoft.EntityFrameworkCore;
using DelightAppartment.Core.Models;

namespace DelightAppartment.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<ApartmentRequest> ApartmentRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ApartmentRequest>().ToTable("ApartmentRequests");
        }
    }
}