using System.Xml.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using GibiOMatic.App.Controls;

namespace GibiOMatic.App.Tests;

/// <summary>
/// A tooltip never opens under the pointer, where it would cover the button and take its click.
/// </summary>
public sealed class ToolTipTests
{
    private static string AppFolder()
    {
        var folder = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(folder, "GibiOMatic.sln")))
        {
            folder = Path.GetDirectoryName(folder) ?? throw new InvalidOperationException("Repository not found.");
        }

        return Path.Combine(folder, "src", "GibiOMatic.App");
    }

    [Fact]
    public void Tooltips_open_above_their_control_by_default()
    {
        ToolTipDefaults.Apply();

        foreach (Control control in new Control[] { new Button(), new ToggleButton(), new Border(), new TextBlock() })
        {
            ToolTip.SetTip(control, "Help");

            Assert.Equal(PlacementMode.Top, ToolTip.GetPlacement(control));
            Assert.True(ToolTip.GetVerticalOffset(control) <= 0, $"{control.GetType().Name}: the offset pushes the tooltip down onto the control.");
        }
    }

    [Fact]
    public void A_view_can_still_choose_another_side()
    {
        ToolTipDefaults.Apply();

        // Either order of the XAML attributes: the view's own choice wins.
        var placedFirst = new Button();
        ToolTip.SetPlacement(placedFirst, PlacementMode.RightEdgeAlignedTop);
        ToolTip.SetTip(placedFirst, "Cover");
        var placedAfter = new Button();
        ToolTip.SetTip(placedAfter, "Cover");
        ToolTip.SetPlacement(placedAfter, PlacementMode.LeftEdgeAlignedTop);

        Assert.Equal(PlacementMode.RightEdgeAlignedTop, ToolTip.GetPlacement(placedFirst));
        Assert.Equal(PlacementMode.LeftEdgeAlignedTop, ToolTip.GetPlacement(placedAfter));
    }

    [Fact]
    public void No_view_puts_a_tooltip_back_under_the_pointer()
    {
        var offenders = new List<string>();
        foreach (var file in Directory.GetFiles(AppFolder(), "*.axaml", SearchOption.AllDirectories))
        {
            var xaml = XDocument.Load(file);
            foreach (var element in xaml.Descendants())
            {
                var placement = (string?)element.Attribute("ToolTip.Placement");
                // In a style: <Setter Property="ToolTip.Placement" Value="Pointer" />
                if (element.Name.LocalName == "Setter" && (string?)element.Attribute("Property") == "ToolTip.Placement")
                {
                    placement = (string?)element.Attribute("Value");
                }

                if (string.Equals(placement, nameof(PlacementMode.Pointer), StringComparison.OrdinalIgnoreCase))
                {
                    offenders.Add($"{Path.GetFileName(file)}: {element.ToString()[..Math.Min(100, element.ToString().Length)]}");
                }
            }
        }

        Assert.Empty(offenders);
    }
}
