#nullable enable

namespace Opik
{
    public partial interface IEvaluationStarterBuildReportsClient
    {
        /// <summary>
        /// Report the result of an evaluation starter build<br/>
        /// Called by the build when it finishes: its outcome and, when ready, the proposed cases and checks. Accepted once.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.EvaluationStarterBuild> ReportEvaluationStarterBuildAsync(
            global::System.Guid id,

            global::Opik.EvaluationStarterBuildReport request,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Report the result of an evaluation starter build<br/>
        /// Called by the build when it finishes: its outcome and, when ready, the proposed cases and checks. Accepted once.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.AutoSDKHttpResponse<global::Opik.EvaluationStarterBuild>> ReportEvaluationStarterBuildAsResponseAsync(
            global::System.Guid id,

            global::Opik.EvaluationStarterBuildReport request,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Report the result of an evaluation starter build<br/>
        /// Called by the build when it finishes: its outcome and, when ready, the proposed cases and checks. Accepted once.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status">
        /// ready, too_few, too_broad or failed
        /// </param>
        /// <param name="starterId">
        /// The starter the goal was mapped to. Required when the build was started with a goal and is ready
        /// </param>
        /// <param name="cases"></param>
        /// <param name="checks"></param>
        /// <param name="failureReason">
        /// Why the build did not produce a proposal
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.EvaluationStarterBuild> ReportEvaluationStarterBuildAsync(
            global::System.Guid id,
            global::Opik.EvaluationStarterBuildReportStatus status,
            global::Opik.EvaluationStarterBuildReportStarterId? starterId = default,
            global::System.Collections.Generic.IList<global::Opik.EvaluationStarterCase>? cases = default,
            global::System.Collections.Generic.IList<global::Opik.EvaluationStarterCheck>? checks = default,
            string? failureReason = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}