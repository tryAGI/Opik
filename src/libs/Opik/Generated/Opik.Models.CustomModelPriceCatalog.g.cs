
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceCatalog(
            long? version,
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceCatalogEntry>? entries)
        {
            this.Version = version;
            this.Entries = entries;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceCatalog" /> class.
        /// </summary>
        public CustomModelPriceCatalog()
        {
        }

    }
}