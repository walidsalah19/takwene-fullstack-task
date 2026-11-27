using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Update;
using Takwene.Application.Abstractions;
using Takwene.Application.Errors;
using Takwene.Domain.Entities;

namespace Takwene.Infrastructure.Persistence;

public sealed class TakweneDbContext(DbContextOptions<TakweneDbContext> options)
    : DbContext(options), IUnitOfWork
{
    public DbSet<Artist> Artists => Set<Artist>();
    public DbSet<Track> Tracks => Set<Track>();
    public DbSet<Dsp> Dsps => Set<Dsp>();
    public DbSet<TrackDistribution> TrackDistributions => Set<TrackDistribution>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)

    {
        modelBuilder.Entity<Artist>(entity =>
        {
            entity.Property(artist => artist.Name).HasMaxLength(120).IsRequired();
            entity.Property(artist => artist.Email).HasMaxLength(254).IsRequired();
            entity.Property(artist => artist.Country).HasMaxLength(80).IsRequired();
            entity.HasIndex(artist => artist.Email).IsUnique();
            entity.HasData(
                new Artist { Id = 1, Name = "Nour El Masry", Email = "nour@example.test", Country = "Egypt" },
                new Artist { Id = 2, Name = "Faisal Al-Harbi", Email = "faisal@example.test", Country = "Saudi Arabia" },
                new Artist { Id = 3, Name = "Layla Khoury", Email = "layla@example.test", Country = "Lebanon" });
        });

        modelBuilder.Entity<Dsp>(entity =>
        {
            entity.Property(dsp => dsp.Name).HasMaxLength(80).IsRequired();
            entity.HasData(
                new Dsp { Id = 1, Name = "Spotify" },
                new Dsp { Id = 2, Name = "Apple Music" },
                new Dsp { Id = 3, Name = "YouTube Music" });
        });

        modelBuilder.Entity<Track>(entity =>
        {
            entity.Property(track => track.Title).HasMaxLength(200).IsRequired();
            entity.Property(track => track.Isrc).HasMaxLength(12).IsRequired();
            entity.Property(track => track.Genre).HasMaxLength(80).IsRequired();
            entity.Property(track => track.Status).HasConversion<string>().HasMaxLength(20);
            entity.HasIndex(track => track.Isrc).IsUnique();
            entity.HasOne(track => track.Artist)
                .WithMany(artist => artist.Tracks)
                .HasForeignKey(track => track.ArtistId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasData(
                Track.SeedData(1, "Bint El Balad", 1, "EGAAA2500001", new DateOnly(2025, 1, 11), "Shaabi", Domain.Enums.TrackStatus.Draft),
                Track.SeedData(2, "Sabah El Kheir", 1, "EGAAA2500002", new DateOnly(2025, 3, 10), "Pop", Domain.Enums.TrackStatus.Submitted),
                Track.SeedData(3, "Bala Klam", 3, "LBAAA2500003", new DateOnly(2025, 4, 18), "Hip-Hop", Domain.Enums.TrackStatus.Distributed),
                Track.SeedData(4, "Hob Fel Gabal", 1, "EGAAA2500004", new DateOnly(2025, 5, 7), "Mahraganat", Domain.Enums.TrackStatus.Distributed),
                Track.SeedData(5, "Ya Sahra", 2, "SAAAA2500005", new DateOnly(2025, 6, 21), "Khaleeji", Domain.Enums.TrackStatus.Draft),
                Track.SeedData(6, "Layali Riyadh", 2, "SAAAA2500006", new DateOnly(2025, 7, 2), "Khaleeji", Domain.Enums.TrackStatus.Submitted),
                Track.SeedData(7, "Beirut Streets", 3, "LBAAA2500007", new DateOnly(2025, 8, 14), "Pop", Domain.Enums.TrackStatus.Distributed),
                Track.SeedData(8, "Daqat", 1, "EGAAA2500008", new DateOnly(2025, 9, 3), "Mahraganat", Domain.Enums.TrackStatus.Submitted));
        });

        modelBuilder.Entity<TrackDistribution>(entity =>
        {
            entity.Property(distribution => distribution.Status).HasConversion<string>().HasMaxLength(20);
            entity.HasIndex(distribution => new { distribution.TrackId, distribution.DspId }).IsUnique();
            entity.HasOne(distribution => distribution.Track)
                .WithMany(track => track.Distributions)
                .HasForeignKey(distribution => distribution.TrackId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(distribution => distribution.Dsp)
                .WithMany(dsp => dsp.TrackDistributions)
                .HasForeignKey(distribution => distribution.DspId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasData(
                new TrackDistribution
                {
                    Id = 1, TrackId = 2, DspId = 1, SubmittedAt = new DateTimeOffset(2025, 3, 10, 10, 0, 0, TimeSpan.Zero),
                    Status = Domain.Enums.DistributionStatus.Pending
                },
                new TrackDistribution
                {
                    Id = 2, TrackId = 2, DspId = 2, SubmittedAt = new DateTimeOffset(2025, 3, 10, 10, 5, 0, TimeSpan.Zero),
                    Status = Domain.Enums.DistributionStatus.Rejected
                },
                new TrackDistribution
                {
                    Id = 3, TrackId = 3, DspId = 1, SubmittedAt = new DateTimeOffset(2025, 4, 18, 9, 0, 0, TimeSpan.Zero),
                    Status = Domain.Enums.DistributionStatus.Live
                },
                new TrackDistribution
                {
                    Id = 4, TrackId = 3, DspId = 2, SubmittedAt = new DateTimeOffset(2025, 4, 18, 9, 5, 0, TimeSpan.Zero),
                    Status = Domain.Enums.DistributionStatus.Live
                },
                new TrackDistribution
                {
                    Id = 5, TrackId = 4, DspId = 3, SubmittedAt = new DateTimeOffset(2025, 5, 7, 8, 30, 0, TimeSpan.Zero),
                    Status = Domain.Enums.DistributionStatus.Live
                },
                new TrackDistribution
                {
                    Id = 6, TrackId = 6, DspId = 2, SubmittedAt = new DateTimeOffset(2025, 7, 2, 11, 0, 0, TimeSpan.Zero),
                    Status = Domain.Enums.DistributionStatus.Pending
                },
                new TrackDistribution
                {
                    Id = 7, TrackId = 7, DspId = 1, SubmittedAt = new DateTimeOffset(2025, 8, 14, 7, 15, 0, TimeSpan.Zero),
                    Status = Domain.Enums.DistributionStatus.Rejected
                });
        });
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (FindSqlException(exception) is { Number: 2601 or 2627 })
        {
            throw new ConflictException("A record with the same unique value already exists.");
        }
    }

    private static SqlException? FindSqlException(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException!)
        {
            if (current is SqlException sqlException)
            {
                return sqlException;
            }
        }

        return null;
    }
}
