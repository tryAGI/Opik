
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomModelPriceProblems
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("errors")]
        public global::System.Collections.Generic.IList<global::Opik.Problem>? Errors { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warnings")]
        public global::System.Collections.Generic.IList<global::Opik.Problem>? Warnings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceProblems" /> class.
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="warnings"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceProblems(
            global::System.Collections.Generic.IList<global::Opik.Problem>? errors,
            global::System.Collections.Generic.IList<global::Opik.Problem>? warnings)
        {
            this.Errors = errors;
            this.Warnings = warnings;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceProblems" /> class.
        /// </summary>
        public CustomModelPriceProblems()
        {
        }

    }
}