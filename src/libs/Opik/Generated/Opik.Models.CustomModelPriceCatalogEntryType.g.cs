
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum CustomModelPriceCatalogEntryType
    {
        /// <summary>
        ///
        /// </summary>
        Alias,
        /// <summary>
        ///
        /// </summary>
        Custom,
        /// <summary>
        ///
        /// </summary>
        Default,
        /// <summary>
        ///
        /// </summary>
        Override,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CustomModelPriceCatalogEntryTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CustomModelPriceCatalogEntryType value)
        {
            return value switch
            {
                CustomModelPriceCatalogEntryType.Alias => "alias",
                CustomModelPriceCatalogEntryType.Custom => "custom",
                CustomModelPriceCatalogEntryType.Default => "default",
                CustomModelPriceCatalogEntryType.Override => "override",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CustomModelPriceCatalogEntryType? ToEnum(string value)
        {
            return value switch
            {
                "alias" => CustomModelPriceCatalogEntryType.Alias,
                "custom" => CustomModelPriceCatalogEntryType.Custom,
                "default" => CustomModelPriceCatalogEntryType.Default,
                "override" => CustomModelPriceCatalogEntryType.Override,
                _ => null,
            };
        }
    }
}