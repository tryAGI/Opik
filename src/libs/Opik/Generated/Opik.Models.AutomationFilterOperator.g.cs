
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum AutomationFilterOperator
    {
        /// <summary>
        ///
        /// </summary>
        Neq,
        /// <summary>
        ///
        /// </summary>
        Lt,
        /// <summary>
        ///
        /// </summary>
        Lte,
        /// <summary>
        ///
        /// </summary>
        Eq,
        /// <summary>
        ///
        /// </summary>
        Gt,
        /// <summary>
        ///
        /// </summary>
        Gte,
        /// <summary>
        ///
        /// </summary>
        Contains,
        /// <summary>
        ///
        /// </summary>
        EndsWith,
        /// <summary>
        ///
        /// </summary>
        In,
        /// <summary>
        ///
        /// </summary>
        IsEmpty,
        /// <summary>
        ///
        /// </summary>
        IsNotEmpty,
        /// <summary>
        ///
        /// </summary>
        NotContains,
        /// <summary>
        ///
        /// </summary>
        NotIn,
        /// <summary>
        ///
        /// </summary>
        StartsWith,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutomationFilterOperatorExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutomationFilterOperator value)
        {
            return value switch
            {
                AutomationFilterOperator.Neq => "!=",
                AutomationFilterOperator.Lt => "<",
                AutomationFilterOperator.Lte => "<=",
                AutomationFilterOperator.Eq => "=",
                AutomationFilterOperator.Gt => ">",
                AutomationFilterOperator.Gte => ">=",
                AutomationFilterOperator.Contains => "contains",
                AutomationFilterOperator.EndsWith => "ends_with",
                AutomationFilterOperator.In => "in",
                AutomationFilterOperator.IsEmpty => "is_empty",
                AutomationFilterOperator.IsNotEmpty => "is_not_empty",
                AutomationFilterOperator.NotContains => "not_contains",
                AutomationFilterOperator.NotIn => "not_in",
                AutomationFilterOperator.StartsWith => "starts_with",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutomationFilterOperator? ToEnum(string value)
        {
            return value switch
            {
                "!=" => AutomationFilterOperator.Neq,
                "<" => AutomationFilterOperator.Lt,
                "<=" => AutomationFilterOperator.Lte,
                "=" => AutomationFilterOperator.Eq,
                ">" => AutomationFilterOperator.Gt,
                ">=" => AutomationFilterOperator.Gte,
                "contains" => AutomationFilterOperator.Contains,
                "ends_with" => AutomationFilterOperator.EndsWith,
                "in" => AutomationFilterOperator.In,
                "is_empty" => AutomationFilterOperator.IsEmpty,
                "is_not_empty" => AutomationFilterOperator.IsNotEmpty,
                "not_contains" => AutomationFilterOperator.NotContains,
                "not_in" => AutomationFilterOperator.NotIn,
                "starts_with" => AutomationFilterOperator.StartsWith,
                _ => null,
            };
        }
    }
}