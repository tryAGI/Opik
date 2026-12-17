
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum EvaluationStarterBuildStatus
    {
        /// <summary>
        ///
        /// </summary>
        Accepted,
        /// <summary>
        ///
        /// </summary>
        Building,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Ready,
        /// <summary>
        ///
        /// </summary>
        TooBroad,
        /// <summary>
        ///
        /// </summary>
        TooFew,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EvaluationStarterBuildStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationStarterBuildStatus value)
        {
            return value switch
            {
                EvaluationStarterBuildStatus.Accepted => "accepted",
                EvaluationStarterBuildStatus.Building => "building",
                EvaluationStarterBuildStatus.Failed => "failed",
                EvaluationStarterBuildStatus.Ready => "ready",
                EvaluationStarterBuildStatus.TooBroad => "too_broad",
                EvaluationStarterBuildStatus.TooFew => "too_few",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationStarterBuildStatus? ToEnum(string value)
        {
            return value switch
            {
                "accepted" => EvaluationStarterBuildStatus.Accepted,
                "building" => EvaluationStarterBuildStatus.Building,
                "failed" => EvaluationStarterBuildStatus.Failed,
                "ready" => EvaluationStarterBuildStatus.Ready,
                "too_broad" => EvaluationStarterBuildStatus.TooBroad,
                "too_few" => EvaluationStarterBuildStatus.TooFew,
                _ => null,
            };
        }
    }
}