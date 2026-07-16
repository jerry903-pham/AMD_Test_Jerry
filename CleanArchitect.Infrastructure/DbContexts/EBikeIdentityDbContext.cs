using CleanArchitect.Common.Configs;
using CleanArchitect.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitect.Infrastructure.DbContexts
{
    public class EBikeIdentityDbContext : IdentityDbContext
    {
        public EBikeIdentityDbContext(DbContextOptions<EBikeIdentityDbContext> options)
        : base(options)
        { }

        //=== Khai bao DbSet ===//
        public DbSet<EBikeUser> BikeUsers { get; set; }
        public DbSet<EBikeRole> BikeRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EBikeUser>()
                .Property(p => p.FullName)
                .HasMaxLength(MaxLengths.FullName);
            modelBuilder.Entity<EBikeUser>()
                .Property(p => p.Avatar)
                .HasMaxLength(MaxLengths.FileName);

            modelBuilder.Entity<EBikeRole>()
                .Property(p => p.Description)
                .HasMaxLength(MaxLengths.Description);
        }
    }
}
