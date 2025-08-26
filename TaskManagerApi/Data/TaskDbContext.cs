using Microsoft.EntityFrameworkCore;

namespace TaskManagerApi.Data;

public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options)
        {
        }

        public DbSet<Models.Task> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Models.Task>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.Category).HasMaxLength(50);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();
                entity.HasIndex(e => e.CreatedAt);
                entity.HasIndex(e => e.Completed);
                entity.HasIndex(e => e.Category);
                entity.HasIndex(e => e.Order);
            });

            // Seed some initial data
            modelBuilder.Entity<Models.Task>().HasData(
                new Models.Task
                {
                    Id = 1,
                    Title = "Complete project documentation",
                    Description = "Write comprehensive documentation for the task management API",
                    Completed = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    UpdatedAt = DateTime.UtcNow.AddDays(-5),
                    Category = "Work",
                    Order = 1
                },
                new Models.Task
                {
                    Id = 2,
                    Title = "Review pull requests",
                    Description = "Review and merge pending pull requests",
                    Completed = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-3),
                    UpdatedAt = DateTime.UtcNow.AddDays(-1),
                    Category = "Work",
                    Order = 2
                },
                new Models.Task
                {
                    Id = 3,
                    Title = "Grocery shopping",
                    Description = "Buy groceries for the week",
                    Completed = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    UpdatedAt = DateTime.UtcNow.AddDays(-2),
                    Category = "Personal",
                    DueDate = DateTime.UtcNow.AddDays(1),
                    Order = 3
                }
            );
        }
    }