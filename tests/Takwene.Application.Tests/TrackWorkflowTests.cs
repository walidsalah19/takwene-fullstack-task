using System.ComponentModel.DataAnnotations;
using Takwene.Application.Abstractions;
using Takwene.Application.Contracts;
using Takwene.Application.Errors;
using Takwene.Application.Services;
using Takwene.Domain.Entities;
using Takwene.Domain.Enums;
using Takwene.Domain.Exceptions;

namespace Takwene.Application.Tests;

public sealed class TrackWorkflowTests
{
    [Fact]
    public void StatusChangesRequireLegalStepsAndAtLeastOneDistribution()
    {
        var track = CreateTrack();

        track.ChangeStatus(TrackStatus.Submitted);
        Assert.Throws<InvalidTrackStatusTransitionException>(
            () => track.ChangeStatus(TrackStatus.Distributed));

        track.Distributions.Add(new TrackDistribution { DspId = 1, SubmittedAt = DateTimeOffset.UtcNow });
        track.ChangeStatus(TrackStatus.Distributed);
        Assert.Throws<InvalidTrackStatusTransitionException>(
            () => track.ChangeStatus(TrackStatus.Draft));
    }

    [Theory]
    [InlineData("EG-AAA-25-00001", true)]
    [InlineData("EGAAA2500001", true)]
    [InlineData("EG-AAA-25-0001", false)]
    [InlineData("E1-AAA-25-00001", false)]
    public void IsrcValidationAcceptsOnlyTheDocumentedFormats(string isrc, bool expectedValid)
    {
        var request = new CreateTrackRequest
        {
            Title = "Example",
            ArtistId = 1,
            Isrc = isrc,
            ReleaseDate = new DateOnly(2025, 1, 1),
            Genre = "Pop"
        };
        var errors = new List<ValidationResult>();

        var valid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            errors,
            validateAllProperties: true);

        Assert.Equal(expectedValid, valid);
        Assert.Equal(expectedValid, errors.All(error => !error.MemberNames.Contains(nameof(CreateTrackRequest.Isrc))));
    }

    [Fact]
    public async Task DistributeRejectsDuplicateDspIdsInTheSameRequest()
    {
        var track = CreateTrack();
        track.ChangeStatus(TrackStatus.Submitted);
        var service = new TrackService(
            new StubTrackRepository(track),
            new StubArtistRepository(),
            new StubUnitOfWork());

        var exception = await Assert.ThrowsAsync<ConflictException>(() =>
            service.DistributeAsync(1, new DistributeTrackRequest { DspIds = [2, 2] }, CancellationToken.None));

        Assert.Contains("Duplicate DSP IDs", exception.Message);
        Assert.Empty(track.Distributions);
    }

    [Fact]
    public async Task DistributeReturnsHydratedDspNames()
    {
        var track = CreateTrack();
        track.ChangeStatus(TrackStatus.Submitted);
        var refreshedTrack = CreateTrack();
        refreshedTrack.ChangeStatus(TrackStatus.Submitted);
        refreshedTrack.Distributions.Add(new TrackDistribution
        {
            DspId = 2,
            Dsp = new Dsp { Id = 2, Name = "Spotify" },
            SubmittedAt = DateTimeOffset.UtcNow
        });
        var repository = new StubTrackRepository(track, refreshedTrack);
        var service = new TrackService(
            repository,
            new StubArtistRepository(),
            new StubUnitOfWork());

        var response = await service.DistributeAsync(
            1,
            new DistributeTrackRequest { DspIds = [2] },
            CancellationToken.None);

        Assert.Equal("Spotify", Assert.Single(response.Distributions).DspName);
        Assert.Equal(2, repository.DetailsCallCount);
    }

    private static Track CreateTrack() => new()
    {
        Id = 1,
        Title = "Example",
        ArtistId = 1,
        Artist = new Artist { Id = 1, Name = "Artist", Email = "artist@example.com", Country = "Egypt" },
        Isrc = "EGAAA2500001",
        ReleaseDate = new DateOnly(2025, 1, 1),
        Genre = "Pop"
    };

    private sealed class StubTrackRepository(Track track, Track? refreshedTrack = null) : ITrackRepository
    {
        public int DetailsCallCount { get; private set; }

        public Task<IReadOnlyList<Track>> GetAllAsync(
            int? artistId,
            string? genre,
            TrackStatus? status,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Track>>([]);

        public Task<Track?> GetDetailsAsync(int id, CancellationToken cancellationToken)
        {
            DetailsCallCount++;
            return Task.FromResult<Track?>(DetailsCallCount == 1 ? track : refreshedTrack ?? track);
        }

        public Task<bool> IsrcExistsAsync(string isrc, CancellationToken cancellationToken) =>
            Task.FromResult(false);

        public Task<IReadOnlyList<int>> FindMissingDspIdsAsync(
            IReadOnlyCollection<int> dspIds,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<int>>([]);

        public void Add(Track value) { }
    }

    private sealed class StubArtistRepository : IArtistRepository
    {
        public Task<IReadOnlyList<Artist>> GetAllAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Artist>>([]);

        public Task<Artist?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
            Task.FromResult<Artist?>(null);

        public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken) =>
            Task.FromResult(false);

        public void Add(Artist artist) { }
    }

    private sealed class StubUnitOfWork : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken) => Task.FromResult(1);
    }
}
