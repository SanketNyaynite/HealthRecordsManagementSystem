using System.ComponentModel.DataAnnotations;

namespace HealthRecordsManagementSystem.Models;

public class HabitLog
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public int HealthyHabitId { get; set; }

    public DateTime LogDate { get; set; }

    public decimal CompletedValue { get; set; }

    public bool IsCompleted { get; set; }

    public string? Notes { get; set; }
}