#nullable enable

namespace Opik.JsonConverters
{
    /// <inheritdoc />
    public sealed class CustomModelPriceHistoryEntryEntityNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Opik.CustomModelPriceHistoryEntryEntity?>
    {
        /// <inheritdoc />
        public override global::Opik.CustomModelPriceHistoryEntryEntity? Read(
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
                        return global::Opik.CustomModelPriceHistoryEntryEntityExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Opik.CustomModelPriceHistoryEntryEntity)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Opik.CustomModelPriceHistoryEntryEntity?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Opik.CustomModelPriceHistoryEntryEntity? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Opik.CustomModelPriceHistoryEntryEntityExtensions.ToValueString(value.Value));
            }
        }
    }
}
