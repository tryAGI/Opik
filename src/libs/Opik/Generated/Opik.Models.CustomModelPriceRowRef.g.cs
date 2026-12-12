
#nullable enable

namespace Opik
{
    /// <summary>
    /// For a default, the organization's row under another name or provider that prices its spans now; null otherwise
    /// </summary>
    public sealed partial class CustomModelPriceRowRef
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        /// Empty means any provider
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string? Provider { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceRowRef" /> class.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="provider">
        /// Empty means any provider
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceRowRef(
            string? model,
            string? provider)
        {
            this.Model = model;
            this.Provider = provider;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceRowRef" /> class.
        /// </summary>
        public CustomModelPriceRowRef()
        {
        }

    }
}