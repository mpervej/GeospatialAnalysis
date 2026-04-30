namespace GeospatialAnalysis.Shared.DTOs;

public class CreateRegionDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    /// <summary>Well-Known Text (WKT) representation of the region boundary.</summary>
    public string BoundaryWkt { get; set; } = string.Empty;
}
