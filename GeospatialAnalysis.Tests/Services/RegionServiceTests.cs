using FluentAssertions;
using GeospatialAnalysis.Application.Services;
using GeospatialAnalysis.Domain.Entities;
using GeospatialAnalysis.Domain.Interfaces;
using GeospatialAnalysis.Shared.DTOs;
using Moq;
using NetTopologySuite.Geometries;

namespace GeospatialAnalysis.Tests.Services;

public class RegionServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IRegionRepository> _regionRepoMock;
    private readonly RegionService _service;
    private static readonly GeometryFactory GF = new GeometryFactory(new PrecisionModel(), 4326);

    public RegionServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _regionRepoMock = new Mock<IRegionRepository>();
        _unitOfWorkMock.Setup(u => u.Regions).Returns(_regionRepoMock.Object);
        _service = new RegionService(_unitOfWorkMock.Object);
    }

    private static Polygon CreateTestPolygon()
    {
        var coords = new Coordinate[]
        {
            new(0, 0), new(10, 0), new(10, 10), new(0, 10), new(0, 0)
        };
        var ring = GF.CreateLinearRing(coords);
        return GF.CreatePolygon(ring);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsRegion_WhenFound()
    {
        var id = Guid.NewGuid();
        var region = new Region
        {
            Id = id,
            Name = "Test Region",
            Boundary = CreateTestPolygon(),
            CreatedAt = DateTime.UtcNow
        };
        _regionRepoMock.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync(region);

        var result = await _service.GetByIdAsync(id);

        result.Should().NotBeNull();
        result!.Id.Should().Be(id);
        result.Name.Should().Be("Test Region");
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        _regionRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Region?)null);

        var result = await _service.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_CreatesAndReturnsRegion()
    {
        var dto = new CreateRegionDto
        {
            Name = "New Region",
            Boundary =
            [
                new CoordinateDto { Longitude = 0, Latitude = 0 },
                new CoordinateDto { Longitude = 10, Latitude = 0 },
                new CoordinateDto { Longitude = 10, Latitude = 10 },
                new CoordinateDto { Longitude = 0, Latitude = 10 }
            ]
        };
        _regionRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Region>(), default))
            .ReturnsAsync((Region r, CancellationToken _) => r);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        var result = await _service.CreateAsync(dto);

        result.Should().NotBeNull();
        result.Name.Should().Be("New Region");
    }

    [Fact]
    public async Task UpdateAsync_ThrowsKeyNotFoundException_WhenNotFound()
    {
        _regionRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Region?)null);
        var dto = new UpdateRegionDto
        {
            Name = "x",
            Boundary =
            [
                new CoordinateDto { Longitude = 0, Latitude = 0 },
                new CoordinateDto { Longitude = 10, Latitude = 0 },
                new CoordinateDto { Longitude = 10, Latitude = 10 },
                new CoordinateDto { Longitude = 0, Latitude = 10 }
            ]
        };

        await _service.Invoking(s => s.UpdateAsync(Guid.NewGuid(), dto))
            .Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task DeleteAsync_ThrowsKeyNotFoundException_WhenNotFound()
    {
        _regionRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Region?)null);

        await _service.Invoking(s => s.DeleteAsync(Guid.NewGuid()))
            .Should().ThrowAsync<KeyNotFoundException>();
    }
}
