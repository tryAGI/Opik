
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomModelPriceFieldChange
    {
        /// <summary>
        /// A usage key the organization prices, in the shape the replace endpoint accepts back
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("before")]
        public global::Opik.CustomModelPriceField? Before { get; set; }

        /// <summary>
        /// A usage key the organization prices, in the shape the replace endpoint accepts back
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("after")]
        public global::Opik.CustomModelPriceField? After { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceFieldChange" /> class.
        /// </summary>
        /// <param name="before">
        /// A usage key the organization prices, in the shape the replace endpoint accepts back
        /// </param>
        /// <param name="after">
        /// A usage key the organization prices, in the shape the replace endpoint accepts back
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceFieldChange(
            global::Opik.CustomModelPriceField? before,
            global::Opik.CustomModelPriceField? after)
        {
            this.Before = before;
            this.After = after;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceFieldChange" /> class.
        /// </summary>
        public CustomModelPriceFieldChange()
        {
        }

    }
}