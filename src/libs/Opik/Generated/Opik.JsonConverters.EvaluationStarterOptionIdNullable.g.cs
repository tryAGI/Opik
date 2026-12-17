#nullable enable

namespace Opik.JsonConverters
{
    /// <inheritdoc />
    public sealed class EvaluationStarterOptionIdNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Opik.EvaluationStarterOptionId?>
    {
        /// <inheritdoc />
        public override global::Opik.EvaluationStarterOptionId? Read(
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
                        return global::Opik.EvaluationStarterOptionIdExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Opik.EvaluationStarterOptionId)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Opik.EvaluationStarterOptionId?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Opik.EvaluationStarterOptionId? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Opik.EvaluationStarterOptionIdExtensions.ToValueString(value.Value));
            }
        }
    }
}
