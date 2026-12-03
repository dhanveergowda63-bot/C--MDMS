
using System.ComponentModel.DataAnnotations;

namespace MDMS.Application.DTOs.Meters;

public class CreateMeterDto
{
    [Required]
    [StringLength(50)]
    public string MeterNumber { get; set; }
        = string.Empty;

    [Required]
    public Guid OwnerId { get; set; }

    [Required]
    public Guid ZoneId { get; set; }

    [Required]
    [StringLength(250)]
    public string Address { get; set; }
        = string.Empty;

    [Required]
    [StringLength(30)]
    public string TariffCategory { get; set; }
        = string.Empty;

    [Range(typeof(decimal), "0", "9999999999")]
    public decimal InitialReading { get; set; }

    [Required]
    public DateTime? InstalledDate { get; set; }
}
