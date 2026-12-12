
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PinnedInsightsViews
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pinned")]
        public global::System.Collections.Generic.IList<global::Opik.PinnedInsightsView>? Pinned { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("defaults")]
        public global::System.Collections.Generic.IList<global::Opik.PinnedInsightsView>? Defaults { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PinnedInsightsViews" /> class.
        /// </summary>
        /// <param name="pinned"></param>
        /// <param name="defaults"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PinnedInsightsViews(
            global::System.Collections.Generic.IList<global::Opik.PinnedInsightsView>? pinned,
            global::System.Collections.Generic.IList<global::Opik.PinnedInsightsView>? defaults)
        {
            this.Pinned = pinned;
            this.Defaults = defaults;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PinnedInsightsViews" /> class.
        /// </summary>
        public PinnedInsightsViews()
        {
        }

    }
}