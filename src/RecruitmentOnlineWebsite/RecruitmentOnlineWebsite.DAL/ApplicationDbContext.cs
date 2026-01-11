using Microsoft.EntityFrameworkCore;
using RecruitmentOnlineWebsite.Entity;

namespace RecruitmentOnlineWebsite.DAL;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<Major> Majors { get; set; }
    public DbSet<CompanyMajor> CompanyMajors { get; set; }
    public DbSet<JobPosting> JobPostings { get; set; }
    public DbSet<CV> CVs { get; set; }
    public DbSet<Application> Applications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure CompanyMajor many-to-many relationship
        modelBuilder.Entity<CompanyMajor>()
            .HasKey(cm => new { cm.CompanyId, cm.MajorId });

        modelBuilder.Entity<CompanyMajor>()
            .HasOne(cm => cm.Company)
            .WithMany(c => c.CompanyMajors)
            .HasForeignKey(cm => cm.CompanyId);

        modelBuilder.Entity<CompanyMajor>()
            .HasOne(cm => cm.Major)
            .WithMany(m => m.CompanyMajors)
            .HasForeignKey(cm => cm.MajorId);

        // Configure User - Company relationship (one-to-many)
        modelBuilder.Entity<User>()
            .HasOne(u => u.Company)
            .WithMany(c => c.Recruiters)
            .HasForeignKey(u => u.CompanyId)
            .OnDelete(DeleteBehavior.SetNull);

        // Configure Company - JobPosting relationship
        modelBuilder.Entity<JobPosting>()
            .HasOne(jp => jp.Company)
            .WithMany(c => c.JobPostings)
            .HasForeignKey(jp => jp.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure User - CV relationship
        modelBuilder.Entity<CV>()
            .HasOne(cv => cv.User)
            .WithMany(u => u.CVs)
            .HasForeignKey(cv => cv.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure Application relationships
        modelBuilder.Entity<Application>()
            .HasOne(a => a.JobPosting)
            .WithMany(jp => jp.Applications)
            .HasForeignKey(a => a.JobPostingId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Application>()
            .HasOne(a => a.User)
            .WithMany(u => u.Applications)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Application>()
            .HasOne(a => a.CV)
            .WithMany(cv => cv.Applications)
            .HasForeignKey(a => a.CVId)
            .OnDelete(DeleteBehavior.Restrict);

        // Add indexes for performance
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<JobPosting>()
            .HasIndex(jp => jp.CreatedAt);

        modelBuilder.Entity<Application>()
            .HasIndex(a => a.Status);
    }
}
