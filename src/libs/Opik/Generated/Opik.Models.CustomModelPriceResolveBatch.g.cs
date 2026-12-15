
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomModelPriceResolveBatch
    {
        /// <summary>
        /// Up to 100 spans, priced with one load of the prices
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Opik.CustomModelPriceResolveRequest> Items { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceResolveBatch" /> class.
        /// </summary>
        /// <param name="items">
        /// Up to 100 spans, priced with one load of the prices
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceResolveBatch(
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceResolveRequest> items)
        {
            this.Items = items ?? throw new global::System.ArgumentNullException(nameof(items));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceResolveBatch" /> class.
        /// </summary>
        public CustomModelPriceResolveBatch()
        {
        }

    }
}