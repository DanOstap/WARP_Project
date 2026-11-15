using Microsoft.EntityFrameworkCore;
using WARP_Project.Properties.Models;

namespace WARP_Project.Serivce.Context;

public class DataBaseContext :DbContext 
{
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Student> Students { get; set; }

    public DataBaseContext(DbContextOptions<DataBaseContext> options) : base(options) { }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Teacher>().HasKey("Id");
        modelBuilder.Entity<Student>().HasKey("Id");
        

    }
}