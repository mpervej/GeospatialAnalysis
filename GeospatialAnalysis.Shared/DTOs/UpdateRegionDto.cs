using System.ComponentModel.DataAnnotations;

namespace GeospatialAnalysis.Shared.DTOs;

public class UpdateRegionDto
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Required]
    [MinLength(3)]
    public IEnumerable<CoordinateDto> Boundary { get; set; } = [];
}
