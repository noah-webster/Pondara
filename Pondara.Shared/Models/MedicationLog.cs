using Pondara.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Pondara.Shared.Models;

public class MedicationLog
{
    [Key] public int id { get; set; }
    [Required] public double Dosage { get; set; }
    [Required] public MedicationType Medication { get; set; }
    [Required] public DateTime TakenAt { get; set; }
    [Required] public InjectionType InjectionSite { get; set; }

    [NotMapped]
    public List<double> AvailableDosages => Medication switch 
    {
        MedicationType.CompoundedTirzepatide 
        or MedicationType.Mounjaro 
        or MedicationType.Zepbound  => new List<double> 
        { 1.0, 1.5, 2.0, 2.5, 3.0, 3.5, 4.0, 4.5, 5.0, 
            5.5, 6.0, 6.5, 7.0, 7.5, 8.0, 8.5, 9.0, 9.5, 10.0, 
            10.5, 11.0, 11.5, 12.0, 12.5, 13.0, 13.5, 14.0, 14.5, 15.0  },
        MedicationType.Ozempic => new List<double> { 0.25, 0.5, 1.0, 2.0 },
        MedicationType.Wegovy => new List<double> { 0.25, 0.5, 1.0, 1.7, 2.4 },
        MedicationType.Rybelsus => new List<double> { 3.0, 7.0, 14.0 },
        MedicationType.Other => new List<double>(),
    };

    [NotMapped] public string Name => Medication.GetDescription();
}
