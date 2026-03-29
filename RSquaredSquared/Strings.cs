using System.Globalization;
using System.Resources;

namespace RSquaredSquared;

internal static class Strings
{
    private static readonly ResourceManager ResourceManager = new("RSquaredSquared.Properties.Resources", typeof(Strings).Assembly);

    internal static string AppTitle => Get(nameof(AppTitle));
    internal static string ShapeLabel => Get(nameof(ShapeLabel));
    internal static string AutoRotateLabel => Get(nameof(AutoRotateLabel));
    internal static string RotationStepLabel => Get(nameof(RotationStepLabel));
    internal static string AutoRotationDeltaLabel => Get(nameof(AutoRotationDeltaLabel));
    internal static string XyResolutionLabel => Get(nameof(XyResolutionLabel));
    internal static string WzResolutionLabel => Get(nameof(WzResolutionLabel));
    internal static string StateFormat => Get(nameof(StateFormat));
    internal static string RotationFormat => Get(nameof(RotationFormat));
    internal static string StatusSummaryFormat => Get(nameof(StatusSummaryFormat));
    internal static string AutoStateOn => Get(nameof(AutoStateOn));
    internal static string AutoStateOff => Get(nameof(AutoStateOff));
    internal static string ShapeTesseractName => Get(nameof(ShapeTesseractName));
    internal static string ShapeCubinderName => Get(nameof(ShapeCubinderName));
    internal static string ShapeSpherinderName => Get(nameof(ShapeSpherinderName));
    internal static string ShapeDuocylinderName => Get(nameof(ShapeDuocylinderName));
    internal static string ShapeHypersphereName => Get(nameof(ShapeHypersphereName));
    internal static string ShapeSpheritorusName => Get(nameof(ShapeSpheritorusName));
    internal static string ShapeTigerName => Get(nameof(ShapeTigerName));
    internal static string ShapeTorisphereName => Get(nameof(ShapeTorisphereName));
    internal static string ShapeTorinderName => Get(nameof(ShapeTorinderName));
    internal static string ShapeDitorusName => Get(nameof(ShapeDitorusName));
    internal static string PanXYGroupTitle => Get(nameof(PanXYGroupTitle));
    internal static string PanZWGroupTitle => Get(nameof(PanZWGroupTitle));
    internal static string ViewGroupTitle => Get(nameof(ViewGroupTitle));
    internal static string RotateGroupTitle => Get(nameof(RotateGroupTitle));
    internal static string StatusGroupTitle => Get(nameof(StatusGroupTitle));
    internal static string KeyboardGroupTitle => Get(nameof(KeyboardGroupTitle));
    internal static string KeyboardHelpText => Get(nameof(KeyboardHelpText));
    internal static string PanXNegativeText => Get(nameof(PanXNegativeText));
    internal static string PanXPositiveText => Get(nameof(PanXPositiveText));
    internal static string PanYNegativeText => Get(nameof(PanYNegativeText));
    internal static string PanYPositiveText => Get(nameof(PanYPositiveText));
    internal static string PanZNegativeText => Get(nameof(PanZNegativeText));
    internal static string PanZPositiveText => Get(nameof(PanZPositiveText));
    internal static string PanWNegativeText => Get(nameof(PanWNegativeText));
    internal static string PanWPositiveText => Get(nameof(PanWPositiveText));
    internal static string ZoomInText => Get(nameof(ZoomInText));
    internal static string ZoomOutText => Get(nameof(ZoomOutText));
    internal static string ResetViewText => Get(nameof(ResetViewText));
    internal static string RotateNegativeText => Get(nameof(RotateNegativeText));
    internal static string RotatePositiveText => Get(nameof(RotatePositiveText));
    internal static string RotateXYLabel => Get(nameof(RotateXYLabel));
    internal static string RotateXZLabel => Get(nameof(RotateXZLabel));
    internal static string RotateXWLabel => Get(nameof(RotateXWLabel));
    internal static string RotateYZLabel => Get(nameof(RotateYZLabel));
    internal static string RotateYWLabel => Get(nameof(RotateYWLabel));
    internal static string RotateZWLabel => Get(nameof(RotateZWLabel));
    internal static string ViewerAccessibleName => Get(nameof(ViewerAccessibleName));
    internal static string ViewerAccessibleDescription => Get(nameof(ViewerAccessibleDescription));
    internal static string ShapeComboAccessibleName => Get(nameof(ShapeComboAccessibleName));
    internal static string ShapeComboAccessibleDescription => Get(nameof(ShapeComboAccessibleDescription));
    internal static string AutoRotateAccessibleName => Get(nameof(AutoRotateAccessibleName));
    internal static string AutoRotateAccessibleDescription => Get(nameof(AutoRotateAccessibleDescription));
    internal static string RotationStepAccessibleName => Get(nameof(RotationStepAccessibleName));
    internal static string RotationStepAccessibleDescription => Get(nameof(RotationStepAccessibleDescription));
    internal static string RotationDeltaAccessibleName => Get(nameof(RotationDeltaAccessibleName));
    internal static string RotationDeltaAccessibleDescription => Get(nameof(RotationDeltaAccessibleDescription));
    internal static string XyResolutionAccessibleName => Get(nameof(XyResolutionAccessibleName));
    internal static string XyResolutionAccessibleDescription => Get(nameof(XyResolutionAccessibleDescription));
    internal static string WzResolutionAccessibleName => Get(nameof(WzResolutionAccessibleName));
    internal static string WzResolutionAccessibleDescription => Get(nameof(WzResolutionAccessibleDescription));
    private static string Get(string name)
        => ResourceManager.GetString(name, CultureInfo.CurrentUICulture)
            ?? throw new InvalidOperationException($"Missing resource string '{name}'.");
}
