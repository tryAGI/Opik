#nullable enable

namespace Opik
{
    public partial interface IInsightsViewsClient
    {
        /// <summary>
        /// Find insights views<br/>
        /// Find insights views in a workspace
        /// </summary>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="size">
        /// Default Value: 10
        /// </param>
        /// <param name="name">
        /// Filter insights views by name (partial match, case insensitive)
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="insightsViewIds">
        /// Filter insights views by a JSON array of ids, at most 100. An empty array returns no insights views; omit it to skip the filter
        /// </param>
        /// <param name="sorting"></param>
        /// <param name="filters"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.DashboardPagePublic> FindInsightsViewsAsync(
            int? page = default,
            int? size = default,
            string? name = default,
            global::System.Guid? projectId = default,
            string? insightsViewIds = default,
            string? sorting = default,
            string? filters = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Find insights views<br/>
        /// Find insights views in a workspace
        /// </summary>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="size">
        /// Default Value: 10
        /// </param>
        /// <param name="name">
        /// Filter insights views by name (partial match, case insensitive)
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="insightsViewIds">
        /// Filter insights views by a JSON array of ids, at most 100. An empty array returns no insights views; omit it to skip the filter
        /// </param>
        /// <param name="sorting"></param>
        /// <param name="filters"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.AutoSDKHttpResponse<global::Opik.DashboardPagePublic>> FindInsightsViewsAsResponseAsync(
            int? page = default,
            int? size = default,
            string? name = default,
            global::System.Guid? projectId = default,
            string? insightsViewIds = default,
            string? sorting = default,
            string? filters = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}