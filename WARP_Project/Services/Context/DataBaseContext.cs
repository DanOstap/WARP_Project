using Microsoft.EntityFrameworkCore;
using WARP_Project.DTO.Subjects;
using WARP_Project.DTO.Subjects.Notes;
using WARP_Project.DTO.UsersEntity;

namespace WARP_Project.Services.Context;

public class DataBaseContext : DbContext
{
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<Subject> Subjects => Set<Subject>();

    public DataBaseContext(DbContextOptions<DataBaseContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Teacher>().HasKey(t => t.Teacher_Id);
        modelBuilder.Entity<Student>().HasKey(s => s.Student_Id);

        modelBuilder.Entity<Note>(entity =>
        {
            entity.HasKey(n => n.Id);
            entity.HasOne<Teacher>()
                .WithMany()
                .HasForeignKey(n => n.Teacher_Id);
            entity.HasOne<Subject>()
                .WithMany()
                .HasForeignKey(n => n.Subject_Id)
                .IsRequired(false);
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.HasOne<Teacher>()
                .WithMany()
                .HasForeignKey(s => s.Teacher_Id);
        });
    }
}
