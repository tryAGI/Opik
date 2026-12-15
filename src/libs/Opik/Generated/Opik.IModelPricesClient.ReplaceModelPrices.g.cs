#nullable enable

namespace Opik
{
    public partial interface IModelPricesClient
    {
        /// <summary>
        /// Replace model prices<br/>
        /// Replaces the organization's whole list in one go. With dry_run=true it returns what would change and saves nothing
        /// </summary>
        /// <param name="dryRun">
        /// Default Value: false
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.CustomModelPriceReplaceResult> ReplaceModelPricesAsync(

            global::Opik.CustomModelPriceReplace request,
            bool? dryRun = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace model prices<br/>
        /// Replaces the organization's whole list in one go. With dry_run=true it returns what would change and saves nothing
        /// </summary>
        /// <param name="dryRun">
        /// Default Value: false
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Opik.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.AutoSDKHttpResponse<global::Opik.CustomModelPriceReplaceResult>> ReplaceModelPricesAsResponseAsync(

            global::Opik.CustomModelPriceReplace request,
            bool? dryRun = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace model prices<br/>
        /// Replaces the organization's whole list in one go. With dry_run=true it returns what would change and saves nothing
        /// </summary>
        /// <param name="dryRun">
        /// Default Value: false
        /// </param>
        /// <param name="rows">
        /// The whole list after the change; rows left out are deleted
        /// </param>
        /// <param name="fields">
        /// The whole list of priced fields after the change; absent keeps the saved fields, empty deletes them
        /// </param>
        /// <param name="expectedVersion">
        /// The version the rows were read at; a newer list answers 409 and saves nothing
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Opik.CustomModelPriceReplaceResult> ReplaceModelPricesAsync(
            global::System.Collections.Generic.IList<global::Opik.JsonNode> rows,
            bool? dryRun = default,
            global::System.Collections.Generic.IList<global::Opik.JsonNode>? fields = default,
            long? expectedVersion = default,
            global::Opik.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}