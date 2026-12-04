
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomModelPriceReplace
    {
        /// <summary>
        /// The whole list after the change; rows left out are deleted
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rows")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Opik.JsonNode> Rows { get; set; }

        /// <summary>
        /// The version the rows were read at; a newer list answers 409 and saves nothing
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expected_version")]
        public long? ExpectedVersion { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceReplace" /> class.
        /// </summary>
        /// <param name="rows">
        /// The whole list after the change; rows left out are deleted
        /// </param>
        /// <param name="expectedVersion">
        /// The version the rows were read at; a newer list answers 409 and saves nothing
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceReplace(
            global::System.Collections.Generic.IList<global::Opik.JsonNode> rows,
            long? expectedVersion)
        {
            this.Rows = rows ?? throw new global::System.ArgumentNullException(nameof(rows));
            this.ExpectedVersion = expectedVersion;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceReplace" /> class.
        /// </summary>
        public CustomModelPriceReplace()
        {
        }

    }
}