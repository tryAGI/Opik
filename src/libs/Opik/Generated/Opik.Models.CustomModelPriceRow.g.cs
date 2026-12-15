
#nullable enable

namespace Opik
{
    /// <summary>
    /// One of the organization's price rows, in the shape the replace endpoint accepts back
    /// </summary>
    public sealed partial class CustomModelPriceRow
    {
        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public global::System.Guid? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        /// Empty means any provider
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string? Provider { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.CustomModelPriceRowKindJsonConverter))]
        public global::Opik.CustomModelPriceRowKind? Kind { get; set; }

        /// <summary>
        /// USD per 1M input tokens; absent means the built-in rate<br/>
        /// Example: 1.25
        /// </summary>
        /// <example>1.25</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_price")]
        public string? InputPrice { get; set; }

        /// <summary>
        /// USD per 1M output tokens; absent means the built-in rate<br/>
        /// Example: 10
        /// </summary>
        /// <example>10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_price")]
        public string? OutputPrice { get; set; }

        /// <summary>
        /// USD per 1M cached input tokens read; absent means the built-in rate
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_read_price")]
        public string? CacheReadPrice { get; set; }

        /// <summary>
        /// USD per 1M input tokens written to the cache; absent means the built-in rate
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_write_price")]
        public string? CacheWritePrice { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alias_of")]
        public global::Opik.CustomModelPriceAliasOf? AliasOf { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("note")]
        public string? Note { get; set; }

        /// <summary>
        /// Rates for priced fields; absent when custom rates are off. Left out of a replace, the saved rates stay
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_rates")]
        public global::System.Collections.Generic.IList<global::Opik.CustomModelPriceRate>? CustomRates { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_updated_at")]
        public global::System.DateTime? LastUpdatedAt { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_updated_by")]
        public string? LastUpdatedBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceRow" /> class.
        /// </summary>
        /// <param name="id">
        /// Included only in responses
        /// </param>
        /// <param name="model"></param>
        /// <param name="provider">
        /// Empty means any provider
        /// </param>
        /// <param name="kind"></param>
        /// <param name="inputPrice">
        /// USD per 1M input tokens; absent means the built-in rate<br/>
        /// Example: 1.25
        /// </param>
        /// <param name="outputPrice">
        /// USD per 1M output tokens; absent means the built-in rate<br/>
        /// Example: 10
        /// </param>
        /// <param name="cacheReadPrice">
        /// USD per 1M cached input tokens read; absent means the built-in rate
        /// </param>
        /// <param name="cacheWritePrice">
        /// USD per 1M input tokens written to the cache; absent means the built-in rate
        /// </param>
        /// <param name="aliasOf"></param>
        /// <param name="note"></param>
        /// <param name="customRates">
        /// Rates for priced fields; absent when custom rates are off. Left out of a replace, the saved rates stay
        /// </param>
        /// <param name="createdAt">
        /// Included only in responses
        /// </param>
        /// <param name="createdBy">
        /// Included only in responses
        /// </param>
        /// <param name="lastUpdatedAt">
        /// Included only in responses
        /// </param>
        /// <param name="lastUpdatedBy">
        /// Included only in responses
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceRow(
            global::System.Guid? id,
            string? model,
            string? provider,
            global::Opik.CustomModelPriceRowKind? kind,
            string? inputPrice,
            string? outputPrice,
            string? cacheReadPrice,
            string? cacheWritePrice,
            global::Opik.CustomModelPriceAliasOf? aliasOf,
            string? note,
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceRate>? customRates,
            global::System.DateTime? createdAt,
            string? createdBy,
            global::System.DateTime? lastUpdatedAt,
            string? lastUpdatedBy)
        {
            this.Id = id;
            this.Model = model;
            this.Provider = provider;
            this.Kind = kind;
            this.InputPrice = inputPrice;
            this.OutputPrice = outputPrice;
            this.CacheReadPrice = cacheReadPrice;
            this.CacheWritePrice = cacheWritePrice;
            this.AliasOf = aliasOf;
            this.Note = note;
            this.CustomRates = customRates;
            this.CreatedAt = createdAt;
            this.CreatedBy = createdBy;
            this.LastUpdatedAt = lastUpdatedAt;
            this.LastUpdatedBy = lastUpdatedBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceRow" /> class.
        /// </summary>
        public CustomModelPriceRow()
        {
        }

    }
}