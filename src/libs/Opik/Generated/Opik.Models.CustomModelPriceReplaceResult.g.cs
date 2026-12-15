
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
        /// Fields this save adds; absent when it leaves the fields as they are
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields_created")]
        public global::System.Collections.Generic.IList<global::Opik.CustomModelPriceField>? FieldsCreated { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields_updated")]
        public global::System.Collections.Generic.IList<global::Opik.CustomModelPriceFieldChange>? FieldsUpdated { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields_deleted")]
        public global::System.Collections.Generic.IList<global::Opik.CustomModelPriceField>? FieldsDeleted { get; set; }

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
        /// <param name="fieldsCreated">
        /// Fields this save adds; absent when it leaves the fields as they are
        /// </param>
        /// <param name="fieldsUpdated"></param>
        /// <param name="fieldsDeleted"></param>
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
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceField>? fieldsCreated,
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceFieldChange>? fieldsUpdated,
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceField>? fieldsDeleted,
            global::System.Collections.Generic.IList<global::Opik.Problem>? warnings)
        {
            this.Version = version;
            this.Saved = saved;
            this.Created = created;
            this.Updated = updated;
            this.Deleted = deleted;
            this.Unchanged = unchanged;
            this.FieldsCreated = fieldsCreated;
            this.FieldsUpdated = fieldsUpdated;
            this.FieldsDeleted = fieldsDeleted;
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