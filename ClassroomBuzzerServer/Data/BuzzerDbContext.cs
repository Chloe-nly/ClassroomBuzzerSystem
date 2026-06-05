using ClassroomBuzzerServer.Models;
using Microsoft.EntityFrameworkCore;

namespace ClassroomBuzzerServer.Data;

internal sealed class BuzzerDbContext : DbContext
{
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();

    public DbSet<Question> Questions => Set<Question>();

    public DbSet<BuzzRecord> BuzzRecords => Set<BuzzRecord>();

    public DbSet<AnswerRecord> AnswerRecords => Set<AnswerRecord>();

    public DbSet<LoginLog> LoginLogs => Set<LoginLog>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            @"Server=(localdb)\MSSQLLocalDB;Database=ClassroomBuzzerDb;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Role).HasMaxLength(20).IsRequired();
            entity.Property(e => e.UserNo).HasMaxLength(50).IsRequired();
            entity.Property(e => e.UserName).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Password).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => new { e.Role, e.UserNo }).IsUnique();
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.QuestionType).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Content).HasMaxLength(500).IsRequired();
            entity.Property(e => e.OptionA).HasMaxLength(200);
            entity.Property(e => e.OptionB).HasMaxLength(200);
            entity.Property(e => e.OptionC).HasMaxLength(200);
            entity.Property(e => e.OptionD).HasMaxLength(200);
            entity.Property(e => e.CorrectAnswer).HasMaxLength(10);
        });

        modelBuilder.Entity<BuzzRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.StudentNo).HasMaxLength(50).IsRequired();
            entity.Property(e => e.StudentName).HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<AnswerRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.StudentNo).HasMaxLength(50).IsRequired();
            entity.Property(e => e.StudentName).HasMaxLength(50).IsRequired();
            entity.Property(e => e.SubmitAnswer).HasMaxLength(10).IsRequired();
        });

        modelBuilder.Entity<LoginLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Role).HasMaxLength(20).IsRequired();
            entity.Property(e => e.UserNo).HasMaxLength(50).IsRequired();
            entity.Property(e => e.UserName).HasMaxLength(50).IsRequired();
            entity.Property(e => e.IpAddress).HasMaxLength(100);
        });
    }
}
