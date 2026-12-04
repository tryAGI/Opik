
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum ProblemCode
    {
        /// <summary>
        ///
        /// </summary>
        AliasTargetIsAlias,
        /// <summary>
        ///
        /// </summary>
        AliasTargetIsItself,
        /// <summary>
        ///
        /// </summary>
        AliasTargetUnpriced,
        /// <summary>
        ///
        /// </summary>
        CachePriceNotPositive,
        /// <summary>
        ///
        /// </summary>
        ControlCharacters,
        /// <summary>
        ///
        /// </summary>
        DuplicateRow,
        /// <summary>
        ///
        /// </summary>
        FieldNotForKind,
        /// <summary>
        ///
        /// </summary>
        MissingAliasTarget,
        /// <summary>
        ///
        /// </summary>
        MissingKind,
        /// <summary>
        ///
        /// </summary>
        MissingModel,
        /// <summary>
        ///
        /// </summary>
        NameNormalized,
        /// <summary>
        ///
        /// </summary>
        NameTooLong,
        /// <summary>
        ///
        /// </summary>
        NegativePrice,
        /// <summary>
        ///
        /// </summary>
        NoBase,
        /// <summary>
        ///
        /// </summary>
        NoPrice,
        /// <summary>
        ///
        /// </summary>
        NotANumber,
        /// <summary>
        ///
        /// </summary>
        NotAString,
        /// <summary>
        ///
        /// </summary>
        NotAnObject,
        /// <summary>
        ///
        /// </summary>
        NoteTooLong,
        /// <summary>
        ///
        /// </summary>
        PriceOutOfRange,
        /// <summary>
        ///
        /// </summary>
        PriceTooHigh,
        /// <summary>
        ///
        /// </summary>
        PricedPerUnit,
        /// <summary>
        ///
        /// </summary>
        ProviderUnpriced,
        /// <summary>
        ///
        /// </summary>
        ShadowsBuiltin,
        /// <summary>
        ///
        /// </summary>
        TooManyDecimals,
        /// <summary>
        ///
        /// </summary>
        TooManyRows,
        /// <summary>
        ///
        /// </summary>
        UnknownField,
        /// <summary>
        ///
        /// </summary>
        UnknownKind,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProblemCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProblemCode value)
        {
            return value switch
            {
                ProblemCode.AliasTargetIsAlias => "alias_target_is_alias",
                ProblemCode.AliasTargetIsItself => "alias_target_is_itself",
                ProblemCode.AliasTargetUnpriced => "alias_target_unpriced",
                ProblemCode.CachePriceNotPositive => "cache_price_not_positive",
                ProblemCode.ControlCharacters => "control_characters",
                ProblemCode.DuplicateRow => "duplicate_row",
                ProblemCode.FieldNotForKind => "field_not_for_kind",
                ProblemCode.MissingAliasTarget => "missing_alias_target",
                ProblemCode.MissingKind => "missing_kind",
                ProblemCode.MissingModel => "missing_model",
                ProblemCode.NameNormalized => "name_normalized",
                ProblemCode.NameTooLong => "name_too_long",
                ProblemCode.NegativePrice => "negative_price",
                ProblemCode.NoBase => "no_base",
                ProblemCode.NoPrice => "no_price",
                ProblemCode.NotANumber => "not_a_number",
                ProblemCode.NotAString => "not_a_string",
                ProblemCode.NotAnObject => "not_an_object",
                ProblemCode.NoteTooLong => "note_too_long",
                ProblemCode.PriceOutOfRange => "price_out_of_range",
                ProblemCode.PriceTooHigh => "price_too_high",
                ProblemCode.PricedPerUnit => "priced_per_unit",
                ProblemCode.ProviderUnpriced => "provider_unpriced",
                ProblemCode.ShadowsBuiltin => "shadows_builtin",
                ProblemCode.TooManyDecimals => "too_many_decimals",
                ProblemCode.TooManyRows => "too_many_rows",
                ProblemCode.UnknownField => "unknown_field",
                ProblemCode.UnknownKind => "unknown_kind",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProblemCode? ToEnum(string value)
        {
            return value switch
            {
                "alias_target_is_alias" => ProblemCode.AliasTargetIsAlias,
                "alias_target_is_itself" => ProblemCode.AliasTargetIsItself,
                "alias_target_unpriced" => ProblemCode.AliasTargetUnpriced,
                "cache_price_not_positive" => ProblemCode.CachePriceNotPositive,
                "control_characters" => ProblemCode.ControlCharacters,
                "duplicate_row" => ProblemCode.DuplicateRow,
                "field_not_for_kind" => ProblemCode.FieldNotForKind,
                "missing_alias_target" => ProblemCode.MissingAliasTarget,
                "missing_kind" => ProblemCode.MissingKind,
                "missing_model" => ProblemCode.MissingModel,
                "name_normalized" => ProblemCode.NameNormalized,
                "name_too_long" => ProblemCode.NameTooLong,
                "negative_price" => ProblemCode.NegativePrice,
                "no_base" => ProblemCode.NoBase,
                "no_price" => ProblemCode.NoPrice,
                "not_a_number" => ProblemCode.NotANumber,
                "not_a_string" => ProblemCode.NotAString,
                "not_an_object" => ProblemCode.NotAnObject,
                "note_too_long" => ProblemCode.NoteTooLong,
                "price_out_of_range" => ProblemCode.PriceOutOfRange,
                "price_too_high" => ProblemCode.PriceTooHigh,
                "priced_per_unit" => ProblemCode.PricedPerUnit,
                "provider_unpriced" => ProblemCode.ProviderUnpriced,
                "shadows_builtin" => ProblemCode.ShadowsBuiltin,
                "too_many_decimals" => ProblemCode.TooManyDecimals,
                "too_many_rows" => ProblemCode.TooManyRows,
                "unknown_field" => ProblemCode.UnknownField,
                "unknown_kind" => ProblemCode.UnknownKind,
                _ => null,
            };
        }
    }
}