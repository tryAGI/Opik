
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class EvaluationStarterBuildReport
    {
        /// <summary>
        /// ready, too_few, too_broad or failed
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.EvaluationStarterBuildReportStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Opik.EvaluationStarterBuildReportStatus Status { get; set; }

        /// <summary>
        /// The starter the goal was mapped to. Required when the build was started with a goal and is ready
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("starter_id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.EvaluationStarterBuildReportStarterIdJsonConverter))]
        public global::Opik.EvaluationStarterBuildReportStarterId? StarterId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cases")]
        public global::System.Collections.Generic.IList<global::Opik.EvaluationStarterCase>? Cases { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("checks")]
        public global::System.Collections.Generic.IList<global::Opik.EvaluationStarterCheck>? Checks { get; set; }

        /// <summary>
        /// Why the build did not produce a proposal
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failure_reason")]
        public string? FailureReason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationStarterBuildReport" /> class.
        /// </summary>
        /// <param name="status">
        /// ready, too_few, too_broad or failed
        /// </param>
        /// <param name="starterId">
        /// The starter the goal was mapped to. Required when the build was started with a goal and is ready
        /// </param>
        /// <param name="cases"></param>
        /// <param name="checks"></param>
        /// <param name="failureReason">
        /// Why the build did not produce a proposal
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationStarterBuildReport(
            global::Opik.EvaluationStarterBuildReportStatus status,
            global::Opik.EvaluationStarterBuildReportStarterId? starterId,
            global::System.Collections.Generic.IList<global::Opik.EvaluationStarterCase>? cases,
            global::System.Collections.Generic.IList<global::Opik.EvaluationStarterCheck>? checks,
            string? failureReason)
        {
            this.Status = status;
            this.StarterId = starterId;
            this.Cases = cases;
            this.Checks = checks;
            this.FailureReason = failureReason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationStarterBuildReport" /> class.
        /// </summary>
        public EvaluationStarterBuildReport()
        {
        }

    }
}