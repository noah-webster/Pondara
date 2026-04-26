using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Pondara.Shared.Enums;

namespace Pondara.Shared.Models;

public class WeightLog
{
    [Key] public int Id { get; set; }

    [Range(0.1, 1000, ErrorMessage = "Please Enter a valid weight")]
    public double Value { get; set; } = 150.0;
    [Required] public WeightUnit Unit { get; set; } = WeightUnit.Lb;
    [Required] public DateTime WeighedAt { get; set; }

    public WeightLog() { }

    public WeightLog(double weight, DateTime date)
    {
        this.Value = weight;
        this.WeighedAt = date;
    }
}
        
        


