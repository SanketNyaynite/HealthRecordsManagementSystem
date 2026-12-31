using System.ComponentModel.DataAnnotations;

namespace HealthRecordsManagementSystem.Models;

public class Appointment
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? Provider { get; set; }

    public DateTime AppointmentDate { get; set; }

    [MaxLength(200)]
    public string? Location { get; set; }

    public string? Notes { get; set; }

    public DateTime? ReminderDate { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "Scheduled";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}