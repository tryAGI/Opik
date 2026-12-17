
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class EvaluationStarterBuild
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public global::System.Guid? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        public global::System.Guid? ProjectId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("flow")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.EvaluationStarterBuildFlowJsonConverter))]
        public global::Opik.EvaluationStarterBuildFlow? Flow { get; set; }

        /// <summary>
        /// Null while a goal has not been mapped to a starter yet
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("starter_id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.EvaluationStarterBuildStarterIdJsonConverter))]
        public global::Opik.EvaluationStarterBuildStarterId? StarterId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("harness")]
        public string? Harness { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.EvaluationStarterBuildStatusJsonConverter))]
        public global::Opik.EvaluationStarterBuildStatus? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("goal")]
        public string? Goal { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("proposal")]
        public global::Opik.JsonNode? Proposal { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failure_reason")]
        public string? FailureReason { get; set; }

        /// <summary>
        /// The dataset or test suite created from the build; null until accepted
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dataset_id")]
        public global::System.Guid? DatasetId { get; set; }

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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_updated_at")]
        public global::System.DateTime? LastUpdatedAt { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dataset_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.EvaluationStarterBuildDatasetTypeJsonConverter))]
        public global::Opik.EvaluationStarterBuildDatasetType? DatasetType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationStarterBuild" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="projectId"></param>
        /// <param name="flow"></param>
        /// <param name="starterId">
        /// Null while a goal has not been mapped to a starter yet
        /// </param>
        /// <param name="harness"></param>
        /// <param name="status"></param>
        /// <param name="goal"></param>
        /// <param name="proposal"></param>
        /// <param name="failureReason"></param>
        /// <param name="datasetId">
        /// The dataset or test suite created from the build; null until accepted
        /// </param>
        /// <param name="createdAt"></param>
        /// <param name="createdBy"></param>
        /// <param name="lastUpdatedAt"></param>
        /// <param name="datasetType">
        /// Included only in responses
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationStarterBuild(
            global::System.Guid? id,
            global::System.Guid? projectId,
            global::Opik.EvaluationStarterBuildFlow? flow,
            global::Opik.EvaluationStarterBuildStarterId? starterId,
            string? harness,
            global::Opik.EvaluationStarterBuildStatus? status,
            string? goal,
            global::Opik.JsonNode? proposal,
            string? failureReason,
            global::System.Guid? datasetId,
            global::System.DateTime? createdAt,
            string? createdBy,
            global::System.DateTime? lastUpdatedAt,
            global::Opik.EvaluationStarterBuildDatasetType? datasetType)
        {
            this.Id = id;
            this.ProjectId = projectId;
            this.Flow = flow;
            this.StarterId = starterId;
            this.Harness = harness;
            this.Status = status;
            this.Goal = goal;
            this.Proposal = proposal;
            this.FailureReason = failureReason;
            this.DatasetId = datasetId;
            this.CreatedAt = createdAt;
            this.CreatedBy = createdBy;
            this.LastUpdatedAt = lastUpdatedAt;
            this.DatasetType = datasetType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationStarterBuild" /> class.
        /// </summary>
        public EvaluationStarterBuild()
        {
        }

    }
}