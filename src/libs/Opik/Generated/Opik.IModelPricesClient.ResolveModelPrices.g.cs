#nullable enable

namespace Opik
{
    public partial interface IModelPricesClient
    {
        /// <summary>
        /// Resolve model prices<br/>
        /// resolve for up to 100 spans, priced with one load of the prices, in the order sent
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.CustomModelPriceResolutions> ResolveModelPricesAsync(

            global::Opik.CustomModelPriceResolveBatch request,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Resolve model prices<br/>
        /// resolve for up to 100 spans, priced with one load of the prices, in the order sent
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.AutoSDKHttpResponse<global::Opik.CustomModelPriceResolutions>> ResolveModelPricesAsResponseAsync(

            global::Opik.CustomModelPriceResolveBatch request,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Resolve model prices<br/>
        /// resolve for up to 100 spans, priced with one load of the prices, in the order sent
        /// </summary>
        /// <param name="items">
        /// Up to 100 spans, priced with one load of the prices
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.CustomModelPriceResolutions> ResolveModelPricesAsync(
            global::System.Collections.Generic.IList<global::Opik.CustomModelPriceResolveRequest> items,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}