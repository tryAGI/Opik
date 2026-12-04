
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum CustomModelPriceHistoryEntryAction
    {
        /// <summary>
        ///
        /// </summary>
        Created,
        /// <summary>
        ///
        /// </summary>
        Deleted,
        /// <summary>
        ///
        /// </summary>
        Updated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CustomModelPriceHistoryEntryActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CustomModelPriceHistoryEntryAction value)
        {
            return value switch
            {
                CustomModelPriceHistoryEntryAction.Created => "created",
                CustomModelPriceHistoryEntryAction.Deleted => "deleted",
                CustomModelPriceHistoryEntryAction.Updated => "updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CustomModelPriceHistoryEntryAction? ToEnum(string value)
        {
            return value switch
            {
                "created" => CustomModelPriceHistoryEntryAction.Created,
                "deleted" => CustomModelPriceHistoryEntryAction.Deleted,
                "updated" => CustomModelPriceHistoryEntryAction.Updated,
                _ => null,
            };
        }
    }
}