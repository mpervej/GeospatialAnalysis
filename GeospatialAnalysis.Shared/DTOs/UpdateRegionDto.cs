using System.ComponentModel.DataAnnotations;

namespace GeospatialAnalysis.Shared.DTOs;

public class UpdateRegionDto
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    // Minimum 4 coordinates: 3 distinct vertices + closing coordinate (first == last) to form a valid polygon ring.
    [Required]
    [MinLength(4)]
    public IEnumerable<CoordinateDto> Boundary { get; set; } = [];
}
