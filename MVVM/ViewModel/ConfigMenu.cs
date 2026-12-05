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
    private HSlider Placeholder1 = null!;
    [Export]
    private TextEdit Placeholder2 = null!;

    private bool[] SettingChanged = new bool[(int)ConfigSetting.Size];

    private Func<Task>[] SettingChangedActions = [];

	public override void _Ready()
	{
        Array.Fill(SettingChanged, false);

        SettingChangedActions = [
            OnIndicatorBrightnessChanged,
            null!,
            null!
        ];
	}

	public override void _EnterTree()
	{
		IndicatorBrightnessSlider.DragEnded += _ => MarkChanged(ConfigSetting.IndicatorBrightness);
        Placeholder1.DragEnded +=  _ => MarkChanged(ConfigSetting.Placeholder1);
        Placeholder2.TextChanged += () => MarkChanged(ConfigSetting.Placeholder2);
	}

    private void MarkChanged(ConfigSetting setting)
    {
        SettingChanged[(int)setting] = true;
    }

    public void setVisible(bool toggled_on)
    {
        Visible = toggled_on;
    }

    public void applyChanges()
    {
        for (int i=0; i<(int)ConfigSetting.Size; i++)
        {
            if (SettingChanged[i])
            {
                if (SettingChangedActions[i] == null) 
                {
                    EventLogger.LogMessage("ConfigMenu", EventLogger.LogLevel.Error, "Null function reference");
                    continue;
                }
                SettingChangedActions[i]();
                SettingChanged[i] = false;
            }
        }
    }

    private enum ConfigSetting
    {
        IndicatorBrightness,
        Placeholder1,
        Placeholder2,
        Size
    }

    private async Task OnIndicatorBrightnessChanged()
    {
        MqttClasses.IndicatorBrightness brightness = new MqttClasses.IndicatorBrightness
        {
            brightness_value = (byte)IndicatorBrightnessSlider.Value
        };

        await MqttNode.Singleton.EnqueueMessageAsync(LocalSettings.Singleton.Mqtt.TopicIndicatorBrightness,
            JsonSerializer.Serialize(brightness));
    }
}
