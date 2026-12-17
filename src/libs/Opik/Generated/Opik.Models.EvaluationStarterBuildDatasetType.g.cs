
#nullable enable

namespace Opik
{
    /// <summary>
    /// Included only in responses
    /// </summary>
    public enum EvaluationStarterBuildDatasetType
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
    public static class EvaluationStarterBuildDatasetTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationStarterBuildDatasetType value)
        {
            return value switch
            {
                EvaluationStarterBuildDatasetType.Dataset => "dataset",
                EvaluationStarterBuildDatasetType.EvaluationSuite => "evaluation_suite",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationStarterBuildDatasetType? ToEnum(string value)
        {
            return value switch
            {
                "dataset" => EvaluationStarterBuildDatasetType.Dataset,
                "evaluation_suite" => EvaluationStarterBuildDatasetType.EvaluationSuite,
                _ => null,
            };
        }
    }
}