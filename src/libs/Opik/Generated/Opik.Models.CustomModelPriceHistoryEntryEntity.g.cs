
#nullable enable

namespace Opik
{
    /// <summary>
    /// price for a row's change, field for a priced field's
    /// </summary>
    public enum CustomModelPriceHistoryEntryEntity
    {
        /// <summary>
        ///
        /// </summary>
        Field,
        /// <summary>
        ///
        /// </summary>
        Price,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CustomModelPriceHistoryEntryEntityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CustomModelPriceHistoryEntryEntity value)
        {
            return value switch
            {
                CustomModelPriceHistoryEntryEntity.Field => "field",
                CustomModelPriceHistoryEntryEntity.Price => "price",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CustomModelPriceHistoryEntryEntity? ToEnum(string value)
        {
            return value switch
            {
                "field" => CustomModelPriceHistoryEntryEntity.Field,
                "price" => CustomModelPriceHistoryEntryEntity.Price,
                _ => null,
            };
        }
    }
}