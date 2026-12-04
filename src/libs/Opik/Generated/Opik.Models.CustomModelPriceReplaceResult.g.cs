
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomModelPriceReplaceResult
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public long? Version { get; set; }

        /// <summary>
        /// False for a dry run, and when the rows sent match the stored list
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("saved")]
        public bool? Saved { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created")]
        public global::System.Collections.Generic.IList<global::Opik.CustomModelPriceRow>? Created { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated")]
        public global::System.Collections.Generic.IList<global::Opik.CustomModelPriceChange>? Updated { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deleted")]
        public global::System.Collections.Generic.IList<global::Opik.CustomModelPriceRow>? Deleted { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unchanged")]
        public int? Unchanged { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warnings")]
        public global::System.Collections.Generic.IList<global::Opik.Problem>? Warnings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceReplaceResult" /> class.
        /// </summary>
        /// <param name="version"></param>
        /// <param name="saved">
        /// False for a dry run, and when the rows sent match the stored list
        /// </param>
        /// <param name="created"></param>
        /// <param name="updated"></param>
        /// <param name="deleted"></param>
        /// <param name="unchanged"></param>
        /// <param name="warnings"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceReplaceResult(
            long? version,
            bool? saved,
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceRow>? created,
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceChange>? updated,
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceRow>? deleted,
            int? unchanged,
            global::System.Collections.Generic.IList<global::Opik.Problem>? warnings)
        {
            this.Version = version;
            this.Saved = saved;
            this.Created = created;
            this.Updated = updated;
            this.Deleted = deleted;
            this.Unchanged = unchanged;
            this.Warnings = warnings;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceReplaceResult" /> class.
        /// </summary>
        public CustomModelPriceReplaceResult()
        {
        }

    }
}