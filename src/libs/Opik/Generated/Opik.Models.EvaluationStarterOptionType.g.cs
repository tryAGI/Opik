
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum EvaluationStarterOptionType
    {
        /// <summary>
        ///
        /// </summary>
        Dataset,
        /// <summary>
        ///
        /// </summary>
        EvaluationSuite,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EvaluationStarterOptionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationStarterOptionType value)
        {
            return value switch
            {
                EvaluationStarterOptionType.Dataset => "dataset",
                EvaluationStarterOptionType.EvaluationSuite => "evaluation_suite",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationStarterOptionType? ToEnum(string value)
        {
            return value switch
            {
                "dataset" => EvaluationStarterOptionType.Dataset,
                "evaluation_suite" => EvaluationStarterOptionType.EvaluationSuite,
                _ => null,
            };
        }
    }
}