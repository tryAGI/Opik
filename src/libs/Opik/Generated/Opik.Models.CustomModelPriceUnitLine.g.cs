
#nullable enable

namespace Opik
{
    /// <summary>
    /// What one of the organization's custom rates billed. A rate on a built-in token slice (audio_input_tokens, audio_output_tokens, reasoning_tokens) bills tokens the input or output already count, so its cost is part of the token cost; every other rate bills on top of it
    /// </summary>
    public sealed partial class CustomModelPriceUnitLine
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("field_key")]
        public string? FieldKey { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        public string? Unit { get; set; }

        /// <summary>
        /// USD per rate_per units
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rate")]
        public string? Rate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rate_per")]
        public long? RatePer { get; set; }

        /// <summary>
        /// The amount billed at the rate: the usage's count under the key, or for a built-in token slice the tokens split out of the input or output
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("amount")]
        public long? Amount { get; set; }

        /// <summary>
        /// amount × rate ÷ rate_per, in USD
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cost")]
        public string? Cost { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceUnitLine" /> class.
        /// </summary>
        /// <param name="fieldKey"></param>
        /// <param name="label"></param>
        /// <param name="unit"></param>
        /// <param name="rate">
        /// USD per rate_per units
        /// </param>
        /// <param name="ratePer"></param>
        /// <param name="amount">
        /// The amount billed at the rate: the usage's count under the key, or for a built-in token slice the tokens split out of the input or output
        /// </param>
        /// <param name="cost">
        /// amount × rate ÷ rate_per, in USD
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceUnitLine(
            string? fieldKey,
            string? label,
            string? unit,
            string? rate,
            long? ratePer,
            long? amount,
            string? cost)
        {
            this.FieldKey = fieldKey;
            this.Label = label;
            this.Unit = unit;
            this.Rate = rate;
            this.RatePer = ratePer;
            this.Amount = amount;
            this.Cost = cost;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceUnitLine" /> class.
        /// </summary>
        public CustomModelPriceUnitLine()
        {
        }

    }
}