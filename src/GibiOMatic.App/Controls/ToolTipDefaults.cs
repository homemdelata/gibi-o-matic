using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;

namespace GibiOMatic.App.Controls;

/// <summary>
/// Where tooltips open in the whole app: above the control they describe.
/// </summary>
/// <remarks>
/// Avalonia's default opens a tooltip at the pointer, 20 px under it, which covers the lower half of a
/// button and takes the click meant for it. Every control that gets a tooltip gets "above, with a small
/// gap" here, so the ones that exist and the ones still to come stay out of the way without each view
/// having to remember it. The value has style priority: a view can still choose another side (the cover
/// previews open beside the cover), as long as it isn't <see cref="PlacementMode.Pointer"/>;
/// <c>ToolTipTests</c> checks that.
/// </remarks>
public static class ToolTipDefaults
{
    /// <summary>The gap between the tooltip and the control, upwards.</summary>
    public const double Gap = -6;

    private static bool _applied;

    /// <summary>Called once, before any control exists (the <c>App</c> static constructor).</summary>
    public static void Apply()
    {
        if (_applied)
        {
            return;
        }

        _applied = true;
        ToolTip.TipProperty.Changed.AddClassHandler<Control>((control, _) => PlaceAbove(control));
    }

    private static void PlaceAbove(Control control)
    {
        // Already placed (here, by a style or by the view itself): leave it as it is.
        if (control.IsSet(ToolTip.PlacementProperty))
        {
            return;
        }

        control.SetValue(ToolTip.PlacementProperty, PlacementMode.Top, BindingPriority.Style);
        control.SetValue(ToolTip.VerticalOffsetProperty, Gap, BindingPriority.Style);
    }
}
