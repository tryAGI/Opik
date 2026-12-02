
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OpenRouterRegionResponse
    {
        /// <summary>
        /// Where the workspace's OpenRouter requests go: the host of its OpenRouter provider's base_url, or of the server's default OpenRouter URL when it has none. unknown for a host other than openrouter.ai, eu.openrouter.ai or us.openrouter.ai
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.OpenRouterRegionResponseRegionJsonConverter))]
        public global::Opik.OpenRouterRegionResponseRegion? Region { get; set; }

        /// <summary>
        /// Decision models the server refuses for this workspace, each with the region that doesn't serve it: the server's decisions URL region or the workspace's region
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unavailable_decision_models")]
        public global::System.Collections.Generic.IList<global::Opik.UnavailableDecisionModel>? UnavailableDecisionModels { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenRouterRegionResponse" /> class.
        /// </summary>
        /// <param name="region">
        /// Where the workspace's OpenRouter requests go: the host of its OpenRouter provider's base_url, or of the server's default OpenRouter URL when it has none. unknown for a host other than openrouter.ai, eu.openrouter.ai or us.openrouter.ai
        /// </param>
        /// <param name="unavailableDecisionModels">
        /// Decision models the server refuses for this workspace, each with the region that doesn't serve it: the server's decisions URL region or the workspace's region
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenRouterRegionResponse(
            global::Opik.OpenRouterRegionResponseRegion? region,
            global::System.Collections.Generic.IList<global::Opik.UnavailableDecisionModel>? unavailableDecisionModels)
        {
            this.Region = region;
            this.UnavailableDecisionModels = unavailableDecisionModels;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenRouterRegionResponse" /> class.
        /// </summary>
        public OpenRouterRegionResponse()
        {
        }

    }
}