
#nullable enable

namespace Opik
{
    /// <summary>
    /// A usage key the organization prices, in the shape the replace endpoint accepts back
    /// </summary>
    public sealed partial class CustomModelPriceField
    {
        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public global::System.Guid? Id { get; set; }

        /// <summary>
        /// The usage key spans carry, as sent; original_usage. is dropped<br/>
        /// Example: web_search_requests
        /// </summary>
        /// <example>web_search_requests</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("field_key")]
        public string? FieldKey { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("category")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.CustomModelPriceFieldCategoryJsonConverter))]
        public global::Opik.CustomModelPriceFieldCategory? Category { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.CustomModelPriceFieldUnitJsonConverter))]
        public global::Opik.CustomModelPriceFieldUnit? Unit { get; set; }

        /// <summary>
        /// The rates on rows are quoted per this many units<br/>
        /// Example: 1000
        /// </summary>
        /// <example>1000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("rate_per")]
        public long? RatePer { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("note")]
        public string? Note { get; set; }

        /// <summary>
        /// True for a field every organization has; it can be rated but not edited<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("built_in")]
        public bool? BuiltIn { get; set; }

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
        /// Initializes a new instance of the <see cref="CustomModelPriceField" /> class.
        /// </summary>
        /// <param name="id">
        /// Included only in responses
        /// </param>
        /// <param name="fieldKey">
        /// The usage key spans carry, as sent; original_usage. is dropped<br/>
        /// Example: web_search_requests
        /// </param>
        /// <param name="label"></param>
        /// <param name="category"></param>
        /// <param name="unit"></param>
        /// <param name="ratePer">
        /// The rates on rows are quoted per this many units<br/>
        /// Example: 1000
        /// </param>
        /// <param name="note"></param>
        /// <param name="builtIn">
        /// True for a field every organization has; it can be rated but not edited<br/>
        /// Included only in responses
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
        public CustomModelPriceField(
            global::System.Guid? id,
            string? fieldKey,
            string? label,
            global::Opik.CustomModelPriceFieldCategory? category,
            global::Opik.CustomModelPriceFieldUnit? unit,
            long? ratePer,
            string? note,
            bool? builtIn,
            global::System.DateTime? createdAt,
            string? createdBy,
            global::System.DateTime? lastUpdatedAt,
            string? lastUpdatedBy)
        {
            this.Id = id;
            this.FieldKey = fieldKey;
            this.Label = label;
            this.Category = category;
            this.Unit = unit;
            this.RatePer = ratePer;
            this.Note = note;
            this.BuiltIn = builtIn;
            this.CreatedAt = createdAt;
            this.CreatedBy = createdBy;
            this.LastUpdatedAt = lastUpdatedAt;
            this.LastUpdatedBy = lastUpdatedBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceField" /> class.
        /// </summary>
        public CustomModelPriceField()
        {
        }

    }
}