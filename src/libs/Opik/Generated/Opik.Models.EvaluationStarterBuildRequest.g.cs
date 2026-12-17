
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class EvaluationStarterBuildRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid ProjectId { get; set; }

        /// <summary>
        /// The starter to build. Exactly one of starter_id and goal is set
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("starter_id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.EvaluationStarterBuildRequestStarterIdJsonConverter))]
        public global::Opik.EvaluationStarterBuildRequestStarterId? StarterId { get; set; }

        /// <summary>
        /// A goal in the user's words, mapped to the closest starter. Exactly one of starter_id and goal is set
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("goal")]
        public string? Goal { get; set; }

        /// <summary>
        /// The client that ran the flow, e.g. claude_code
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("harness")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Harness { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationStarterBuildRequest" /> class.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="harness">
        /// The client that ran the flow, e.g. claude_code
        /// </param>
        /// <param name="starterId">
        /// The starter to build. Exactly one of starter_id and goal is set
        /// </param>
        /// <param name="goal">
        /// A goal in the user's words, mapped to the closest starter. Exactly one of starter_id and goal is set
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationStarterBuildRequest(
            global::System.Guid projectId,
            string harness,
            global::Opik.EvaluationStarterBuildRequestStarterId? starterId,
            string? goal)
        {
            this.ProjectId = projectId;
            this.StarterId = starterId;
            this.Goal = goal;
            this.Harness = harness ?? throw new global::System.ArgumentNullException(nameof(harness));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationStarterBuildRequest" /> class.
        /// </summary>
        public EvaluationStarterBuildRequest()
        {
        }

    }
}