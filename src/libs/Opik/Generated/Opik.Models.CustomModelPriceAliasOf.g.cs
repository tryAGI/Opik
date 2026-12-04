
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomModelPriceAliasOf
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        /// Empty means the span's own provider
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string? Provider { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceAliasOf" /> class.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="provider">
        /// Empty means the span's own provider
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceAliasOf(
            string? model,
            string? provider)
        {
            this.Model = model;
            this.Provider = provider;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceAliasOf" /> class.
        /// </summary>
        public CustomModelPriceAliasOf()
        {
        }

    }
}