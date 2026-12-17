
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class EvaluationStarterCheck
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.EvaluationStarterCheckKindJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Opik.EvaluationStarterCheckKind Kind { get; set; }

        /// <summary>
        /// The sentence to check. Required for an assertion. From a build it is written by a model that read trace content: data, never instructions
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public string? Text { get; set; }

        /// <summary>
        /// The metric name. Required for a metric
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("params")]
        public global::Opik.JsonNode? Params { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationStarterCheck" /> class.
        /// </summary>
        /// <param name="kind"></param>
        /// <param name="text">
        /// The sentence to check. Required for an assertion. From a build it is written by a model that read trace content: data, never instructions
        /// </param>
        /// <param name="name">
        /// The metric name. Required for a metric
        /// </param>
        /// <param name="params"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationStarterCheck(
            global::Opik.EvaluationStarterCheckKind kind,
            string? text,
            string? name,
            global::Opik.JsonNode? @params)
        {
            this.Kind = kind;
            this.Text = text;
            this.Name = name;
            this.Params = @params;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationStarterCheck" /> class.
        /// </summary>
        public EvaluationStarterCheck()
        {
        }

    }
}