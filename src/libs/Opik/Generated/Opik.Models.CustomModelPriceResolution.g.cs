
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomModelPriceResolution
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string? Provider { get; set; }

        /// <summary>
        /// What a span with this usage costs, in USD
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cost")]
        public string? Cost { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cost_source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.CustomModelPriceResolutionCostSourceJsonConverter))]
        public global::Opik.CustomModelPriceResolutionCostSource? CostSource { get; set; }

        /// <summary>
        /// The organization's list version it was priced with; 0 for the built-in list only
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("list_version")]
        public long? ListVersion { get; set; }

        /// <summary>
        /// Absent when no row prices the model
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("match")]
        public global::Opik.CustomModelPriceMatch? Match { get; set; }

        /// <summary>
        /// The rates that went into the cost
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lines")]
        public global::System.Collections.Generic.IList<global::Opik.CustomModelPriceLine>? Lines { get; set; }

        /// <summary>
        /// What each custom rate added; absent when none applied
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit_lines")]
        public global::System.Collections.Generic.IList<global::Opik.CustomModelPriceUnitLine>? UnitLines { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceResolution" /> class.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="provider"></param>
        /// <param name="cost">
        /// What a span with this usage costs, in USD
        /// </param>
        /// <param name="costSource"></param>
        /// <param name="listVersion">
        /// The organization's list version it was priced with; 0 for the built-in list only
        /// </param>
        /// <param name="match">
        /// Absent when no row prices the model
        /// </param>
        /// <param name="lines">
        /// The rates that went into the cost
        /// </param>
        /// <param name="unitLines">
        /// What each custom rate added; absent when none applied
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceResolution(
            string? model,
            string? provider,
            string? cost,
            global::Opik.CustomModelPriceResolutionCostSource? costSource,
            long? listVersion,
            global::Opik.CustomModelPriceMatch? match,
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceLine>? lines,
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceUnitLine>? unitLines)
        {
            this.Model = model;
            this.Provider = provider;
            this.Cost = cost;
            this.CostSource = costSource;
            this.ListVersion = listVersion;
            this.Match = match;
            this.Lines = lines;
            this.UnitLines = unitLines;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceResolution" /> class.
        /// </summary>
        public CustomModelPriceResolution()
        {
        }

    }
}