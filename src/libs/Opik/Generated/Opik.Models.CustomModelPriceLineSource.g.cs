
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum CustomModelPriceLineSource
    {
        /// <summary>
        ///
        /// </summary>
        BuiltIn,
        /// <summary>
        ///
        /// </summary>
        Metadata,
        /// <summary>
        ///
        /// </summary>
        None,
        /// <summary>
        ///
        /// </summary>
        Organization,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CustomModelPriceLineSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CustomModelPriceLineSource value)
        {
            return value switch
            {
                CustomModelPriceLineSource.BuiltIn => "built_in",
                CustomModelPriceLineSource.Metadata => "metadata",
                CustomModelPriceLineSource.None => "none",
                CustomModelPriceLineSource.Organization => "organization",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CustomModelPriceLineSource? ToEnum(string value)
        {
            return value switch
            {
                "built_in" => CustomModelPriceLineSource.BuiltIn,
                "metadata" => CustomModelPriceLineSource.Metadata,
                "none" => CustomModelPriceLineSource.None,
                "organization" => CustomModelPriceLineSource.Organization,
                _ => null,
            };
        }
    }
}