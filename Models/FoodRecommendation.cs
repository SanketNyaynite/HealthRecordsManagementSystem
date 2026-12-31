using System.ComponentModel.DataAnnotations;

namespace HealthRecordsManagementSystem.Models;

public class FoodRecommendation
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string FoodName { get; set; } = string.Empty;

    [MaxLength(60)]
    public string? Category { get; set; }

    [Required, MaxLength(30)]
    public string RecommendationType { get; set; } = "Recommended";

    public bool IsFavorite { get; set; }

    public string? NutritionalInformation { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}