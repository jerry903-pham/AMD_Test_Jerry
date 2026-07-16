
using CleanArchitect.Domain.Entities.PollVoting;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitect.Infrastructure.DbContexts
{
    public class EBikeShopDbContext : DbContext
    {
        //=== Step 1: Constructor ===//
        public EBikeShopDbContext(DbContextOptions<EBikeShopDbContext> options)
        : base(options)
        {
            //=== Không cần khai báo gì thêm ===//
        }

        //=== Step 2: Khai báo DbSet ===//
        
        public DbSet<Poll> Polls { get; set; }
        public DbSet<PollOption> PollOptions { get; set; }
        public DbSet<PollVote> PollVotes { get; set; }

        //=== Step 3: Khai báo OnConfiguring (nếu cần) ===//

        //=== Step 4: Khai báo OnModelCreating ===//
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== Student =====
            

            modelBuilder.Entity<Poll>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(250);
                entity.Property(e => e.Description).HasMaxLength(2000);
                entity.Property(e => e.CreatedById).HasMaxLength(450);
                entity.Property(e => e.UpdatedById).HasMaxLength(450);
                entity.HasMany(e => e.Options)
                      .WithOne(e => e.Poll)
                      .HasForeignKey(e => e.PollId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.Questions)
                      .WithOne(e => e.Poll)
                      .HasForeignKey(e => e.PollId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.Votes)
                      .WithOne(e => e.Poll)
                      .HasForeignKey(e => e.PollId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PollOption>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Text).IsRequired().HasMaxLength(500);
                entity.HasMany(e => e.Votes)
                      .WithOne(e => e.Option)
                      .HasForeignKey(e => e.OptionId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<PollQuestion>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Prompt).IsRequired().HasMaxLength(1000);
                entity.HasMany(e => e.Options)
                      .WithOne(e => e.Question)
                      .HasForeignKey(e => e.QuestionId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.Votes)
                      .WithOne(e => e.Question)
                      .HasForeignKey(e => e.QuestionId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PollQuestionOption>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Text).IsRequired().HasMaxLength(500);
                entity.HasMany(e => e.Votes)
                      .WithOne(e => e.QuestionOption)
                      .HasForeignKey(e => e.QuestionOptionId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PollVote>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ResponseText).HasMaxLength(2000);
                entity.Property(e => e.UserId).HasMaxLength(450);
                entity.Property(e => e.IpAddress).HasMaxLength(45);
                entity.Property(e => e.UserAgent).HasMaxLength(500);
            });

        }



    }

}
