
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class EvaluationStarterOffer
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        public global::System.Guid? ProjectId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.EvaluationStarterOfferStateJsonConverter))]
        public global::Opik.EvaluationStarterOfferState? State { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trace_count")]
        public long? TraceCount { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("min_traces")]
        public int? MinTraces { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("starters")]
        public global::System.Collections.Generic.IList<global::Opik.EvaluationStarterOption>? Starters { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationStarterOffer" /> class.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="state"></param>
        /// <param name="traceCount"></param>
        /// <param name="minTraces"></param>
        /// <param name="starters"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationStarterOffer(
            global::System.Guid? projectId,
            global::Opik.EvaluationStarterOfferState? state,
            long? traceCount,
            int? minTraces,
            global::System.Collections.Generic.IList<global::Opik.EvaluationStarterOption>? starters)
        {
            this.ProjectId = projectId;
            this.State = state;
            this.TraceCount = traceCount;
            this.MinTraces = minTraces;
            this.Starters = starters;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationStarterOffer" /> class.
        /// </summary>
        public EvaluationStarterOffer()
        {
        }

    }
}