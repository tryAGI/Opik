
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GuardrailModelUpdate
    {
        /// <summary>
        /// A new note for people; a blank one removes the note
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// A new config, replacing the current one whole; it applies from the next check, with no retrain
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config")]
        public global::Opik.GuardrailModelConfig? Config { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GuardrailModelUpdate" /> class.
        /// </summary>
        /// <param name="description">
        /// A new note for people; a blank one removes the note
        /// </param>
        /// <param name="config">
        /// A new config, replacing the current one whole; it applies from the next check, with no retrain
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GuardrailModelUpdate(
            string? description,
            global::Opik.GuardrailModelConfig? config)
        {
            this.Description = description;
            this.Config = config;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GuardrailModelUpdate" /> class.
        /// </summary>
        public GuardrailModelUpdate()
        {
        }

    }
}