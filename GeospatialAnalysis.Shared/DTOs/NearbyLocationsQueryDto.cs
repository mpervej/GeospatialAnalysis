using System.ComponentModel.DataAnnotations;

namespace GeospatialAnalysis.Shared.DTOs;

public class NearbyLocationsQueryDto
{
    [Required]
    [Range(-180, 180)]
    public double Longitude { get; set; }

    [Required]
    [Range(-90, 90)]
    public double Latitude { get; set; }

    [Required]
    [Range(1, 100000)]
    public double RadiusMeters { get; set; }
}
