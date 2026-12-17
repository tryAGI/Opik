
#nullable enable

namespace Opik
{
    /// <summary>
    /// ready, too_few, too_broad or failed
    /// </summary>
    public enum EvaluationStarterBuildReportStatus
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
    public static class EvaluationStarterBuildReportStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationStarterBuildReportStatus value)
        {
            return value switch
            {
                EvaluationStarterBuildReportStatus.Accepted => "accepted",
                EvaluationStarterBuildReportStatus.Building => "building",
                EvaluationStarterBuildReportStatus.Failed => "failed",
                EvaluationStarterBuildReportStatus.Ready => "ready",
                EvaluationStarterBuildReportStatus.TooBroad => "too_broad",
                EvaluationStarterBuildReportStatus.TooFew => "too_few",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationStarterBuildReportStatus? ToEnum(string value)
        {
            return value switch
            {
                "accepted" => EvaluationStarterBuildReportStatus.Accepted,
                "building" => EvaluationStarterBuildReportStatus.Building,
                "failed" => EvaluationStarterBuildReportStatus.Failed,
                "ready" => EvaluationStarterBuildReportStatus.Ready,
                "too_broad" => EvaluationStarterBuildReportStatus.TooBroad,
                "too_few" => EvaluationStarterBuildReportStatus.TooFew,
                _ => null,
            };
        }
    }
}