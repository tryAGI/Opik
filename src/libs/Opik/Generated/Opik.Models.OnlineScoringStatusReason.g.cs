
#nullable enable

namespace Opik
{
    /// <summary>
    /// Included only in responses
    /// </summary>
    public enum OnlineScoringStatusReason
    {
        /// <summary>
        ///
        /// </summary>
        Authentication,
        /// <summary>
        ///
        /// </summary>
        NoScore,
        /// <summary>
        ///
        /// </summary>
        NotConfigured,
        /// <summary>
        ///
        /// </summary>
        NotFound,
        /// <summary>
        ///
        /// </summary>
        Other,
        /// <summary>
        ///
        /// </summary>
        RateLimited,
        /// <summary>
        ///
        /// </summary>
        Refused,
        /// <summary>
        ///
        /// </summary>
        Rejected,
        /// <summary>
        ///
        /// </summary>
        ServerError,
        /// <summary>
        ///
        /// </summary>
        Timeout,
        /// <summary>
        ///
        /// </summary>
        Unreachable,
        /// <summary>
        ///
        /// </summary>
        UnresolvedArguments,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OnlineScoringStatusReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OnlineScoringStatusReason value)
        {
            return value switch
            {
                OnlineScoringStatusReason.Authentication => "authentication",
                OnlineScoringStatusReason.NoScore => "no_score",
                OnlineScoringStatusReason.NotConfigured => "not_configured",
                OnlineScoringStatusReason.NotFound => "not_found",
                OnlineScoringStatusReason.Other => "other",
                OnlineScoringStatusReason.RateLimited => "rate_limited",
                OnlineScoringStatusReason.Refused => "refused",
                OnlineScoringStatusReason.Rejected => "rejected",
                OnlineScoringStatusReason.ServerError => "server_error",
                OnlineScoringStatusReason.Timeout => "timeout",
                OnlineScoringStatusReason.Unreachable => "unreachable",
                OnlineScoringStatusReason.UnresolvedArguments => "unresolved_arguments",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OnlineScoringStatusReason? ToEnum(string value)
        {
            return value switch
            {
                "authentication" => OnlineScoringStatusReason.Authentication,
                "no_score" => OnlineScoringStatusReason.NoScore,
                "not_configured" => OnlineScoringStatusReason.NotConfigured,
                "not_found" => OnlineScoringStatusReason.NotFound,
                "other" => OnlineScoringStatusReason.Other,
                "rate_limited" => OnlineScoringStatusReason.RateLimited,
                "refused" => OnlineScoringStatusReason.Refused,
                "rejected" => OnlineScoringStatusReason.Rejected,
                "server_error" => OnlineScoringStatusReason.ServerError,
                "timeout" => OnlineScoringStatusReason.Timeout,
                "unreachable" => OnlineScoringStatusReason.Unreachable,
                "unresolved_arguments" => OnlineScoringStatusReason.UnresolvedArguments,
                _ => null,
            };
        }
    }
}