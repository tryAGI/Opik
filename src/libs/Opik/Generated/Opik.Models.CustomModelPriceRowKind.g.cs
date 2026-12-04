
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum CustomModelPriceRowKind
    {
        /// <summary>
        ///
        /// </summary>
        Alias,
        /// <summary>
        ///
        /// </summary>
        Fixed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CustomModelPriceRowKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CustomModelPriceRowKind value)
        {
            return value switch
            {
                CustomModelPriceRowKind.Alias => "alias",
                CustomModelPriceRowKind.Fixed => "fixed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CustomModelPriceRowKind? ToEnum(string value)
        {
            return value switch
            {
                "alias" => CustomModelPriceRowKind.Alias,
                "fixed" => CustomModelPriceRowKind.Fixed,
                _ => null,
            };
        }
    }
}