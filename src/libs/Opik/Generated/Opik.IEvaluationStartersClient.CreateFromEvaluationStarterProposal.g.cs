#nullable enable

namespace Opik
{
    public partial interface IEvaluationStartersClient
    {
        /// <summary>
        /// Create a dataset or test suite from a starter proposal<br/>
        /// Creates the dataset or test suite of a starter with the proposed cases and checks. The type follows the starter. Assertion checks are stored on a test suite; metric checks are for the client to run.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Optional idempotency key. When omitted, the SDK generates one for this request.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.EvaluationStarterBuild> CreateFromEvaluationStarterProposalAsync(

            global::Opik.EvaluationStarterProposal request,
            string? idempotencyKey = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a dataset or test suite from a starter proposal<br/>
        /// Creates the dataset or test suite of a starter with the proposed cases and checks. The type follows the starter. Assertion checks are stored on a test suite; metric checks are for the client to run.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Optional idempotency key. When omitted, the SDK generates one for this request.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.AutoSDKHttpResponse<global::Opik.EvaluationStarterBuild>> CreateFromEvaluationStarterProposalAsResponseAsync(

            global::Opik.EvaluationStarterProposal request,
            string? idempotencyKey = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a dataset or test suite from a starter proposal<br/>
        /// Creates the dataset or test suite of a starter with the proposed cases and checks. The type follows the starter. Assertion checks are stored on a test suite; metric checks are for the client to run.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Optional idempotency key. When omitted, the SDK generates one for this request.
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="name">
        /// Name of the dataset or test suite to create
        /// </param>
        /// <param name="description"></param>
        /// <param name="flow">
        /// How the cases were made. May be left out: it is 'code' without a build, and the build's own with one
        /// </param>
        /// <param name="buildId">
        /// The build whose proposal this is. Required unless flow is code
        /// </param>
        /// <param name="starterId"></param>
        /// <param name="harness">
        /// The client that ran the flow, e.g. claude_code
        /// </param>
        /// <param name="cases"></param>
        /// <param name="checks"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.EvaluationStarterBuild> CreateFromEvaluationStarterProposalAsync(
            global::System.Guid projectId,
            string name,
            global::Opik.EvaluationStarterProposalStarterId starterId,
            string harness,
            global::System.Collections.Generic.IList<global::Opik.EvaluationStarterCase> cases,
            global::System.Collections.Generic.IList<global::Opik.EvaluationStarterCheck> checks,
            string? idempotencyKey = default,
            string? description = default,
            global::Opik.EvaluationStarterProposalFlow? flow = default,
            global::System.Guid? buildId = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}