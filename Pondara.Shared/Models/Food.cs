using System.ComponentModel.DataAnnotations;

namespace Pondara.Shared.Models;

public class Food
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(512)]
    public string Description { get; set; } = string.Empty;
    public double Calories { get; set; }
    public double Fiber { get; set; }
    public double Protein { get; set; }
}