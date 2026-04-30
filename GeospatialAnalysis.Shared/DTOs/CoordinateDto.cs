using System.ComponentModel.DataAnnotations;

namespace GeospatialAnalysis.Shared.DTOs;

public class CoordinateDto
{
    [Required]
    [Range(-180, 180)]
    public double Longitude { get; set; }

    [Required]
    [Range(-90, 90)]
    public double Latitude { get; set; }
}
