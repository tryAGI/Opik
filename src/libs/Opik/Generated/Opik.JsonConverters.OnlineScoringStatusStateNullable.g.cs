#nullable enable

namespace Opik.JsonConverters
{
    /// <inheritdoc />
    public sealed class OnlineScoringStatusStateNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Opik.OnlineScoringStatusState?>
    {
        /// <inheritdoc />
        public override global::Opik.OnlineScoringStatusState? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Opik.OnlineScoringStatusStateExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Opik.OnlineScoringStatusState)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Opik.OnlineScoringStatusState?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Opik.OnlineScoringStatusState? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Opik.OnlineScoringStatusStateExtensions.ToValueString(value.Value));
            }
        }
    }
}
