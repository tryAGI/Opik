
#nullable enable

namespace Opik
{
    /// <summary>
    /// The rates that went into the cost
    /// </summary>
    public sealed partial class CustomModelPriceLine
    {
        /// <summary>
        /// Example: input
        /// </summary>
        /// <example>input</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// USD per 1M tokens
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rate_per_million")]
        public string? RatePerMillion { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.CustomModelPriceLineSourceJsonConverter))]
        public global::Opik.CustomModelPriceLineSource? Source { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceLine" /> class.
        /// </summary>
        /// <param name="name">
        /// Example: input
        /// </param>
        /// <param name="ratePerMillion">
        /// USD per 1M tokens
        /// </param>
        /// <param name="source"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceLine(
            string? name,
            string? ratePerMillion,
            global::Opik.CustomModelPriceLineSource? source)
        {
            this.Name = name;
            this.RatePerMillion = ratePerMillion;
            this.Source = source;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceLine" /> class.
        /// </summary>
        public CustomModelPriceLine()
        {
        }

    }
}