using System.ComponentModel.DataAnnotations;

namespace APBD_cw5.Models;

public class Reservation : IValidatableObject
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "RoomId must be greater than zero.")]
    public int RoomId { get; set; }

    [Required(ErrorMessage = "OrganizerName is required.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "OrganizerName must be between 1 and 100 characters.")]
    public string OrganizerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Topic is required.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Topic must be between 1 and 200 characters.")]
    public string Topic { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date is required.")]
    public DateOnly Date { get; set; }

    [Required(ErrorMessage = "StartTime is required.")]
    public TimeOnly StartTime { get; set; }

    [Required(ErrorMessage = "EndTime is required.")]
    public TimeOnly EndTime { get; set; }

    [Required(ErrorMessage = "Status is required.")]
    [EnumDataType(typeof(Status), ErrorMessage = "Status must be one of: planned, confirmed, cancelled.")]
    public Status Status { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTime <= StartTime)
        {
            yield return new ValidationResult(
                "EndTime must be later than StartTime.",
                new[] { nameof(EndTime), nameof(StartTime) });
        }
    }
}

public enum Status
{
    Planned,
    Confirmed,
    Cancelled
}
