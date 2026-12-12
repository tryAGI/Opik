
#nullable enable

namespace Opik
{
    /// <summary>
    /// Rates in USD per 1M tokens, in the format price rows use; null when not set
    /// </summary>
    public sealed partial class CustomModelPriceRates
    {
        /// <summary>
        /// Example: 2.5
        /// </summary>
        /// <example>2.5</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_price")]
        public string? InputPrice { get; set; }

        /// <summary>
        /// Example: 10
        /// </summary>
        /// <example>10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_price")]
        public string? OutputPrice { get; set; }

        /// <summary>
        /// Cached input tokens read
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_read_price")]
        public string? CacheReadPrice { get; set; }

        /// <summary>
        /// Input tokens written to the cache
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_write_price")]
        public string? CacheWritePrice { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceRates" /> class.
        /// </summary>
        /// <param name="inputPrice">
        /// Example: 2.5
        /// </param>
        /// <param name="outputPrice">
        /// Example: 10
        /// </param>
        /// <param name="cacheReadPrice">
        /// Cached input tokens read
        /// </param>
        /// <param name="cacheWritePrice">
        /// Input tokens written to the cache
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceRates(
            string? inputPrice,
            string? outputPrice,
            string? cacheReadPrice,
            string? cacheWritePrice)
        {
            this.InputPrice = inputPrice;
            this.OutputPrice = outputPrice;
            this.CacheReadPrice = cacheReadPrice;
            this.CacheWritePrice = cacheWritePrice;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceRates" /> class.
        /// </summary>
        public CustomModelPriceRates()
        {
        }

    }
}