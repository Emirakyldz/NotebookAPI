using Microsoft.EntityFrameworkCore;
using NotebookAPI.Models;

namespace NotebookAPI.Data;

public class NotebookContext : DbContext
{
    public NotebookContext(DbContextOptions<NotebookContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Note> Notes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasMany(u => u.Notes)
            .WithOne(n => n.User)
            .HasForeignKey(n => n.UserId);
    }
}
