using Microsoft.EntityFrameworkCore;

namespace GovProj.Models
{
    public class GovProjContext : DbContext
    {
        public GovProjContext(DbContextOptions<GovProjContext> options) : base(options) { }

        public DbSet<County> Counties => Set<County>();
        public DbSet<SubCounty> SubCounties => Set<SubCounty>();
        public DbSet<Ward> Wards => Set<Ward>();
        public DbSet<FundingSource> FundingSources => Set<FundingSource>();
        public DbSet<Sector> Sectors => Set<Sector>();
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<ProjectSectorWardYear> ProjectSectorWardYears => Set<ProjectSectorWardYear>();
        public DbSet<ProjectFeedback> ProjectFeedbacks => Set<ProjectFeedback>();
        public DbSet<ProjectStatusHistory> ProjectStatusHistories => Set<ProjectStatusHistory>();
        public DbSet<ProjectFunding> ProjectFundings => Set<ProjectFunding>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // SubCounty -> County
            modelBuilder.Entity<SubCounty>()
                .HasOne(s => s.County)
                .WithMany(c => c.SubCounties)
                .HasForeignKey(s => s.CountyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ward -> SubCounty
            modelBuilder.Entity<Ward>()
                .HasOne(w => w.SubCounty)
                .WithMany(s => s.Wards)
                .HasForeignKey(w => w.SubCountyId)
                .OnDelete(DeleteBehavior.Restrict);

            // ProjectSectorWardYear -> Project
            modelBuilder.Entity<ProjectSectorWardYear>()
                .HasOne(psw => psw.Project)
                .WithMany(p => p.ProjectSectorWardYears)
                .HasForeignKey(psw => psw.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // ProjectSectorWardYear -> Sector
            modelBuilder.Entity<ProjectSectorWardYear>()
                .HasOne(psw => psw.Sector)
                .WithMany(s => s.ProjectSectorWardYears)
                .HasForeignKey(psw => psw.SectorId)
                .OnDelete(DeleteBehavior.Restrict);

            // ProjectSectorWardYear -> Ward
            modelBuilder.Entity<ProjectSectorWardYear>()
                .HasOne(psw => psw.Ward)
                .WithMany(w => w.ProjectSectorWardYears)
                .HasForeignKey(psw => psw.WardId)
                .OnDelete(DeleteBehavior.Restrict);

            // ProjectFunding -> Project
            modelBuilder.Entity<ProjectFunding>()
                .HasOne(pf => pf.Project)
                .WithMany(p => p.ProjectFundings)
                .HasForeignKey(pf => pf.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // ProjectFunding -> FundingSource
            modelBuilder.Entity<ProjectFunding>()
                .HasOne(pf => pf.FundingSource)
                .WithMany(fs => fs.ProjectFundings)
                .HasForeignKey(pf => pf.FundingSourceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
