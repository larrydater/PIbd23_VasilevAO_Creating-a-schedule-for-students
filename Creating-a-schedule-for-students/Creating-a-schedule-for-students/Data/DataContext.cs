using Creating_a_schedule_for_students.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Creating_a_schedule_for_students.Data
{
    public class DataContext : DbContext
    {
        public DbSet<Classroom> Classrooms => Set<Classroom>();
        public DbSet<StudentGroup> StudentGroups => Set<StudentGroup>();
        public DbSet<Teacher> Teachers => Set<Teacher>();
        public DbSet<Discipline> Disciplines => Set<Discipline>();
        public DbSet<Lesson> Lessons => Set<Lesson>();
        public DbSet<CurriculumPlan> CurriculumPlans => Set<CurriculumPlan>();
        public DbSet<CurriculumPlanDiscipline> CurriculumPlanDisciplines => Set<CurriculumPlanDiscipline>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false)
                    .AddJsonFile("appsettings.Local.json", optional: false)
                    .Build();
                var connectionString = configuration.GetConnectionString("DefaultConnection");
                if (string.IsNullOrWhiteSpace(connectionString))
                    throw new InvalidOperationException("Не задана строка подключения ConnectionStrings:DefaultConnection в appsettings.json.");
                optionsBuilder.UseNpgsql(connectionString);
                }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Classroom>(entity =>
            {
                entity.ToTable("Classrooms");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Number).HasColumnType("varchar(50)").IsRequired();
                entity.HasMany(x => x.Lessons)
                    .WithOne(x => x.Classroom)
                    .HasForeignKey(x => x.ClassroomId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<StudentGroup>(entity =>
            {
                entity.ToTable("StudentGroups");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Name).HasColumnType("varchar(100)").IsRequired();
                entity.HasMany(x => x.Lessons)
                    .WithOne(x => x.StudentGroup)
                    .HasForeignKey(x => x.StudentGroupId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasMany(x => x.CurriculumPlans)
                    .WithOne(x => x.StudentGroup)
                    .HasForeignKey(x => x.StudentGroupId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Teacher>(entity =>
            {
                entity.ToTable("Teachers");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Name).HasColumnType("varchar(100)").IsRequired();
                entity.HasMany(x => x.Lessons)
                    .WithOne(x => x.Teacher)
                    .HasForeignKey(x => x.TeacherId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Discipline>(entity =>
            {
                entity.ToTable("Disciplines");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Name).HasColumnType("varchar(250)").IsRequired();
                entity.HasMany(x => x.Lessons)
                    .WithOne(x => x.Discipline)
                    .HasForeignKey(x => x.DisciplineId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasMany(x => x.CurriculumPlanDisciplines)
                    .WithOne(x => x.Discipline)
                    .HasForeignKey(x => x.DisciplineId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Lesson>(entity =>
            {
                entity.ToTable("Lessons");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            modelBuilder.Entity<CurriculumPlan>(entity =>
            {
                entity.ToTable("CurriculumPlans");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasMany(x => x.CurriculumPlanDisciplines)
                    .WithOne(x => x.CurriculumPlan)
                    .HasForeignKey(x => x.CurriculumPlanId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<CurriculumPlanDiscipline>(entity =>
            {
                entity.ToTable("CurriculumPlanDisciplines");
                entity.HasKey(x => x.Id);
                entity.HasOne(x => x.CurriculumPlan)
                    .WithMany(x => x.CurriculumPlanDisciplines)
                    .HasForeignKey(x => x.CurriculumPlanId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(x => x.Discipline)
                    .WithMany(x => x.CurriculumPlanDisciplines)
                    .HasForeignKey(x => x.DisciplineId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
