using System.ComponentModel;

namespace Pondara.Shared.Enums;

public enum InjectionType
{
    [Description("Abdomen - Upper Left")]
    AbdomenUpperLeft,
    [Description("Abdomen - Upper Middle")]
    AbdomenUpperMiddle,
    [Description("Abdomen - Upper Right")]
    AbdomenUpperRight,
    
    [Description("Abdomen - Middle Left")]
    AbdomenMiddleLeft,
    [Description("Abdomen - Middle Middle")]
    AbdomenMiddleMiddle,
    [Description("Abdomen - Middle Right")]
    AbdomenMiddleRight,
    
    [Description("Abdomen - Lower Left")]
    AbdomenLowerLeft,
    [Description("Abdomen - Lower Middle")]
    AbdomenLowerMiddle,
    [Description("Abdomen - Lower Right")]
    AbdomenLowerRight,
    
    [Description("Thigh - Left")]
    ThighLeft,
    [Description("Thigh - Right")]
    ThighRight,
    
    [Description("Arm - Left")]
    ArmLeft,
    [Description("Arm - Right")]
    ArmRight
}
