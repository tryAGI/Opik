
#nullable enable

namespace Opik
{
    /// <summary>
    /// Up to 100 spans, priced with one load of the prices
    /// </summary>
    public sealed partial class CustomModelPriceResolveRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string? Provider { get; set; }

        /// <summary>
        /// A span's usage, with the keys an SDK sends; empty prices nothing
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        public global::System.Collections.Generic.Dictionary<string, int>? Usage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceResolveRequest" /> class.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="provider"></param>
        /// <param name="usage">
        /// A span's usage, with the keys an SDK sends; empty prices nothing
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceResolveRequest(
            string model,
            string? provider,
            global::System.Collections.Generic.Dictionary<string, int>? usage)
        {
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Provider = provider;
            this.Usage = usage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceResolveRequest" /> class.
        /// </summary>
        public CustomModelPriceResolveRequest()
        {
        }

    }
}