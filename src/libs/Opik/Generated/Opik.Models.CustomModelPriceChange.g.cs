
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomModelPriceChange
    {
        /// <summary>
        /// One of the organization's price rows, in the shape the replace endpoint accepts back
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("before")]
        public global::Opik.CustomModelPriceRow? Before { get; set; }

        /// <summary>
        /// One of the organization's price rows, in the shape the replace endpoint accepts back
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("after")]
        public global::Opik.CustomModelPriceRow? After { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceChange" /> class.
        /// </summary>
        /// <param name="before">
        /// One of the organization's price rows, in the shape the replace endpoint accepts back
        /// </param>
        /// <param name="after">
        /// One of the organization's price rows, in the shape the replace endpoint accepts back
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceChange(
            global::Opik.CustomModelPriceRow? before,
            global::Opik.CustomModelPriceRow? after)
        {
            this.Before = before;
            this.After = after;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceChange" /> class.
        /// </summary>
        public CustomModelPriceChange()
        {
        }

    }
}