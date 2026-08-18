using Microsoft.EntityFrameworkCore;
using AphelionBoard.Models;

namespace AphelionBoard.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Board> Boards { get; set; }
        public DbSet<BoardColumn> BoardColumns { get; set; }
        public DbSet<TaskItem> TaskItems { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //User
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(u => u.Name)
                .HasMaxLength(100);

            modelBuilder.Entity<User>()
                .Property(u => u.Email)
                .HasMaxLength(150);

            modelBuilder.Entity<User>()
                .Property(u => u.PasswordHash)
                .HasMaxLength(255);
            
            // Board
            modelBuilder.Entity<Board>()
                .Property(b => b.Name)
                .HasMaxLength(100);

            modelBuilder.Entity<Board>()
                .Property(b => b.Description)
                .HasMaxLength(500);
            
            // User-Board relationship
            modelBuilder.Entity<Board>()
                .HasOne(b => b.User)
                .WithMany(u => u.Boards)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // BoardColumn
            modelBuilder.Entity<BoardColumn>()
                .Property(c => c.Name)
                .HasMaxLength(100);

            // Board-BoardColumn relationship
            modelBuilder.Entity<BoardColumn>()
                .HasOne(c => c.Board)
                .WithMany(b => b.Columns)
                .HasForeignKey(c => c.BoardId)
                .OnDelete(DeleteBehavior.Cascade);

            // TaskItem
            modelBuilder.Entity<TaskItem>()
                .Property(t => t.Title)
                .HasMaxLength(150);

            modelBuilder.Entity<TaskItem>()
                .Property(t => t.Description)
                .HasMaxLength(1000);

                // BoardColumn-TaskItem relationship
                modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.BoardColumn)
                .WithMany(c => c.Tasks)
                .HasForeignKey(t => t.BoardColumnId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}