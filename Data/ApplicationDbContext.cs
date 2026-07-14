using Microsoft.EntityFrameworkCore;
using PatchPortal.Models.Entities;

namespace PatchPortal.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<VulnerabilityRepository> VulnerabilityRepository { get; set; }
        public DbSet<AssetVulnerability> AssetVulnerabilities { get; set; }
        public DbSet<PatchRepository> PatchRepository { get; set; }
        public DbSet<PatchDeployment> PatchDeployments { get; set; }
        public DbSet<CompliancePolicy> CompliancePolicies { get; set; }
        public DbSet<VulnerabilityTracking> VulnerabilityTrackings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── User ────────────────────────────────────────────────────────────
            modelBuilder.Entity<User>(e =>
            {
                e.ToTable("SCPM_VUsers");
                e.HasKey(u => u.UserId);
                e.HasIndex(u => u.Email).IsUnique();
                e.HasIndex(u => u.Username).IsUnique();
            });

            // ── Asset ────────────────────────────────────────────────────────────
            modelBuilder.Entity<Asset>(e =>
            {
                e.ToTable("SCPM_Assets");
                e.HasKey(a => a.AssetId);
            });

            // ── VulnerabilityRepository ──────────────────────────────────────────
            modelBuilder.Entity<VulnerabilityRepository>(e =>
            {
                e.ToTable("SCPM_VulnerabilityRepository");
                e.HasKey(v => v.VulnerabilityId);
                e.HasIndex(v => v.CVE).IsUnique();
            });

            // ── AssetVulnerability ───────────────────────────────────────────────
            modelBuilder.Entity<AssetVulnerability>(e =>
            {
                e.ToTable("SCPM_AssetVulnerability");
                e.HasKey(av => av.AssetVulnerabilityId);

                e.HasOne(av => av.Asset)
                 .WithMany(a => a.AssetVulnerabilities)
                 .HasForeignKey(av => av.AssetId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(av => av.Vulnerability)
                 .WithMany(v => v.AssetVulnerabilities)
                 .HasForeignKey(av => av.VulnerabilityId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(av => av.Engineer)
                 .WithMany()
                 .HasForeignKey(av => av.AssignedEngineer)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            // ── PatchRepository ──────────────────────────────────────────────────
            modelBuilder.Entity<PatchRepository>(e =>
            {
                e.ToTable("SCPM_PatchRepository");
                e.HasKey(p => p.PatchId);
                e.HasIndex(p => p.PatchNumber).IsUnique();
            });

            // ── PatchDeployment ──────────────────────────────────────────────────
            modelBuilder.Entity<PatchDeployment>(e =>
            {
                e.ToTable("SCPM_PatchDeployment");
                e.HasKey(pd => pd.DeploymentId);

                e.HasOne(pd => pd.Patch)
                 .WithMany(p => p.Deployments)
                 .HasForeignKey(pd => pd.PatchId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(pd => pd.Asset)
                 .WithMany(a => a.PatchDeployments)
                 .HasForeignKey(pd => pd.AssetId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(pd => pd.Installer)
                 .WithMany()
                 .HasForeignKey(pd => pd.InstalledBy)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            // ── CompliancePolicy ─────────────────────────────────────────────────
            modelBuilder.Entity<CompliancePolicy>(e =>
            {
                e.ToTable("SCPM_CompliancePolicies");
                e.HasKey(cp => cp.PolicyId);
            });

            // ── VulnerabilityTracking ─────────────────────────────────────────────
            modelBuilder.Entity<VulnerabilityTracking>(e =>
            {
                e.ToTable("SCPM_VulnerabilityTracking");
                e.HasKey(vt => vt.TrackingId);

                e.HasOne(vt => vt.AssetVulnerability)
                 .WithMany(av => av.TrackingRecords)
                 .HasForeignKey(vt => vt.AssetVulnerabilityId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(vt => vt.Assignee)
                 .WithMany()
                 .HasForeignKey(vt => vt.AssignedTo)
                 .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}