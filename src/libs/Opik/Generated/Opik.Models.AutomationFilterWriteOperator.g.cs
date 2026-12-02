
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum AutomationFilterWriteOperator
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
    public static class AutomationFilterWriteOperatorExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutomationFilterWriteOperator value)
        {
            return value switch
            {
                AutomationFilterWriteOperator.Neq => "!=",
                AutomationFilterWriteOperator.Lt => "<",
                AutomationFilterWriteOperator.Lte => "<=",
                AutomationFilterWriteOperator.Eq => "=",
                AutomationFilterWriteOperator.Gt => ">",
                AutomationFilterWriteOperator.Gte => ">=",
                AutomationFilterWriteOperator.Contains => "contains",
                AutomationFilterWriteOperator.EndsWith => "ends_with",
                AutomationFilterWriteOperator.In => "in",
                AutomationFilterWriteOperator.IsEmpty => "is_empty",
                AutomationFilterWriteOperator.IsNotEmpty => "is_not_empty",
                AutomationFilterWriteOperator.NotContains => "not_contains",
                AutomationFilterWriteOperator.NotIn => "not_in",
                AutomationFilterWriteOperator.StartsWith => "starts_with",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutomationFilterWriteOperator? ToEnum(string value)
        {
            return value switch
            {
                "!=" => AutomationFilterWriteOperator.Neq,
                "<" => AutomationFilterWriteOperator.Lt,
                "<=" => AutomationFilterWriteOperator.Lte,
                "=" => AutomationFilterWriteOperator.Eq,
                ">" => AutomationFilterWriteOperator.Gt,
                ">=" => AutomationFilterWriteOperator.Gte,
                "contains" => AutomationFilterWriteOperator.Contains,
                "ends_with" => AutomationFilterWriteOperator.EndsWith,
                "in" => AutomationFilterWriteOperator.In,
                "is_empty" => AutomationFilterWriteOperator.IsEmpty,
                "is_not_empty" => AutomationFilterWriteOperator.IsNotEmpty,
                "not_contains" => AutomationFilterWriteOperator.NotContains,
                "not_in" => AutomationFilterWriteOperator.NotIn,
                "starts_with" => AutomationFilterWriteOperator.StartsWith,
                _ => null,
            };
        }
    }
}