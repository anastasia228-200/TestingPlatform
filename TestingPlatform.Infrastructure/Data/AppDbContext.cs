using Microsoft.EntityFrameworkCore;
using TestingPlatform.Domain.Models;

namespace TestingPlatform.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<Direction> Directions => Set<Direction>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Test> Tests => Set<Test>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Answer> Answers => Set<Answer>();
    public DbSet<Attempt> Attempts => Set<Attempt>();
    public DbSet<StudentAnswer> StudentAnswers => Set<StudentAnswer>();
    public DbSet<TestResult> TestResults => Set<TestResult>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<UserAttemptAnswer> UserAttemptAnswers => Set<UserAttemptAnswer>();
    public DbSet<UserSelectedOption> UserSelectedOptions => Set<UserSelectedOption>();
    public DbSet<UserTextAnswer> UserTextAnswers => Set<UserTextAnswer>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Login).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Login).IsRequired();
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Email).IsRequired();
            entity.Property(u => u.FirstName).IsRequired();
            entity.Property(u => u.LastName).IsRequired();
            entity.Property(u => u.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(u => u.Student)
                .WithOne(s => s.User)
                .HasForeignKey<Student>(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Student configuration
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.HasIndex(s => s.UserId).IsUnique();
            entity.Property(s => s.Phone).IsRequired().HasMaxLength(30);
            entity.Property(s => s.VkProfileLink).IsRequired();

            entity.HasMany(s => s.Groups)
                .WithMany(g => g.Students)
                .UsingEntity(j => j.ToTable("StudentGroups"));

            entity.HasMany(s => s.Tests)
                .WithMany(t => t.Students)
                .UsingEntity(j => j.ToTable("StudentTests"));

            entity.HasMany(s => s.Attempts)
                .WithOne(a => a.Student)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(s => s.TestResults)
                .WithOne(tr => tr.Student)
                .HasForeignKey(tr => tr.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Project configuration
        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).IsRequired();

            entity.HasMany(p => p.Groups)
                .WithOne(g => g.Project)
                .HasForeignKey(g => g.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(p => p.Tests)
                .WithMany(t => t.Projects)
                .UsingEntity(j => j.ToTable("ProjectTests"));
        });

        // Course configuration
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired();

            entity.HasMany(c => c.Groups)
                .WithOne(g => g.Course)
                .HasForeignKey(g => g.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(c => c.Tests)
                .WithMany(t => t.Courses)
                .UsingEntity(j => j.ToTable("CourseTests"));
        });

        // Direction configuration
        modelBuilder.Entity<Direction>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Name).IsRequired();

            entity.HasMany(d => d.Groups)
                .WithOne(g => g.Direction)
                .HasForeignKey(g => g.DirectionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(d => d.Tests)
                .WithMany(t => t.Directions)
                .UsingEntity(j => j.ToTable("DirectionTests"));
        });

        // Group configuration
        modelBuilder.Entity<Group>(entity =>
        {
            entity.HasKey(g => g.Id);
            entity.HasIndex(g => g.Name).IsUnique();
            entity.Property(g => g.Name).IsRequired();

            entity.HasMany(g => g.Tests)
                .WithMany(t => t.Groups)
                .UsingEntity(j => j.ToTable("GroupTests"));
        });

        // Test configuration
        modelBuilder.Entity<Test>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Title).IsRequired();
            entity.Property(t => t.Description).IsRequired();
            entity.Property(t => t.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasMany(t => t.Questions)
                .WithOne(q => q.Test)
                .HasForeignKey(q => q.TestId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(t => t.Attempts)
                .WithOne(a => a.Test)
                .HasForeignKey(a => a.TestId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(t => t.TestResults)
                .WithOne(tr => tr.Test)
                .HasForeignKey(tr => tr.TestId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Question configuration
        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(q => q.Id);
            entity.Property(q => q.Text).IsRequired();
            entity.Property(q => q.Description).IsRequired();

            entity.HasMany(q => q.Answers)
                .WithOne(a => a.Question)
                .HasForeignKey(a => a.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(q => q.StudentAnswers)
                .WithOne(sa => sa.Question)
                .HasForeignKey(sa => sa.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Answer configuration
        modelBuilder.Entity<Answer>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Text).IsRequired();

            entity.HasMany(a => a.StudentAnswers)
                .WithOne(sa => sa.Answer)
                .HasForeignKey(sa => sa.AnswerId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Attempt configuration
        modelBuilder.Entity<Attempt>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.StartedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasMany(a => a.StudentAnswers)
                .WithOne(sa => sa.Attempt)
                .HasForeignKey(sa => sa.AttemptId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(a => a.TestResult)
                .WithOne(tr => tr.Attempt)
                .HasForeignKey<TestResult>(tr => tr.AttemptId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // StudentAnswer configuration
        modelBuilder.Entity<StudentAnswer>(entity =>
        {
            entity.HasKey(sa => sa.Id);
        });

        // TestResult configuration
        modelBuilder.Entity<TestResult>(entity =>
        {
            entity.HasKey(tr => tr.Id);
            entity.Property(tr => tr.CompletedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(tr => tr.Percentage).HasColumnType("decimal(5,2)");
        });

        // RefreshToken configuration
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(rt => rt.Id);
            entity.HasIndex(rt => rt.TokenHash);
            
            entity.HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // UserAttemptAnswer configuration
        modelBuilder.Entity<UserAttemptAnswer>(entity =>
        {
            entity.HasKey(uaa => uaa.Id);
            
            entity.HasOne(uaa => uaa.Attempt)
                .WithMany(a => a.UserAttemptAnswers)
                .HasForeignKey(uaa => uaa.AttemptId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(uaa => uaa.Question)
                .WithMany()
                .HasForeignKey(uaa => uaa.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // UserSelectedOption configuration
        modelBuilder.Entity<UserSelectedOption>(entity =>
        {
            entity.HasKey(uso => uso.Id);
            
            entity.HasOne(uso => uso.UserAttemptAnswer)
                .WithMany(uaa => uaa.UserSelectedOptions)
                .HasForeignKey(uso => uso.UserAttemptAnswerId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(uso => uso.Answer)
                .WithMany(a => a.UserSelectedOptions)
                .HasForeignKey(uso => uso.AnswerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // UserTextAnswer configuration
        modelBuilder.Entity<UserTextAnswer>(entity =>
        {
            entity.HasKey(uta => uta.Id);
            
            entity.HasOne(uta => uta.UserAttemptAnswer)
                .WithOne(uaa => uaa.UserTextAnswer)
                .HasForeignKey<UserTextAnswer>(uta => uta.UserAttemptAnswerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Project>().HasData(
            new Project { Id = 1, Name = "КОД" },
            new Project { Id = 2, Name = "ПАЗЛ" }
        );

        modelBuilder.Entity<Direction>().HasData(
            new Direction { Id = 1, Name = "Фронтенд" },
            new Direction { Id = 2, Name = "Бэкенд" },
            new Direction { Id = 3, Name = "Дизайн" }
        );

        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Name = "1 курс" },
            new Course { Id = 2, Name = "2 курс" },
            new Course { Id = 3, Name = "3 курс" }
        );
    }
}
