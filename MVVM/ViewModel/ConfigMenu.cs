using Godot;
using RoverControlApp.Core;
using RoverControlApp.MVVM.Model;
using System;
using System.CodeDom.Compiler;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;

public partial class ConfigMenu : Panel
{

    [ExportGroup("Sliders")]
    [Export]
    private HSlider IndicatorBrightnessSlider = null!;
    [Export]
    private HSlider Placeholder1Slider = null!;
    [Export]
    private HSlider Placeholder2Slider = null!;

    private double[] SettingValues = [];

	public override void _Ready()
	{
		IndicatorBrightnessSlider.Value = 50;
        Placeholder1Slider.Value = 50;
        Placeholder2Slider.Value = 50;

        SettingValues = [
            IndicatorBrightnessSlider.Value,
            Placeholder1Slider.Value,
            Placeholder2Slider.Value
        ];
	}

    public void setVisible(bool toggled_on)
    {
        Visible = toggled_on;
    }

    public void applyChanges()
    {
        if (SettingValues[(int)ConfigSetting.IndicatorBrightness] != IndicatorBrightnessSlider.Value)
            ApplyIndicatorBrightnessChange();
    }

    private async Task OnIndicatorBrightnessChanged(MqttClasses.IndicatorBrightness arg)
    {
        await MqttNode.Singleton.EnqueueMessageAsync(LocalSettings.Singleton.Mqtt.TopicIndicatorBrightness,
            JsonSerializer.Serialize(arg));
        GD.Print("Sent Message");
    }

    private enum ConfigSetting
    {
        IndicatorBrightness,
        Placeholder1,
        Placeholder2
    }

    private void ApplyIndicatorBrightnessChange()
    {
        SettingValues[(int)ConfigSetting.IndicatorBrightness] = IndicatorBrightnessSlider.Value;
        MqttClasses.IndicatorBrightness brightness = new MqttClasses.IndicatorBrightness
        {
            brightness_value = (byte)IndicatorBrightnessSlider.Value
        };
        _ = OnIndicatorBrightnessChanged(brightness);
    }
}
