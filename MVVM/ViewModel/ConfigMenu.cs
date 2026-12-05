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
    [ExportGroup("Labels")]
    [Export]
    private Label IndicatorBrightnessLabel = null!;

    [ExportGroup("Sliders")]
    [Export]
    private HSlider IndicatorBrightnessSlider = null!;
    [Export]
    private TextEdit Placeholder1 = null!;

    private Action[] SettingChangedActions = [];

    private enum ConfigSetting
    {
        IndicatorBrightness,
        Placeholder1,
        Size
    }

	public override void _Ready()
	{
        SettingChangedActions = [
            OnIndicatorBrightnessChanged,
            OnPlaceholder1Changed
        ];
	}

	public override void _EnterTree()
	{
		IndicatorBrightnessSlider.DragEnded += _ => OnIndicatorBrightnessChanged();
	}

    public void setVisible(bool toggled_on)
    {
        Visible = toggled_on;
    }

    public void ApplyChanges()
    {
        for (int i=0; i<(int)ConfigSetting.Size; i++)
        {
            if (SettingChangedActions[i] == null) 
            {
                EventLogger.LogMessage("ConfigMenu", EventLogger.LogLevel.Error, "Null function reference");
                continue;
            }
            SettingChangedActions[i]();
        }
    }

    private async void OnIndicatorBrightnessChanged()
    {
        MqttClasses.IndicatorBrightness brightness = new MqttClasses.IndicatorBrightness
        {
            BrightnessValue = (byte)IndicatorBrightnessSlider.Value
        };

        if (!await MqttNode.Singleton.EnqueueMessageAsync(LocalSettings.Singleton.Mqtt.TopicIndicatorBrightness,
            JsonSerializer.Serialize(brightness)))
        {
            EventLogger.LogMessage("ConfigMenu", EventLogger.LogLevel.Error, "Failed to send message");
            return;
        }

        IndicatorBrightnessLabel.Text = ((int)IndicatorBrightnessSlider.Value).ToString() + "%";
    }

    private async void OnPlaceholder1Changed()
    {
        return;
    }
}
