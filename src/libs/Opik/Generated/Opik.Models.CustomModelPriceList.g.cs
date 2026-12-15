
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomModelPriceList
    {
        /// <summary>
        /// Raised by every saved change; send it back as expected_version
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public long? Version { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rows")]
        public global::System.Collections.Generic.IList<global::Opik.CustomModelPriceRow>? Rows { get; set; }

        /// <summary>
        /// The organization's priced fields; absent when custom rates are off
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
        /// Initializes a new instance of the <see cref="CustomModelPriceList" /> class.
        /// </summary>
        /// <param name="version">
        /// Raised by every saved change; send it back as expected_version
        /// </param>
        /// <param name="rows"></param>
        /// <param name="fields">
        /// The organization's priced fields; absent when custom rates are off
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
        public CustomModelPriceList(
            long? version,
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceRow>? rows,
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceField>? fields,
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceField>? builtInFields,
            bool? customRatesEnabled)
        {
            this.Version = version;
            this.Rows = rows;
            this.Fields = fields;
            this.BuiltInFields = builtInFields;
            this.CustomRatesEnabled = customRatesEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceList" /> class.
        /// </summary>
        public CustomModelPriceList()
        {
        }

    }
}