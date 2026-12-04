
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum CustomModelPriceResolutionCostSource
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
    public static class CustomModelPriceResolutionCostSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CustomModelPriceResolutionCostSource value)
        {
            return value switch
            {
                CustomModelPriceResolutionCostSource.BuiltIn => "built_in",
                CustomModelPriceResolutionCostSource.Metadata => "metadata",
                CustomModelPriceResolutionCostSource.None => "none",
                CustomModelPriceResolutionCostSource.Organization => "organization",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CustomModelPriceResolutionCostSource? ToEnum(string value)
        {
            return value switch
            {
                "built_in" => CustomModelPriceResolutionCostSource.BuiltIn,
                "metadata" => CustomModelPriceResolutionCostSource.Metadata,
                "none" => CustomModelPriceResolutionCostSource.None,
                "organization" => CustomModelPriceResolutionCostSource.Organization,
                _ => null,
            };
        }
    }
}