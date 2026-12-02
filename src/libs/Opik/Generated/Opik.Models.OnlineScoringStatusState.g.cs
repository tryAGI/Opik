
#nullable enable

namespace Opik
{
    /// <summary>
    /// Included only in responses
    /// </summary>
    public enum OnlineScoringStatusState
    {
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Retrying,
        /// <summary>
        ///
        /// </summary>
        Skipped,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OnlineScoringStatusStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OnlineScoringStatusState value)
        {
            return value switch
            {
                OnlineScoringStatusState.Failed => "failed",
                OnlineScoringStatusState.Retrying => "retrying",
                OnlineScoringStatusState.Skipped => "skipped",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OnlineScoringStatusState? ToEnum(string value)
        {
            return value switch
            {
                "failed" => OnlineScoringStatusState.Failed,
                "retrying" => OnlineScoringStatusState.Retrying,
                "skipped" => OnlineScoringStatusState.Skipped,
                _ => null,
            };
        }
    }
}