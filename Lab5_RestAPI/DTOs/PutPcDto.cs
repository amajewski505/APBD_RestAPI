using System.ComponentModel.DataAnnotations;

namespace Lab5_RestAPI.DTOs;

public class PutPcDto
{
    [Required(ErrorMessage = "Name is required.")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Warranty is required.")]
    public int? Warranty { get; set; }

    [Required(ErrorMessage = "Stock is required.")]
    public int? Stock { get; set; }

    [Required(ErrorMessage = "Weight is required.")]
    public float? Weight { get; set; }
    
    [Required(ErrorMessage = "CreatedAt is required.")]
    public DateTime? CreatedAt { get; set; }
}