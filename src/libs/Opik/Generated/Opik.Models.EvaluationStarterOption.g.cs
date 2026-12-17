
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class EvaluationStarterOption
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.EvaluationStarterOptionIdJsonConverter))]
        public global::Opik.EvaluationStarterOptionId? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("group")]
        public string? Group { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.EvaluationStarterOptionTypeJsonConverter))]
        public global::Opik.EvaluationStarterOptionType? Type { get; set; }

        /// <summary>
        /// The dataset or test suite already created from this starter in the project; null when none
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dataset_id")]
        public global::System.Guid? DatasetId { get; set; }

        /// <summary>
        /// Whether the project's data puts this starter among the first to offer
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("suggested")]
        public bool? Suggested { get; set; }

        /// <summary>
        /// What in the project's data supports this starter; null when nothing does
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationStarterOption" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="group"></param>
        /// <param name="type"></param>
        /// <param name="datasetId">
        /// The dataset or test suite already created from this starter in the project; null when none
        /// </param>
        /// <param name="suggested">
        /// Whether the project's data puts this starter among the first to offer
        /// </param>
        /// <param name="reason">
        /// What in the project's data supports this starter; null when nothing does
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationStarterOption(
            global::Opik.EvaluationStarterOptionId? id,
            string? name,
            string? group,
            global::Opik.EvaluationStarterOptionType? type,
            global::System.Guid? datasetId,
            bool? suggested,
            string? reason)
        {
            this.Id = id;
            this.Name = name;
            this.Group = group;
            this.Type = type;
            this.DatasetId = datasetId;
            this.Suggested = suggested;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationStarterOption" /> class.
        /// </summary>
        public EvaluationStarterOption()
        {
        }

    }
}