
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomModelPriceCatalog
    {
        /// <summary>
        /// The list's version, as the list returns it; send it back as expected_version
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public long? Version { get; set; }

        /// <summary>
        /// The organization's rows by model and provider, then the built-in prices, by provider and model, less those a row of the same model and provider replaces
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("entries")]
        public global::System.Collections.Generic.IList<global::Opik.CustomModelPriceCatalogEntry>? Entries { get; set; }

        /// <summary>
        /// The organization's priced fields, as the list returns them; absent when custom rates are off
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        public global::System.Collections.Generic.IList<global::Opik.CustomModelPriceField>? Fields { get; set; }

        /// <summary>
        /// Fields every organization can rate without defining them; absent when custom rates are off
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("built_in_fields")]
        public global::System.Collections.Generic.IList<global::Opik.CustomModelPriceField>? BuiltInFields { get; set; }

        /// <summary>
        /// Whether this organization can define fields and set custom rates
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_rates_enabled")]
        public bool? CustomRatesEnabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceCatalog" /> class.
        /// </summary>
        /// <param name="version">
        /// The list's version, as the list returns it; send it back as expected_version
        /// </param>
        /// <param name="entries">
        /// The organization's rows by model and provider, then the built-in prices, by provider and model, less those a row of the same model and provider replaces
        /// </param>
        /// <param name="fields">
        /// The organization's priced fields, as the list returns them; absent when custom rates are off
        /// </param>
        /// <param name="builtInFields">
        /// Fields every organization can rate without defining them; absent when custom rates are off
        /// </param>
        /// <param name="customRatesEnabled">
        /// Whether this organization can define fields and set custom rates
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceCatalog(
            long? version,
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceCatalogEntry>? entries,
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceField>? fields,
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceField>? builtInFields,
            bool? customRatesEnabled)
        {
            this.Version = version;
            this.Entries = entries;
            this.Fields = fields;
            this.BuiltInFields = builtInFields;
            this.CustomRatesEnabled = customRatesEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceCatalog" /> class.
        /// </summary>
        public CustomModelPriceCatalog()
        {
        }

    }
}