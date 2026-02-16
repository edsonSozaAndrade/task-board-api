using Lateral.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Lateral.Infrastructure.Persistence
{
    public class DbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public DbContext(DbContextOptions<DbContext> options) : base(options)
        {
        }

        public DbSet<UserTask> UserTasks { get; set; }
        public DbSet<ProjectTask> ProjectTasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserTask>(entity =>
            {
                entity.ToTable("UserTasks");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Email).IsRequired();
                entity.HasIndex(e => e.Email).IsUnique();
            });

            modelBuilder.Entity<ProjectTask>(entity =>
            {
                entity.ToTable("ProjectTasks");
                entity.HasKey(e => e.TaskId);
                entity.Property(e => e.TaskId).ValueGeneratedOnAdd();
                entity.Property(e => e.Title).IsRequired();
                entity.Property(e => e.Description).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.Status).HasDefaultValue(Domain.Enums.TaskStatus.NotStarted);
                entity.Property(e => e.TaskPriority).HasDefaultValue(Domain.Enums.TaskPriority.Low);

                // Configurar relaciones
                entity.HasOne(e => e.CreatorUser)
                    .WithMany()
                    .HasForeignKey(e => e.CreatorUserId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.AssignedUser)
                    .WithMany()
                    .HasForeignKey(e => e.AssignedUserId)
                    .OnDelete(DeleteBehavior.SetNull);

                // Crear índices
                entity.HasIndex(e => e.CreatorUserId);
                entity.HasIndex(e => e.AssignedUserId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.DueDate);
            });
        }
    }
}