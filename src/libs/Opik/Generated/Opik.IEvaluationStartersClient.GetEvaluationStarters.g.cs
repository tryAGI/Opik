#nullable enable

namespace Opik
{
    public partial interface IEvaluationStartersClient
    {
        /// <summary>
        /// Get evaluation starters of a project<br/>
        /// Returns the starter list for a project, which starters it already has a dataset or test suite for, and whether it has enough traces to build from.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.EvaluationStarterOffer> GetEvaluationStartersAsync(
            global::System.Guid projectId,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get evaluation starters of a project<br/>
        /// Returns the starter list for a project, which starters it already has a dataset or test suite for, and whether it has enough traces to build from.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.AutoSDKHttpResponse<global::Opik.EvaluationStarterOffer>> GetEvaluationStartersAsResponseAsync(
            global::System.Guid projectId,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}