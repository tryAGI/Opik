#nullable enable

namespace Opik
{
    public partial interface ITopicsClient
    {
        /// <summary>
        /// Forget a workspace's topic lists<br/>
        /// Resets, as the project reset does, every project of the workspace that has a saved list, topics.storage.deleteBatchSize projects per transaction. A project with a run in flight keeps its list and is listed in the answer. The workspace is opted in to topics at stage build or later.
        /// </summary>
        /// <param name="workspaceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task ResetWorkspaceTopicsAsync(
            string workspaceId,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Forget a workspace's topic lists<br/>
        /// Resets, as the project reset does, every project of the workspace that has a saved list, topics.storage.deleteBatchSize projects per transaction. A project with a run in flight keeps its list and is listed in the answer. The workspace is opted in to topics at stage build or later.
        /// </summary>
        /// <param name="workspaceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.AutoSDKHttpResponse> ResetWorkspaceTopicsAsResponseAsync(
            string workspaceId,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}