using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Pondara.Shared.Models;

public class FoodLog
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("FoodId")]
    public Food? Food { get; set; }
    public int FoodId { get; set; }
    
    public DateTime EatenAt { get; set; }
    public double Quantity { get; set; } = 1;

}

