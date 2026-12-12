using Microsoft.EntityFrameworkCore;
using InstallerSupport.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using InstallerSupport.Infrastructure.Identity;

namespace InstallerSupport.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
{


public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Company> Companies { get; set; }
    public DbSet<User> DomainUsers { get; set; }
    public DbSet<Installation> Installations { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<InstallationProduct> InstallationProducts { get; set; }
    public DbSet<SupportCase> SupportCases { get; set; }
    public DbSet<Comment> Comments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Installation>()
            .HasOne<Company>()
            .WithMany()
            .HasForeignKey(i => i.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>()
            .HasOne<Company>()
            .WithMany()
            .HasForeignKey(u => u.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InstallationProduct>()
            .HasOne<Installation>()
            .WithMany()
            .HasForeignKey(ip => ip.InstallationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InstallationProduct>()
            .HasOne<Product>()
            .WithMany()
            .HasForeignKey(ip => ip.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SupportCase>()
            .HasOne<Installation>()
            .WithMany()
            .HasForeignKey(s => s.InstallationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SupportCase>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(s => s.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SupportCase>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(s => s.AssignedToUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SupportCase>()
            .HasOne<InstallationProduct>()
            .WithMany()
            .HasForeignKey(s => s.InstallationProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Comment>()
            .HasOne<SupportCase>()
            .WithMany()
            .HasForeignKey(c => c.SupportCaseId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Comment>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Installation>()
            .Property(i => i.Area)
            .HasPrecision(10, 2);
    }
}