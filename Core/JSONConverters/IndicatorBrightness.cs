using RoverControlApp.Core.Settings;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RoverControlApp.Core.JSONConverters;

public class IndicatorBrightnessConverter : JsonConverter<IndicatorBrightness>
{
    private static readonly IndicatorBrightness Default = new();

    public override IndicatorBrightness Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType != JsonTokenType.StartObject)
			throw new JsonException("Expected start of an object.");

		byte? value = null;

		while (reader.Read())
		{
			if (reader.TokenType == JsonTokenType.EndObject)
				break;

			if (reader.TokenType != JsonTokenType.PropertyName)
				throw new JsonException("Expected property name.");

			string propertyName = reader.GetString()!;
			reader.Read();

			switch (propertyName)
			{
				case nameof(IndicatorBrightness.BrightnessValue):
					value = reader.GetByte();
					break;
				default:
					reader.Skip();
					break;
			}
		}

		return new IndicatorBrightness
		(
			value ?? Default.BrightnessValue
		);
	}

    public override void Write(Utf8JsonWriter writer, IndicatorBrightness value, JsonSerializerOptions options)
	{
		writer.WriteStartObject();
		writer.WriteNumber(nameof(IndicatorBrightness.BrightnessValue), value.BrightnessValue);
        writer.WriteEndObject();
	}
}