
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
        AliasTargetNeedsProvider,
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
        CustomRatesDisabled,
        /// <summary>
        ///
        /// </summary>
        DuplicateField,
        /// <summary>
        ///
        /// </summary>
        DuplicateRow,
        /// <summary>
        ///
        /// </summary>
        FarFromSaved,
        /// <summary>
        ///
        /// </summary>
        FieldNotForKind,
        /// <summary>
        ///
        /// </summary>
        InvalidFieldKey,
        /// <summary>
        ///
        /// </summary>
        InvalidRatePer,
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
        MissingLabel,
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
        NotAList,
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
        RateFieldInUse,
        /// <summary>
        ///
        /// </summary>
        RateNeverBills,
        /// <summary>
        ///
        /// </summary>
        RateNotPositive,
        /// <summary>
        ///
        /// </summary>
        RatedFieldChanged,
        /// <summary>
        ///
        /// </summary>
        ReservedKey,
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
        TooManyFields,
        /// <summary>
        ///
        /// </summary>
        TooManyRates,
        /// <summary>
        ///
        /// </summary>
        TooManyRows,
        /// <summary>
        ///
        /// </summary>
        UnknownCategory,
        /// <summary>
        ///
        /// </summary>
        UnknownField,
        /// <summary>
        ///
        /// </summary>
        UnknownKind,
        /// <summary>
        ///
        /// </summary>
        UnknownRateField,
        /// <summary>
        ///
        /// </summary>
        UnknownUnit,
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
                ProblemCode.AliasTargetNeedsProvider => "alias_target_needs_provider",
                ProblemCode.AliasTargetUnpriced => "alias_target_unpriced",
                ProblemCode.CachePriceNotPositive => "cache_price_not_positive",
                ProblemCode.ControlCharacters => "control_characters",
                ProblemCode.CustomRatesDisabled => "custom_rates_disabled",
                ProblemCode.DuplicateField => "duplicate_field",
                ProblemCode.DuplicateRow => "duplicate_row",
                ProblemCode.FarFromSaved => "far_from_saved",
                ProblemCode.FieldNotForKind => "field_not_for_kind",
                ProblemCode.InvalidFieldKey => "invalid_field_key",
                ProblemCode.InvalidRatePer => "invalid_rate_per",
                ProblemCode.MissingAliasTarget => "missing_alias_target",
                ProblemCode.MissingKind => "missing_kind",
                ProblemCode.MissingLabel => "missing_label",
                ProblemCode.MissingModel => "missing_model",
                ProblemCode.NameNormalized => "name_normalized",
                ProblemCode.NameTooLong => "name_too_long",
                ProblemCode.NegativePrice => "negative_price",
                ProblemCode.NoBase => "no_base",
                ProblemCode.NoPrice => "no_price",
                ProblemCode.NotAList => "not_a_list",
                ProblemCode.NotANumber => "not_a_number",
                ProblemCode.NotAString => "not_a_string",
                ProblemCode.NotAnObject => "not_an_object",
                ProblemCode.NoteTooLong => "note_too_long",
                ProblemCode.PriceOutOfRange => "price_out_of_range",
                ProblemCode.PriceTooHigh => "price_too_high",
                ProblemCode.PricedPerUnit => "priced_per_unit",
                ProblemCode.ProviderUnpriced => "provider_unpriced",
                ProblemCode.RateFieldInUse => "rate_field_in_use",
                ProblemCode.RateNeverBills => "rate_never_bills",
                ProblemCode.RateNotPositive => "rate_not_positive",
                ProblemCode.RatedFieldChanged => "rated_field_changed",
                ProblemCode.ReservedKey => "reserved_key",
                ProblemCode.ShadowsBuiltin => "shadows_builtin",
                ProblemCode.TooManyDecimals => "too_many_decimals",
                ProblemCode.TooManyFields => "too_many_fields",
                ProblemCode.TooManyRates => "too_many_rates",
                ProblemCode.TooManyRows => "too_many_rows",
                ProblemCode.UnknownCategory => "unknown_category",
                ProblemCode.UnknownField => "unknown_field",
                ProblemCode.UnknownKind => "unknown_kind",
                ProblemCode.UnknownRateField => "unknown_rate_field",
                ProblemCode.UnknownUnit => "unknown_unit",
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
                "alias_target_needs_provider" => ProblemCode.AliasTargetNeedsProvider,
                "alias_target_unpriced" => ProblemCode.AliasTargetUnpriced,
                "cache_price_not_positive" => ProblemCode.CachePriceNotPositive,
                "control_characters" => ProblemCode.ControlCharacters,
                "custom_rates_disabled" => ProblemCode.CustomRatesDisabled,
                "duplicate_field" => ProblemCode.DuplicateField,
                "duplicate_row" => ProblemCode.DuplicateRow,
                "far_from_saved" => ProblemCode.FarFromSaved,
                "field_not_for_kind" => ProblemCode.FieldNotForKind,
                "invalid_field_key" => ProblemCode.InvalidFieldKey,
                "invalid_rate_per" => ProblemCode.InvalidRatePer,
                "missing_alias_target" => ProblemCode.MissingAliasTarget,
                "missing_kind" => ProblemCode.MissingKind,
                "missing_label" => ProblemCode.MissingLabel,
                "missing_model" => ProblemCode.MissingModel,
                "name_normalized" => ProblemCode.NameNormalized,
                "name_too_long" => ProblemCode.NameTooLong,
                "negative_price" => ProblemCode.NegativePrice,
                "no_base" => ProblemCode.NoBase,
                "no_price" => ProblemCode.NoPrice,
                "not_a_list" => ProblemCode.NotAList,
                "not_a_number" => ProblemCode.NotANumber,
                "not_a_string" => ProblemCode.NotAString,
                "not_an_object" => ProblemCode.NotAnObject,
                "note_too_long" => ProblemCode.NoteTooLong,
                "price_out_of_range" => ProblemCode.PriceOutOfRange,
                "price_too_high" => ProblemCode.PriceTooHigh,
                "priced_per_unit" => ProblemCode.PricedPerUnit,
                "provider_unpriced" => ProblemCode.ProviderUnpriced,
                "rate_field_in_use" => ProblemCode.RateFieldInUse,
                "rate_never_bills" => ProblemCode.RateNeverBills,
                "rate_not_positive" => ProblemCode.RateNotPositive,
                "rated_field_changed" => ProblemCode.RatedFieldChanged,
                "reserved_key" => ProblemCode.ReservedKey,
                "shadows_builtin" => ProblemCode.ShadowsBuiltin,
                "too_many_decimals" => ProblemCode.TooManyDecimals,
                "too_many_fields" => ProblemCode.TooManyFields,
                "too_many_rates" => ProblemCode.TooManyRates,
                "too_many_rows" => ProblemCode.TooManyRows,
                "unknown_category" => ProblemCode.UnknownCategory,
                "unknown_field" => ProblemCode.UnknownField,
                "unknown_kind" => ProblemCode.UnknownKind,
                "unknown_rate_field" => ProblemCode.UnknownRateField,
                "unknown_unit" => ProblemCode.UnknownUnit,
                _ => null,
            };
        }
    }
}