#nullable enable

namespace Opik
{
    public partial interface IInsightsViewsClient
    {
        /// <summary>
        /// Find pinned insights views<br/>
        /// Find the requested insights views of a project and the project's default insights views. Not read-only: the first call for a project creates its default insights views, once per project, also for a user who may only view dashboards. A default that was deleted is not created again
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="insightsViewIds">
        /// JSON array of insights view ids, at most 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.PinnedInsightsViews> FindPinnedInsightsViewsAsync(
            global::System.Guid projectId,
            string? insightsViewIds = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Find pinned insights views<br/>
        /// Find the requested insights views of a project and the project's default insights views. Not read-only: the first call for a project creates its default insights views, once per project, also for a user who may only view dashboards. A default that was deleted is not created again
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="insightsViewIds">
        /// JSON array of insights view ids, at most 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.AutoSDKHttpResponse<global::Opik.PinnedInsightsViews>> FindPinnedInsightsViewsAsResponseAsync(
            global::System.Guid projectId,
            string? insightsViewIds = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}