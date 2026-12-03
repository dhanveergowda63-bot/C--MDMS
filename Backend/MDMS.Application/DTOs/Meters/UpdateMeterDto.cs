
using System.ComponentModel.DataAnnotations;

namespace MDMS.Application.DTOs.Meters;

public class UpdateMeterDto
{
    [Required]
    [StringLength(250)]
    public string Address { get; set; }
        = string.Empty;

    [Required]
    [StringLength(30)]
    public string TariffCategory { get; set; }
        = string.Empty;
}
