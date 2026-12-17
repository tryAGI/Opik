
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class EvaluationStarterProposal
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid ProjectId { get; set; }

        /// <summary>
        /// Name of the dataset or test suite to create
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// How the cases were made. May be left out: it is 'code' without a build, and the build's own with one
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("flow")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.EvaluationStarterProposalFlowJsonConverter))]
        public global::Opik.EvaluationStarterProposalFlow? Flow { get; set; }

        /// <summary>
        /// The build whose proposal this is. Required unless flow is code
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("build_id")]
        public global::System.Guid? BuildId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("starter_id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.EvaluationStarterProposalStarterIdJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Opik.EvaluationStarterProposalStarterId StarterId { get; set; }

        /// <summary>
        /// The client that ran the flow, e.g. claude_code
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("harness")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Harness { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cases")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Opik.EvaluationStarterCase> Cases { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("checks")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Opik.EvaluationStarterCheck> Checks { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationStarterProposal" /> class.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="name">
        /// Name of the dataset or test suite to create
        /// </param>
        /// <param name="starterId"></param>
        /// <param name="harness">
        /// The client that ran the flow, e.g. claude_code
        /// </param>
        /// <param name="cases"></param>
        /// <param name="checks"></param>
        /// <param name="description"></param>
        /// <param name="flow">
        /// How the cases were made. May be left out: it is 'code' without a build, and the build's own with one
        /// </param>
        /// <param name="buildId">
        /// The build whose proposal this is. Required unless flow is code
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationStarterProposal(
            global::System.Guid projectId,
            string name,
            global::Opik.EvaluationStarterProposalStarterId starterId,
            string harness,
            global::System.Collections.Generic.IList<global::Opik.EvaluationStarterCase> cases,
            global::System.Collections.Generic.IList<global::Opik.EvaluationStarterCheck> checks,
            string? description,
            global::Opik.EvaluationStarterProposalFlow? flow,
            global::System.Guid? buildId)
        {
            this.ProjectId = projectId;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Flow = flow;
            this.BuildId = buildId;
            this.StarterId = starterId;
            this.Harness = harness ?? throw new global::System.ArgumentNullException(nameof(harness));
            this.Cases = cases ?? throw new global::System.ArgumentNullException(nameof(cases));
            this.Checks = checks ?? throw new global::System.ArgumentNullException(nameof(checks));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationStarterProposal" /> class.
        /// </summary>
        public EvaluationStarterProposal()
        {
        }

    }
}