
#nullable enable

namespace Opik
{
    /// <summary>
    /// Decision models the server refuses for this workspace, each with the region that doesn't serve it: the server's decisions URL region or the workspace's region
    /// </summary>
    public sealed partial class UnavailableDecisionModel
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.UnavailableDecisionModelRegionJsonConverter))]
        public global::Opik.UnavailableDecisionModelRegion? Region { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UnavailableDecisionModel" /> class.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="region"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UnavailableDecisionModel(
            string? model,
            global::Opik.UnavailableDecisionModelRegion? region)
        {
            this.Model = model;
            this.Region = region;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UnavailableDecisionModel" /> class.
        /// </summary>
        public UnavailableDecisionModel()
        {
        }

    }
}