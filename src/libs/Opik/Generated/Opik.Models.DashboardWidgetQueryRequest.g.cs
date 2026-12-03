
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DashboardWidgetQueryRequest
    {
        /// <summary>
        /// Start of the date range, bound to {{window_start}} in the dashboard saved query. Omit for all time.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interval_start")]
        public global::System.DateTime? IntervalStart { get; set; }

        /// <summary>
        /// End of the date range, bound to {{window_end}} in the dashboard saved query. Omit for now.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interval_end")]
        public global::System.DateTime? IntervalEnd { get; set; }

        /// <summary>
        /// For a view widget: the name of the view input whose saved query to run.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        public string? Input { get; set; }

        /// <summary>
        /// For a view widget: the version of the widget's view to read the input from. Omit for the version the saved widget pins.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public int? Version { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardWidgetQueryRequest" /> class.
        /// </summary>
        /// <param name="intervalStart">
        /// Start of the date range, bound to {{window_start}} in the dashboard saved query. Omit for all time.
        /// </param>
        /// <param name="intervalEnd">
        /// End of the date range, bound to {{window_end}} in the dashboard saved query. Omit for now.
        /// </param>
        /// <param name="input">
        /// For a view widget: the name of the view input whose saved query to run.
        /// </param>
        /// <param name="version">
        /// For a view widget: the version of the widget's view to read the input from. Omit for the version the saved widget pins.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DashboardWidgetQueryRequest(
            global::System.DateTime? intervalStart,
            global::System.DateTime? intervalEnd,
            string? input,
            int? version)
        {
            this.IntervalStart = intervalStart;
            this.IntervalEnd = intervalEnd;
            this.Input = input;
            this.Version = version;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardWidgetQueryRequest" /> class.
        /// </summary>
        public DashboardWidgetQueryRequest()
        {
        }

    }
}