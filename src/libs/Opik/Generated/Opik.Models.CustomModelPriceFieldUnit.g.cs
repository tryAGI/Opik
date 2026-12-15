
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum CustomModelPriceFieldUnit
    {
        /// <summary>
        ///
        /// </summary>
        Character,
        /// <summary>
        ///
        /// </summary>
        Frame,
        /// <summary>
        ///
        /// </summary>
        Image,
        /// <summary>
        ///
        /// </summary>
        Millisecond,
        /// <summary>
        ///
        /// </summary>
        Minute,
        /// <summary>
        ///
        /// </summary>
        Request,
        /// <summary>
        ///
        /// </summary>
        Second,
        /// <summary>
        ///
        /// </summary>
        Token,
        /// <summary>
        ///
        /// </summary>
        Unit,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CustomModelPriceFieldUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CustomModelPriceFieldUnit value)
        {
            return value switch
            {
                CustomModelPriceFieldUnit.Character => "character",
                CustomModelPriceFieldUnit.Frame => "frame",
                CustomModelPriceFieldUnit.Image => "image",
                CustomModelPriceFieldUnit.Millisecond => "millisecond",
                CustomModelPriceFieldUnit.Minute => "minute",
                CustomModelPriceFieldUnit.Request => "request",
                CustomModelPriceFieldUnit.Second => "second",
                CustomModelPriceFieldUnit.Token => "token",
                CustomModelPriceFieldUnit.Unit => "unit",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CustomModelPriceFieldUnit? ToEnum(string value)
        {
            return value switch
            {
                "character" => CustomModelPriceFieldUnit.Character,
                "frame" => CustomModelPriceFieldUnit.Frame,
                "image" => CustomModelPriceFieldUnit.Image,
                "millisecond" => CustomModelPriceFieldUnit.Millisecond,
                "minute" => CustomModelPriceFieldUnit.Minute,
                "request" => CustomModelPriceFieldUnit.Request,
                "second" => CustomModelPriceFieldUnit.Second,
                "token" => CustomModelPriceFieldUnit.Token,
                "unit" => CustomModelPriceFieldUnit.Unit,
                _ => null,
            };
        }
    }
}