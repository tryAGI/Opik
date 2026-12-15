#nullable enable

namespace Opik
{
    public partial interface IDashboardSavedQueriesClient
    {
        /// <summary>
        /// Save a chart query<br/>
        /// Saves the SQL of a chart so an ollie_chart dashboard widget or a view input can reference it by id and run it over the dashboard's date range, through the {{window_start}} and {{window_end}} placeholders. The SQL is checked as a widget run would check it, and rejected with 400 if a run would reject it. Returns 501 when Custom Charts or its public endpoints are not enabled.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.DashboardSavedQuery> SaveDashboardQueryAsync(

            global::Opik.DashboardSavedQuery request,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Save a chart query<br/>
        /// Saves the SQL of a chart so an ollie_chart dashboard widget or a view input can reference it by id and run it over the dashboard's date range, through the {{window_start}} and {{window_end}} placeholders. The SQL is checked as a widget run would check it, and rejected with 400 if a run would reject it. Returns 501 when Custom Charts or its public endpoints are not enabled.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.AutoSDKHttpResponse<global::Opik.DashboardSavedQuery>> SaveDashboardQueryAsResponseAsync(

            global::Opik.DashboardSavedQuery request,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Save a chart query<br/>
        /// Saves the SQL of a chart so an ollie_chart dashboard widget or a view input can reference it by id and run it over the dashboard's date range, through the {{window_start}} and {{window_end}} placeholders. The SQL is checked as a widget run would check it, and rejected with 400 if a run would reject it. Returns 501 when Custom Charts or its public endpoints are not enabled.
        /// </summary>
        /// <param name="projectId">
        /// Project the query is bounded to. Omit for every project in the workspace.
        /// </param>
        /// <param name="sql"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.DashboardSavedQuery> SaveDashboardQueryAsync(
            string sql,
            global::System.Guid? projectId = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}