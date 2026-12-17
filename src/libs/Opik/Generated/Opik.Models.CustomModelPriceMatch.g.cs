
#nullable enable

namespace Opik
{
    /// <summary>
    /// Absent when no row prices the model
    /// </summary>
    public sealed partial class CustomModelPriceMatch
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string? Provider { get; set; }

        /// <summary>
        /// Which spelling of the name matched, such as exact or date_stripped
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name_form")]
        public string? NameForm { get; set; }

        /// <summary>
        /// One of the organization's price rows, in the shape the replace endpoint accepts back
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("row")]
        public global::Opik.CustomModelPriceRow? Row { get; set; }

        /// <summary>
        /// One of the organization's price rows, in the shape the replace endpoint accepts back
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("target_row")]
        public global::Opik.CustomModelPriceRow? TargetRow { get; set; }

        /// <summary>
        /// How the Cost center lists the row the name matched: override, custom or alias; absent for a built-in price
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Opik.JsonConverters.CustomModelPriceMatchTypeJsonConverter))]
        public global::Opik.CustomModelPriceMatchType? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceMatch" /> class.
        /// </summary>
        /// <param name="provider"></param>
        /// <param name="nameForm">
        /// Which spelling of the name matched, such as exact or date_stripped
        /// </param>
        /// <param name="row">
        /// One of the organization's price rows, in the shape the replace endpoint accepts back
        /// </param>
        /// <param name="targetRow">
        /// One of the organization's price rows, in the shape the replace endpoint accepts back
        /// </param>
        /// <param name="type">
        /// How the Cost center lists the row the name matched: override, custom or alias; absent for a built-in price
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelPriceMatch(
            string? provider,
            string? nameForm,
            global::Opik.CustomModelPriceRow? row,
            global::Opik.CustomModelPriceRow? targetRow,
            global::Opik.CustomModelPriceMatchType? type)
        {
            this.Provider = provider;
            this.NameForm = nameForm;
            this.Row = row;
            this.TargetRow = targetRow;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelPriceMatch" /> class.
        /// </summary>
        public CustomModelPriceMatch()
        {
        }

    }
}