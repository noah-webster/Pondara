using System.ComponentModel;

namespace Pondara.Shared.Enums;

public enum MedicationType
{
    [Description("Compounded Tirzepatide")]
    CompoundedTirzepatide,
    [Description("Mounjaro")]
    Mounjaro,
    [Description("Ozempic")]
    Ozempic,
    [Description("Rybelsus")]
    Rybelsus,
    [Description("Wegovy")]
    Wegovy,
    [Description("Zepbound")]
    Zepbound,
    [Description("Other")]
    Other = -1
}