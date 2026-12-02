
#nullable enable

namespace Opik
{
    /// <summary>
    /// Items matching every filter of any one group are added. Filters are those of the traces and threads endpoints
    /// </summary>
    public sealed partial class AutomationFilterPublic
    {
        /// <summary>
        /// A trace field for trace queues, a thread field for thread queues, as accepted by the traces and threads filters
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("field")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Field { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operator")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.AutomationFilterPublicOperatorJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Opik.AutomationFilterPublicOperator Operator { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        public string? Key { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        public string? Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomationFilterPublic" /> class.
        /// </summary>
        /// <param name="field">
        /// A trace field for trace queues, a thread field for thread queues, as accepted by the traces and threads filters
        /// </param>
        /// <param name="operator"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutomationFilterPublic(
            string field,
            global::Opik.AutomationFilterPublicOperator @operator,
            string? key,
            string? value)
        {
            this.Field = field ?? throw new global::System.ArgumentNullException(nameof(field));
            this.Operator = @operator;
            this.Key = key;
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomationFilterPublic" /> class.
        /// </summary>
        public AutomationFilterPublic()
        {
        }

    }
}