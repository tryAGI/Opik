#nullable enable

namespace Opik
{
    public partial interface IGuardrailModelsClient
    {
        /// <summary>
        /// Download guardrail model training run dataset<br/>
        /// The labelled rows the run trained on, as stored for the trainer: JSON Lines in UTF-8, one {"text", "label"} object per line, sent as an attachment. An attempt after the first serves the file of the attempt it trains on. The file stays until the model is deleted
        /// </summary>
        /// <param name="id"></param>
        /// <param name="runId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Collections.Generic.IAsyncEnumerable<byte[]> DownloadGuardrailTrainingRunDatasetAsync(
            global::System.Guid id,
            global::System.Guid runId,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}