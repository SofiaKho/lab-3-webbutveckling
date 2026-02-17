using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CvProfile.Web.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // ✅ Fullt kvalificerat namn för att döda "CvProfile är ett namespace"-felet
    public DbSet<CvProfile.Web.Models.CvProfile> CvProfiles => Set<CvProfile.Web.Models.CvProfile>();
    public DbSet<CvProfile.Web.Models.ProjectItem> ProjectItems => Set<CvProfile.Web.Models.ProjectItem>();
    public DbSet<CvProfile.Web.Models.Skill> Skills => Set<CvProfile.Web.Models.Skill>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<CvProfile.Web.Models.CvProfile>()
            .HasMany(x => x.Projects)
            .WithOne()
            .HasForeignKey("CvProfileId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CvProfile.Web.Models.CvProfile>()
            .HasMany(x => x.Skills)
            .WithOne()
            .HasForeignKey("CvProfileId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
