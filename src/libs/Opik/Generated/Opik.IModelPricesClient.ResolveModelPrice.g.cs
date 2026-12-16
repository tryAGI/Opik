#nullable enable

namespace Opik
{
    public partial interface IModelPricesClient
    {
        /// <summary>
        /// Resolve a model price<br/>
        /// Which price applies to a model in this workspace, and what a span with the given usage would cost
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.CustomModelPriceResolution> ResolveModelPriceAsync(

            global::Opik.CustomModelPriceResolveRequest request,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Resolve a model price<br/>
        /// Which price applies to a model in this workspace, and what a span with the given usage would cost
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.AutoSDKHttpResponse<global::Opik.CustomModelPriceResolution>> ResolveModelPriceAsResponseAsync(

            global::Opik.CustomModelPriceResolveRequest request,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Resolve a model price<br/>
        /// Which price applies to a model in this workspace, and what a span with the given usage would cost
        /// </summary>
        /// <param name="model"></param>
        /// <param name="provider"></param>
        /// <param name="usage">
        /// A span's usage, with the keys an SDK sends; empty prices nothing
        /// </param>
        /// <param name="listVersion">
        /// Prices with the organization's rows as they were at this list version, as a span stamped with it was; 0 for built-in prices only. Absent prices with the current list
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.CustomModelPriceResolution> ResolveModelPriceAsync(
            string model,
            string? provider = default,
            global::System.Collections.Generic.Dictionary<string, int>? usage = default,
            long? listVersion = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}