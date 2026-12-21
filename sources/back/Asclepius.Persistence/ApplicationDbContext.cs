using Franz.Common.EntityFramework;
using Franz.Common.EntityFramework.Configuration;
using Franz.Common.Mediator.Dispatchers;
using Franz.Common.MultiTenancy;
using Asclepius.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Asclepius.Persistence;

public sealed class ApplicationDbContext : DbContextBase
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IDispatcher dispatcher,
        ITenantExecutionContextAccessor tenantExecutionContextAccessor,
        IOptions<DatabaseOptions> databaseOptions,
        IOptions<MultiTenancyOptions> multiTenancyOptions)
        : base(
            options,
            dispatcher,
            null,
            tenantExecutionContextAccessor,
            databaseOptions,
            multiTenancyOptions)
    {
    }

    public DbSet<WorkStream> WorkStreams => Set<WorkStream>();
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<Decision> Decisions => Set<Decision>();
    public DbSet<CheckInDelta> CheckInDeltas => Set<CheckInDelta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<WorkStream>(entity =>
        {
            entity.ToTable("WorkStreams");
            entity.HasAlternateKey(item => new { item.Id, item.TenantId });
            entity.Property(item => item.Name).IsRequired();
            entity.Property(item => item.PlainObjective).IsRequired();
            entity.Property(item => item.DateDeleted).HasColumnName("DeletedAt");
            entity.Property(item => item.ConcurrencyVersion).HasColumnName("RowVersion");
            entity.HasIndex(item => new { item.TenantId, item.PriorityRank });
        });

        modelBuilder.Entity<Activity>(entity =>
        {
            entity.ToTable("Activities");
            entity.HasAlternateKey(item => new { item.Id, item.TenantId });
            entity.Property(item => item.Title).IsRequired();
            entity.Property(item => item.TechSummary).IsRequired();
            entity.Property(item => item.PlainSummary).IsRequired();
            entity.Property(item => item.PlainCompletionSummary).IsRequired(false);
            entity.Property(item => item.DateDeleted).HasColumnName("DeletedAt");
            entity.Property(item => item.ConcurrencyVersion).HasColumnName("RowVersion");
            entity.HasIndex(item => new { item.TenantId, item.WorkStreamId });
            entity.HasIndex(item => new { item.TenantId, item.State });
            entity.HasIndex(item => new { item.TenantId, item.PriorityRank });

            entity.HasOne<WorkStream>()
                .WithMany()
                .HasPrincipalKey(parent => new { parent.Id, parent.TenantId })
                .HasForeignKey(item => new { Id = item.WorkStreamId, item.TenantId })
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Decision>(entity =>
        {
            entity.ToTable("Decisions");
            entity.HasAlternateKey(item => new { item.Id, item.TenantId });
            entity.Property(item => item.Title).IsRequired();
            entity.Property(item => item.Context).IsRequired();
            entity.Property(item => item.Outcome).IsRequired();
            entity.Property(item => item.DateDeleted).HasColumnName("DeletedAt");
            entity.HasIndex(item => new { item.TenantId, item.WorkStreamId });
            entity.HasIndex(item => new { item.TenantId, item.ActivityId });

            entity.HasOne<WorkStream>()
                .WithMany()
                .HasPrincipalKey(parent => new { parent.Id, parent.TenantId })
                .HasForeignKey(item => new { Id = item.WorkStreamId, item.TenantId })
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Activity>()
                .WithMany()
                .HasPrincipalKey(nameof(Activity.Id), nameof(Activity.TenantId))
                .HasForeignKey(nameof(Decision.ActivityId), nameof(Decision.TenantId))
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CheckInDelta>(entity =>
        {
            entity.ToTable("CheckInDeltas");
            entity.HasAlternateKey(item => new { item.Id, item.TenantId });
            entity.Property(item => item.WhatMoved).IsRequired();
            entity.Property(item => item.WhatsStuck).IsRequired();
            entity.Property(item => item.Next24Hours).IsRequired();
            entity.Property(item => item.DateDeleted).HasColumnName("DeletedAt");
            entity.HasIndex(item => new { item.TenantId, item.ActivityId, item.CreatedAt });

            entity.HasOne<Activity>()
                .WithMany()
                .HasPrincipalKey(parent => new { parent.Id, parent.TenantId })
                .HasForeignKey(item => new { Id = item.ActivityId, item.TenantId })
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
