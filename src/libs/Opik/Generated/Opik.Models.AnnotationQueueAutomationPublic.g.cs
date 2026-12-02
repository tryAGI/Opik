
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AnnotationQueueAutomationPublic
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// Items matching every filter of any one group are added. Filters are those of the traces and threads endpoints
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter_groups")]
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::Opik.AutomationFilterPublic>>? FilterGroups { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_items_in_queue")]
        public int? MaxItemsInQueue { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotationQueueAutomationPublic" /> class.
        /// </summary>
        /// <param name="enabled"></param>
        /// <param name="filterGroups">
        /// Items matching every filter of any one group are added. Filters are those of the traces and threads endpoints
        /// </param>
        /// <param name="maxItemsInQueue"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnnotationQueueAutomationPublic(
            bool? enabled,
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::Opik.AutomationFilterPublic>>? filterGroups,
            int? maxItemsInQueue)
        {
            this.Enabled = enabled;
            this.FilterGroups = filterGroups;
            this.MaxItemsInQueue = maxItemsInQueue;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotationQueueAutomationPublic" /> class.
        /// </summary>
        public AnnotationQueueAutomationPublic()
        {
        }

    }
}