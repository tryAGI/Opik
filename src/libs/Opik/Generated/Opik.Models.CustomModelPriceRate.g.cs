
#nullable enable

namespace Opik
{
    /// <summary>
    /// A custom rate on a price row: rate per the field's rate_per units of its usage key
    /// </summary>
    public sealed partial class CustomModelPriceRate
    {
        /// <summary>
        /// A priced field's usage key, or a built-in field's<br/>
        /// Example: video_duration_seconds
        /// </summary>
        /// <example>video_duration_seconds</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("field_key")]
        public string? FieldKey { get; set; }

        /// <summary>
        /// USD per the field's rate_per units<br/>
        /// Example: 0.1
        /// </summary>
        /// <example>0.1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("rate")]
        public string? Rate { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceRate" /> class.
        /// </summary>
        /// <param name="fieldKey">
        /// A priced field's usage key, or a built-in field's<br/>
        /// Example: video_duration_seconds
        /// </param>
        /// <param name="rate">
        /// USD per the field's rate_per units<br/>
        /// Example: 0.1
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceRate(
            string? fieldKey,
            string? rate)
        {
            this.FieldKey = fieldKey;
            this.Rate = rate;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceRate" /> class.
        /// </summary>
        public CustomModelPriceRate()
        {
        }

    }
}