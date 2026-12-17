#nullable enable

namespace Opik
{
    public partial interface IEvaluationStartersClient
    {
        /// <summary>
        /// Start an evaluation starter build<br/>
        /// Asks Ollie to pick traces and draft checks for a starter, or for a goal in the user's words. Returns at once; read the build until it leaves 'building'.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.EvaluationStarterBuild> StartEvaluationStarterBuildAsync(

            global::Opik.EvaluationStarterBuildRequest request,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Start an evaluation starter build<br/>
        /// Asks Ollie to pick traces and draft checks for a starter, or for a goal in the user's words. Returns at once; read the build until it leaves 'building'.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.AutoSDKHttpResponse<global::Opik.EvaluationStarterBuild>> StartEvaluationStarterBuildAsResponseAsync(

            global::Opik.EvaluationStarterBuildRequest request,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Start an evaluation starter build<br/>
        /// Asks Ollie to pick traces and draft checks for a starter, or for a goal in the user's words. Returns at once; read the build until it leaves 'building'.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="starterId">
        /// The starter to build. Exactly one of starter_id and goal is set
        /// </param>
        /// <param name="goal">
        /// A goal in the user's words, mapped to the closest starter. Exactly one of starter_id and goal is set
        /// </param>
        /// <param name="harness">
        /// The client that ran the flow, e.g. claude_code
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.EvaluationStarterBuild> StartEvaluationStarterBuildAsync(
            global::System.Guid projectId,
            string harness,
            global::Opik.EvaluationStarterBuildRequestStarterId? starterId = default,
            string? goal = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}