
#nullable enable

namespace Opik
{
    /// <summary>
    /// How the Cost center lists the row the name matched: override, custom or alias; absent for a built-in price
    /// </summary>
    public enum CustomModelPriceMatchType
    {
        /// <summary>
        /// override, custom or alias; absent for a built-in price
        /// </summary>
        Alias,
        /// <summary>
        /// override, custom or alias; absent for a built-in price
        /// </summary>
        Custom,
        /// <summary>
        ///
        /// </summary>
        Default,
        /// <summary>
        /// override, custom or alias; absent for a built-in price
        /// </summary>
        Override,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CustomModelPriceMatchTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CustomModelPriceMatchType value)
        {
            return value switch
            {
                CustomModelPriceMatchType.Alias => "alias",
                CustomModelPriceMatchType.Custom => "custom",
                CustomModelPriceMatchType.Default => "default",
                CustomModelPriceMatchType.Override => "override",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CustomModelPriceMatchType? ToEnum(string value)
        {
            return value switch
            {
                "alias" => CustomModelPriceMatchType.Alias,
                "custom" => CustomModelPriceMatchType.Custom,
                "default" => CustomModelPriceMatchType.Default,
                "override" => CustomModelPriceMatchType.Override,
                _ => null,
            };
        }
    }
}