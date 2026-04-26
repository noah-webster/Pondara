using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Pondara.Shared.Enums;

namespace Pondara.Shared.Models;

public class UserSettings
{
    [Key]
    public int Id { get; set; }

    public double WeightGoal { get; set; } = 150.0;
    public double CalorieGoal { get; set; } = 1500.0;
    public double FiberGoal { get; set; } = 30.0;
    public double ProteinGoal { get; set; } = 100.0;
    public double Dose { get; set; } = 1.0;
    public MedicationType MedicationType { get; set; } = MedicationType.CompoundedTirzepatide;
    //Frequency in Days
    public int MedicationFrequency { get; set; } = 7;
}