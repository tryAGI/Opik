#nullable enable

namespace Opik
{
    public partial interface IInsightsViewsClient
    {
        /// <summary>
        /// Run a saved widget query<br/>
        /// Runs the query saved on an Ollie chart widget of this insights view, or the query of the given input of the view version a view widget pins, over the given date range and returns its rows. The query is read from the saved widget; the request carries no SQL. Returns 501 when Ollie or Custom Charts is not enabled for the workspace.
        /// </summary>
        /// <param name="insightsViewId"></param>
        /// <param name="widgetId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.AnalyticsQueryResponse> RunInsightsViewWidgetQueryAsync(
            global::System.Guid insightsViewId,
            string widgetId,

            global::Opik.DashboardWidgetQueryRequest request,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Run a saved widget query<br/>
        /// Runs the query saved on an Ollie chart widget of this insights view, or the query of the given input of the view version a view widget pins, over the given date range and returns its rows. The query is read from the saved widget; the request carries no SQL. Returns 501 when Ollie or Custom Charts is not enabled for the workspace.
        /// </summary>
        /// <param name="insightsViewId"></param>
        /// <param name="widgetId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.AutoSDKHttpResponse<global::Opik.AnalyticsQueryResponse>> RunInsightsViewWidgetQueryAsResponseAsync(
            global::System.Guid insightsViewId,
            string widgetId,

            global::Opik.DashboardWidgetQueryRequest request,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Run a saved widget query<br/>
        /// Runs the query saved on an Ollie chart widget of this insights view, or the query of the given input of the view version a view widget pins, over the given date range and returns its rows. The query is read from the saved widget; the request carries no SQL. Returns 501 when Ollie or Custom Charts is not enabled for the workspace.
        /// </summary>
        /// <param name="insightsViewId"></param>
        /// <param name="widgetId"></param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.AnalyticsQueryResponse> RunInsightsViewWidgetQueryAsync(
            global::System.Guid insightsViewId,
            string widgetId,
            global::System.DateTime? intervalStart = default,
            global::System.DateTime? intervalEnd = default,
            string? input = default,
            int? version = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}