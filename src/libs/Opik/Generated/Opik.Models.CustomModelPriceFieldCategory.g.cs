
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum CustomModelPriceFieldCategory
    {
        /// <summary>
        ///
        /// </summary>
        Audio,
        /// <summary>
        ///
        /// </summary>
        Image,
        /// <summary>
        ///
        /// </summary>
        Other,
        /// <summary>
        ///
        /// </summary>
        Request,
        /// <summary>
        ///
        /// </summary>
        Video,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CustomModelPriceFieldCategoryExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CustomModelPriceFieldCategory value)
        {
            return value switch
            {
                CustomModelPriceFieldCategory.Audio => "audio",
                CustomModelPriceFieldCategory.Image => "image",
                CustomModelPriceFieldCategory.Other => "other",
                CustomModelPriceFieldCategory.Request => "request",
                CustomModelPriceFieldCategory.Video => "video",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CustomModelPriceFieldCategory? ToEnum(string value)
        {
            return value switch
            {
                "audio" => CustomModelPriceFieldCategory.Audio,
                "image" => CustomModelPriceFieldCategory.Image,
                "other" => CustomModelPriceFieldCategory.Other,
                "request" => CustomModelPriceFieldCategory.Request,
                "video" => CustomModelPriceFieldCategory.Video,
                _ => null,
            };
        }
    }
}