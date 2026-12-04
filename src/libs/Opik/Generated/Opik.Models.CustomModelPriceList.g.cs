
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceList(
            long? version,
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceRow>? rows)
        {
            this.Version = version;
            this.Rows = rows;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceList" /> class.
        /// </summary>
        public CustomModelPriceList()
        {
        }

    }
}