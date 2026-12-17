
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum EvaluationStarterCheckKind
    {
        /// <summary>
        ///
        /// </summary>
        Assertion,
        /// <summary>
        ///
        /// </summary>
        Metric,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EvaluationStarterCheckKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationStarterCheckKind value)
        {
            return value switch
            {
                EvaluationStarterCheckKind.Assertion => "assertion",
                EvaluationStarterCheckKind.Metric => "metric",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationStarterCheckKind? ToEnum(string value)
        {
            return value switch
            {
                "assertion" => EvaluationStarterCheckKind.Assertion,
                "metric" => EvaluationStarterCheckKind.Metric,
                _ => null,
            };
        }
    }
}