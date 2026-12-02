
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OnlineScoringStatus
    {
        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rule_id")]
        public global::System.Guid? RuleId { get; set; }

        /// <summary>
        /// Set for a test suite's assertion judge, whose rule id is not stable<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("suite_assertion")]
        public bool? SuiteAssertion { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.OnlineScoringStatusStateJsonConverter))]
        public global::Opik.OnlineScoringStatusState? State { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.OnlineScoringStatusReasonJsonConverter))]
        public global::Opik.OnlineScoringStatusReason? Reason { get; set; }

        /// <summary>
        /// The failed delivery while retrying; 0 otherwise<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attempt")]
        public int? Attempt { get; set; }

        /// <summary>
        /// Deliveries before giving up while retrying; 0 otherwise<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_attempts")]
        public int? MaxAttempts { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OnlineScoringStatus" /> class.
        /// </summary>
        /// <param name="ruleId">
        /// Included only in responses
        /// </param>
        /// <param name="suiteAssertion">
        /// Set for a test suite's assertion judge, whose rule id is not stable<br/>
        /// Included only in responses
        /// </param>
        /// <param name="state">
        /// Included only in responses
        /// </param>
        /// <param name="reason">
        /// Included only in responses
        /// </param>
        /// <param name="attempt">
        /// The failed delivery while retrying; 0 otherwise<br/>
        /// Included only in responses
        /// </param>
        /// <param name="maxAttempts">
        /// Deliveries before giving up while retrying; 0 otherwise<br/>
        /// Included only in responses
        /// </param>
        /// <param name="updatedAt">
        /// Included only in responses
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OnlineScoringStatus(
            global::System.Guid? ruleId,
            bool? suiteAssertion,
            global::Opik.OnlineScoringStatusState? state,
            global::Opik.OnlineScoringStatusReason? reason,
            int? attempt,
            int? maxAttempts,
            global::System.DateTime? updatedAt)
        {
            this.RuleId = ruleId;
            this.SuiteAssertion = suiteAssertion;
            this.State = state;
            this.Reason = reason;
            this.Attempt = attempt;
            this.MaxAttempts = maxAttempts;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OnlineScoringStatus" /> class.
        /// </summary>
        public OnlineScoringStatus()
        {
        }

    }
}