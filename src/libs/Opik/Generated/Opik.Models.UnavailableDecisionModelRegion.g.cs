
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum UnavailableDecisionModelRegion
    {
        /// <summary>
        ///
        /// </summary>
        Eu,
        /// <summary>
        ///
        /// </summary>
        Global,
        /// <summary>
        ///
        /// </summary>
        Unknown,
        /// <summary>
        ///
        /// </summary>
        Us,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UnavailableDecisionModelRegionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UnavailableDecisionModelRegion value)
        {
            return value switch
            {
                UnavailableDecisionModelRegion.Eu => "eu",
                UnavailableDecisionModelRegion.Global => "global",
                UnavailableDecisionModelRegion.Unknown => "unknown",
                UnavailableDecisionModelRegion.Us => "us",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UnavailableDecisionModelRegion? ToEnum(string value)
        {
            return value switch
            {
                "eu" => UnavailableDecisionModelRegion.Eu,
                "global" => UnavailableDecisionModelRegion.Global,
                "unknown" => UnavailableDecisionModelRegion.Unknown,
                "us" => UnavailableDecisionModelRegion.Us,
                _ => null,
            };
        }
    }
}