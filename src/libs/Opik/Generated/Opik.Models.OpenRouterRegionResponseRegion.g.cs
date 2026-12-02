
#nullable enable

namespace Opik
{
    /// <summary>
    /// Where the workspace's OpenRouter requests go: the host of its OpenRouter provider's base_url, or of the server's default OpenRouter URL when it has none. unknown for a host other than openrouter.ai, eu.openrouter.ai or us.openrouter.ai
    /// </summary>
    public enum OpenRouterRegionResponseRegion
    {
        /// <summary>
        /// the host of its OpenRouter provider's base_url, or of the server's default OpenRouter URL when it has none. unknown for a host other than openrouter.ai, eu.openrouter.ai or us.openrouter.ai
        /// </summary>
        Eu,
        /// <summary>
        ///
        /// </summary>
        Global,
        /// <summary>
        /// the host of its OpenRouter provider's base_url, or of the server's default OpenRouter URL when it has none. unknown for a host other than openrouter.ai, eu.openrouter.ai or us.openrouter.ai
        /// </summary>
        Unknown,
        /// <summary>
        /// the host of its OpenRouter provider's base_url, or of the server's default OpenRouter URL when it has none. unknown for a host other than openrouter.ai, eu.openrouter.ai or us.openrouter.ai
        /// </summary>
        Us,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OpenRouterRegionResponseRegionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OpenRouterRegionResponseRegion value)
        {
            return value switch
            {
                OpenRouterRegionResponseRegion.Eu => "eu",
                OpenRouterRegionResponseRegion.Global => "global",
                OpenRouterRegionResponseRegion.Unknown => "unknown",
                OpenRouterRegionResponseRegion.Us => "us",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OpenRouterRegionResponseRegion? ToEnum(string value)
        {
            return value switch
            {
                "eu" => OpenRouterRegionResponseRegion.Eu,
                "global" => OpenRouterRegionResponseRegion.Global,
                "unknown" => OpenRouterRegionResponseRegion.Unknown,
                "us" => OpenRouterRegionResponseRegion.Us,
                _ => null,
            };
        }
    }
}