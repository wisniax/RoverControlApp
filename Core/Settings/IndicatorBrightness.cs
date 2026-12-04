using System;
using System.Text.Json.Serialization;

using Godot;

using RoverControlApp.Core.JSONConverters;

namespace RoverControlApp.Core.Settings;

public partial class IndicatorBrightness : SettingBase
{

    public IndicatorBrightness()
    {
        _brightnessValue = 50;
    }

    public IndicatorBrightness(byte value)
    {
        _brightnessValue = value;
    }

    public byte BrightnessValue
    {
        get => _brightnessValue;
        set => EmitSignal_SettingChanged(ref _brightnessValue, value);
    }
    private byte _brightnessValue;

}