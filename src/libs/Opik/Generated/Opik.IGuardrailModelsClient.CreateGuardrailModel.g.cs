#nullable enable

namespace Opik
{
    public partial interface IGuardrailModelsClient
    {
        /// <summary>
        /// Create guardrail model<br/>
        /// Create a guardrail model from its config and start its first training run from a labelled JSONL file; a rule can use the model once a training run completes
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task CreateGuardrailModelAsync(

            global::Opik.CreateGuardrailModelRequest request,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create guardrail model<br/>
        /// Create a guardrail model from its config and start its first training run from a labelled JSONL file; a rule can use the model once a training run completes
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.AutoSDKHttpResponse> CreateGuardrailModelAsResponseAsync(

            global::Opik.CreateGuardrailModelRequest request,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create guardrail model<br/>
        /// Create a guardrail model from its config and start its first training run from a labelled JSONL file; a rule can use the model once a training run completes
        /// </summary>
        /// <param name="name"></param>
        /// <param name="description">
        /// A note for people on what the model is for; the classifier never sees it
        /// </param>
        /// <param name="config">
        /// A new config, replacing the current one whole; it applies from the next check, with no retrain
        /// </param>
        /// <param name="file">
        /// JSON Lines in UTF-8, one {"text": "...", "label": "yes" | "no"} object per line, yes meaning the text violates. The deployment sets the limits; by default 20 to 5,000 rows, at least 5 per label, up to 12,000 characters each, 10 MB
        /// </param>
        /// <param name="filename">
        /// JSON Lines in UTF-8, one {"text": "...", "label": "yes" | "no"} object per line, yes meaning the text violates. The deployment sets the limits; by default 20 to 5,000 rows, at least 5 per label, up to 12,000 characters each, 10 MB
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task CreateGuardrailModelAsync(
            string name,
            global::Opik.GuardrailModelConfig config,
            byte[] file,
            string filename,
            string? description = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create guardrail model<br/>
        /// Create a guardrail model from its config and start its first training run from a labelled JSONL file; a rule can use the model once a training run completes
        /// </summary>
        /// <param name="name"></param>
        /// <param name="description">
        /// A note for people on what the model is for; the classifier never sees it
        /// </param>
        /// <param name="config">
        /// A new config, replacing the current one whole; it applies from the next check, with no retrain
        /// </param>
        /// <param name="file">
        /// JSON Lines in UTF-8, one {"text": "...", "label": "yes" | "no"} object per line, yes meaning the text violates. The deployment sets the limits; by default 20 to 5,000 rows, at least 5 per label, up to 12,000 characters each, 10 MB
        /// </param>
        /// <param name="filename">
        /// JSON Lines in UTF-8, one {"text": "...", "label": "yes" | "no"} object per line, yes meaning the text violates. The deployment sets the limits; by default 20 to 5,000 rows, at least 5 per label, up to 12,000 characters each, 10 MB
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task CreateGuardrailModelAsync(
            string name,
            global::Opik.GuardrailModelConfig config,
            global::System.IO.Stream file,
            string filename,
            string? description = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create guardrail model<br/>
        /// Create a guardrail model from its config and start its first training run from a labelled JSONL file; a rule can use the model once a training run completes
        /// </summary>
        /// <param name="name"></param>
        /// <param name="description">
        /// A note for people on what the model is for; the classifier never sees it
        /// </param>
        /// <param name="config">
        /// A new config, replacing the current one whole; it applies from the next check, with no retrain
        /// </param>
        /// <param name="file">
        /// JSON Lines in UTF-8, one {"text": "...", "label": "yes" | "no"} object per line, yes meaning the text violates. The deployment sets the limits; by default 20 to 5,000 rows, at least 5 per label, up to 12,000 characters each, 10 MB
        /// </param>
        /// <param name="filename">
        /// JSON Lines in UTF-8, one {"text": "...", "label": "yes" | "no"} object per line, yes meaning the text violates. The deployment sets the limits; by default 20 to 5,000 rows, at least 5 per label, up to 12,000 characters each, 10 MB
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.AutoSDKHttpResponse> CreateGuardrailModelAsResponseAsync(
            string name,
            global::Opik.GuardrailModelConfig config,
            global::System.IO.Stream file,
            string filename,
            string? description = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create guardrail model<br/>
        /// Create a guardrail model from its config and start its first training run from a labelled JSONL file; a rule can use the model once a training run completes
        /// </summary>
        /// <param name="name"></param>
        /// <param name="description">
        /// A note for people on what the model is for; the classifier never sees it
        /// </param>
        /// <param name="config">
        /// A new config, replacing the current one whole; it applies from the next check, with no retrain
        /// </param>
        /// <param name="file">
        /// The memory to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// JSON Lines in UTF-8, one {"text": "...", "label": "yes" | "no"} object per line, yes meaning the text violates. The deployment sets the limits; by default 20 to 5,000 rows, at least 5 per label, up to 12,000 characters each, 10 MB
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task CreateGuardrailModelAsync(
            string name,
            global::Opik.GuardrailModelConfig config,
            global::System.ReadOnlyMemory<byte> file,
            string filename,
            string? description = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create guardrail model<br/>
        /// Create a guardrail model from its config and start its first training run from a labelled JSONL file; a rule can use the model once a training run completes
        /// </summary>
        /// <param name="name"></param>
        /// <param name="description">
        /// A note for people on what the model is for; the classifier never sees it
        /// </param>
        /// <param name="config">
        /// A new config, replacing the current one whole; it applies from the next check, with no retrain
        /// </param>
        /// <param name="file">
        /// The sequence to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// JSON Lines in UTF-8, one {"text": "...", "label": "yes" | "no"} object per line, yes meaning the text violates. The deployment sets the limits; by default 20 to 5,000 rows, at least 5 per label, up to 12,000 characters each, 10 MB
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task CreateGuardrailModelAsync(
            string name,
            global::Opik.GuardrailModelConfig config,
            global::System.Buffers.ReadOnlySequence<byte> file,
            string filename,
            string? description = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}