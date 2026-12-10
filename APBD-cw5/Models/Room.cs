using System.ComponentModel.DataAnnotations;

namespace APBD_cw5.Models;

public class Room
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "BuildingCode is required.")]
    [StringLength(10, MinimumLength = 1, ErrorMessage = "BuildingCode must be between 1 and 10 characters.")]
    public string BuildingCode { get; set; } = string.Empty;

    [Range(-5, 50, ErrorMessage = "Floor must be between -5 and 50.")]
    public int Floor { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Capacity must be greater than zero.")]
    public int Capacity { get; set; }

    public bool HasProjector { get; set; }

    public bool IsActive { get; set; }
}
