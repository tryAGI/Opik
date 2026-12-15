
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomModelPriceHistoryEntry
    {
        /// <summary>
        /// The list version this change produced
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("list_version")]
        public long? ListVersion { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("row_id")]
        public global::System.Guid? RowId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.CustomModelPriceHistoryEntryActionJsonConverter))]
        public global::Opik.CustomModelPriceHistoryEntryAction? Action { get; set; }

        /// <summary>
        /// price for a row's change, field for a priced field's
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("entity")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.CustomModelPriceHistoryEntryEntityJsonConverter))]
        public global::Opik.CustomModelPriceHistoryEntryEntity? Entity { get; set; }

        /// <summary>
        /// One of the organization's price rows, in the shape the replace endpoint accepts back
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("before")]
        public global::Opik.CustomModelPriceRow? Before { get; set; }

        /// <summary>
        /// One of the organization's price rows, in the shape the replace endpoint accepts back
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("after")]
        public global::Opik.CustomModelPriceRow? After { get; set; }

        /// <summary>
        /// A usage key the organization prices, in the shape the replace endpoint accepts back
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("before_field")]
        public global::Opik.CustomModelPriceField? BeforeField { get; set; }

        /// <summary>
        /// A usage key the organization prices, in the shape the replace endpoint accepts back
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("after_field")]
        public global::Opik.CustomModelPriceField? AfterField { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceHistoryEntry" /> class.
        /// </summary>
        /// <param name="listVersion">
        /// The list version this change produced
        /// </param>
        /// <param name="rowId"></param>
        /// <param name="action"></param>
        /// <param name="entity">
        /// price for a row's change, field for a priced field's
        /// </param>
        /// <param name="before">
        /// One of the organization's price rows, in the shape the replace endpoint accepts back
        /// </param>
        /// <param name="after">
        /// One of the organization's price rows, in the shape the replace endpoint accepts back
        /// </param>
        /// <param name="beforeField">
        /// A usage key the organization prices, in the shape the replace endpoint accepts back
        /// </param>
        /// <param name="afterField">
        /// A usage key the organization prices, in the shape the replace endpoint accepts back
        /// </param>
        /// <param name="createdAt"></param>
        /// <param name="createdBy"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceHistoryEntry(
            long? listVersion,
            global::System.Guid? rowId,
            global::Opik.CustomModelPriceHistoryEntryAction? action,
            global::Opik.CustomModelPriceHistoryEntryEntity? entity,
            global::Opik.CustomModelPriceRow? before,
            global::Opik.CustomModelPriceRow? after,
            global::Opik.CustomModelPriceField? beforeField,
            global::Opik.CustomModelPriceField? afterField,
            global::System.DateTime? createdAt,
            string? createdBy)
        {
            this.ListVersion = listVersion;
            this.RowId = rowId;
            this.Action = action;
            this.Entity = entity;
            this.Before = before;
            this.After = after;
            this.BeforeField = beforeField;
            this.AfterField = afterField;
            this.CreatedAt = createdAt;
            this.CreatedBy = createdBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceHistoryEntry" /> class.
        /// </summary>
        public CustomModelPriceHistoryEntry()
        {
        }

    }
}