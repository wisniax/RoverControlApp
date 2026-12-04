using Godot;
using System;
using System.Runtime.InteropServices;

public partial class ConfigMenu : Panel
{

    [ExportGroup("Sliders")]
    [Export]
    private HSlider BrightnessSlider = null!;
    [Export]
    private HSlider Placeholder1Slider = null!;
    [Export]
    private HSlider Placeholder2Slider = null!;


    public void setVisible(bool toggled_on)
    {
        Visible = toggled_on;
    }

    public void applyChanges()
    {
        double x = BrightnessSlider.Value;
    }
}
