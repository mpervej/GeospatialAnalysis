using FluentAssertions;
using GeospatialAnalysis.Application.Services;
using GeospatialAnalysis.Domain.Entities;
using GeospatialAnalysis.Domain.Interfaces;
using GeospatialAnalysis.Shared.DTOs;
using Moq;
using NetTopologySuite.Geometries;
using LocationEntity = GeospatialAnalysis.Domain.Entities.Location;

namespace GeospatialAnalysis.Tests.Services;

public class LocationServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ILocationRepository> _locationRepoMock;
    private readonly Mock<IRegionRepository> _regionRepoMock;
    private readonly LocationService _service;
    private static readonly GeometryFactory GF = new GeometryFactory(new PrecisionModel(), 4326);

    public LocationServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _locationRepoMock = new Mock<ILocationRepository>();
        _regionRepoMock = new Mock<IRegionRepository>();
        _unitOfWorkMock.Setup(u => u.Locations).Returns(_locationRepoMock.Object);
        _unitOfWorkMock.Setup(u => u.Regions).Returns(_regionRepoMock.Object);
        _service = new LocationService(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsLocation_WhenFound()
    {
        var id = Guid.NewGuid();
        var location = new LocationEntity
        {
            Id = id,
            Name = "Test Location",
            Geometry = GF.CreatePoint(new Coordinate(10.0, 20.0)),
            CreatedAt = DateTime.UtcNow
        };
        _locationRepoMock.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync(location);

        var result = await _service.GetByIdAsync(id);

        result.Should().NotBeNull();
        result!.Id.Should().Be(id);
        result.Name.Should().Be("Test Location");
        result.Longitude.Should().Be(10.0);
        result.Latitude.Should().Be(20.0);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        _locationRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((LocationEntity?)null);

        var result = await _service.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllLocations()
    {
        var locations = new List<LocationEntity>
        {
            new LocationEntity() { Id = Guid.NewGuid(), Name = "Loc1", Geometry = GF.CreatePoint(new Coordinate(1, 2)), CreatedAt = DateTime.UtcNow },
            new LocationEntity() { Id = Guid.NewGuid(), Name = "Loc2", Geometry = GF.CreatePoint(new Coordinate(3, 4)), CreatedAt = DateTime.UtcNow }
        };
        _locationRepoMock.Setup(r => r.GetAllAsync(default)).ReturnsAsync(locations);

        var result = await _service.GetAllAsync();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task CreateAsync_CreatesAndReturnsLocation()
    {
        var dto = new CreateLocationDto { Name = "New Loc", Longitude = 5.0, Latitude = 6.0 };
        _locationRepoMock
            .Setup(r => r.AddAsync(It.IsAny<LocationEntity>(), default))
            .ReturnsAsync((LocationEntity l, CancellationToken _) => l);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        var result = await _service.CreateAsync(dto);

        result.Should().NotBeNull();
        result.Name.Should().Be("New Loc");
        result.Longitude.Should().Be(5.0);
        result.Latitude.Should().Be(6.0);
    }

    [Fact]
    public async Task UpdateAsync_ThrowsKeyNotFoundException_WhenNotFound()
    {
        _locationRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((LocationEntity?)null);
        var dto = new UpdateLocationDto { Name = "x", Longitude = 1, Latitude = 2 };

        await _service.Invoking(s => s.UpdateAsync(Guid.NewGuid(), dto))
            .Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task DeleteAsync_ThrowsKeyNotFoundException_WhenNotFound()
    {
        _locationRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((LocationEntity?)null);

        await _service.Invoking(s => s.DeleteAsync(Guid.NewGuid()))
            .Should().ThrowAsync<KeyNotFoundException>();
    }
}
