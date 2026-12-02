
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum AutomationFilterPublicOperator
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
    public static class AutomationFilterPublicOperatorExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutomationFilterPublicOperator value)
        {
            return value switch
            {
                AutomationFilterPublicOperator.Neq => "!=",
                AutomationFilterPublicOperator.Lt => "<",
                AutomationFilterPublicOperator.Lte => "<=",
                AutomationFilterPublicOperator.Eq => "=",
                AutomationFilterPublicOperator.Gt => ">",
                AutomationFilterPublicOperator.Gte => ">=",
                AutomationFilterPublicOperator.Contains => "contains",
                AutomationFilterPublicOperator.EndsWith => "ends_with",
                AutomationFilterPublicOperator.In => "in",
                AutomationFilterPublicOperator.IsEmpty => "is_empty",
                AutomationFilterPublicOperator.IsNotEmpty => "is_not_empty",
                AutomationFilterPublicOperator.NotContains => "not_contains",
                AutomationFilterPublicOperator.NotIn => "not_in",
                AutomationFilterPublicOperator.StartsWith => "starts_with",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutomationFilterPublicOperator? ToEnum(string value)
        {
            return value switch
            {
                "!=" => AutomationFilterPublicOperator.Neq,
                "<" => AutomationFilterPublicOperator.Lt,
                "<=" => AutomationFilterPublicOperator.Lte,
                "=" => AutomationFilterPublicOperator.Eq,
                ">" => AutomationFilterPublicOperator.Gt,
                ">=" => AutomationFilterPublicOperator.Gte,
                "contains" => AutomationFilterPublicOperator.Contains,
                "ends_with" => AutomationFilterPublicOperator.EndsWith,
                "in" => AutomationFilterPublicOperator.In,
                "is_empty" => AutomationFilterPublicOperator.IsEmpty,
                "is_not_empty" => AutomationFilterPublicOperator.IsNotEmpty,
                "not_contains" => AutomationFilterPublicOperator.NotContains,
                "not_in" => AutomationFilterPublicOperator.NotIn,
                "starts_with" => AutomationFilterPublicOperator.StartsWith,
                _ => null,
            };
        }
    }
}