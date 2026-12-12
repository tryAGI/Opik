
#nullable enable

namespace Opik
{
    /// <summary>
    /// A model the organization can price with: one of its rows, or a built-in price no row of the same model and provider replaces
    /// </summary>
    public sealed partial class CustomModelPriceCatalogEntry
    {
        /// <summary>
        /// The row's model as saved, or the built-in price's model as its price file spells it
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
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.CustomModelPriceCatalogEntryTypeJsonConverter))]
        public global::Opik.CustomModelPriceCatalogEntryType? Type { get; set; }

        /// <summary>
        /// The built-in price's mode, such as chat or embedding; null without a built-in price
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        public string? Mode { get; set; }

        /// <summary>
        /// Rates in USD per 1M tokens, in the format price rows use; null when not set
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("built_in")]
        public global::Opik.CustomModelPriceRates? BuiltIn { get; set; }

        /// <summary>
        /// Rates in USD per 1M tokens, in the format price rows use; null when not set
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prices")]
        public global::Opik.CustomModelPriceRates? Prices { get; set; }

        /// <summary>
        /// Rates in USD per 1M tokens, in the format price rows use; null when not set
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alias_prices")]
        public global::Opik.CustomModelPriceRates? AliasPrices { get; set; }

        /// <summary>
        /// One of the organization's price rows, in the shape the replace endpoint accepts back
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("row")]
        public global::Opik.CustomModelPriceRow? Row { get; set; }

        /// <summary>
        /// For a default, the organization's row under another name or provider that prices its spans now; null otherwise
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("priced_by")]
        public global::Opik.CustomModelPriceRowRef? PricedBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceCatalogEntry" /> class.
        /// </summary>
        /// <param name="model">
        /// The row's model as saved, or the built-in price's model as its price file spells it
        /// </param>
        /// <param name="provider">
        /// Empty means any provider
        /// </param>
        /// <param name="type"></param>
        /// <param name="mode">
        /// The built-in price's mode, such as chat or embedding; null without a built-in price
        /// </param>
        /// <param name="builtIn">
        /// Rates in USD per 1M tokens, in the format price rows use; null when not set
        /// </param>
        /// <param name="prices">
        /// Rates in USD per 1M tokens, in the format price rows use; null when not set
        /// </param>
        /// <param name="aliasPrices">
        /// Rates in USD per 1M tokens, in the format price rows use; null when not set
        /// </param>
        /// <param name="row">
        /// One of the organization's price rows, in the shape the replace endpoint accepts back
        /// </param>
        /// <param name="pricedBy">
        /// For a default, the organization's row under another name or provider that prices its spans now; null otherwise
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceCatalogEntry(
            string? model,
            string? provider,
            global::Opik.CustomModelPriceCatalogEntryType? type,
            string? mode,
            global::Opik.CustomModelPriceRates? builtIn,
            global::Opik.CustomModelPriceRates? prices,
            global::Opik.CustomModelPriceRates? aliasPrices,
            global::Opik.CustomModelPriceRow? row,
            global::Opik.CustomModelPriceRowRef? pricedBy)
        {
            this.Model = model;
            this.Provider = provider;
            this.Type = type;
            this.Mode = mode;
            this.BuiltIn = builtIn;
            this.Prices = prices;
            this.AliasPrices = aliasPrices;
            this.Row = row;
            this.PricedBy = pricedBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceCatalogEntry" /> class.
        /// </summary>
        public CustomModelPriceCatalogEntry()
        {
        }

    }
}