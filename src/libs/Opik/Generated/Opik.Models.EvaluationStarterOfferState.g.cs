
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum EvaluationStarterOfferState
    {
        /// <summary>
        ///
        /// </summary>
        Dismissed,
        /// <summary>
        ///
        /// </summary>
        FewTraces,
        /// <summary>
        ///
        /// </summary>
        Starters,
        /// <summary>
        ///
        /// </summary>
        Unavailable,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EvaluationStarterOfferStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationStarterOfferState value)
        {
            return value switch
            {
                EvaluationStarterOfferState.Dismissed => "dismissed",
                EvaluationStarterOfferState.FewTraces => "few_traces",
                EvaluationStarterOfferState.Starters => "starters",
                EvaluationStarterOfferState.Unavailable => "unavailable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationStarterOfferState? ToEnum(string value)
        {
            return value switch
            {
                "dismissed" => EvaluationStarterOfferState.Dismissed,
                "few_traces" => EvaluationStarterOfferState.FewTraces,
                "starters" => EvaluationStarterOfferState.Starters,
                "unavailable" => EvaluationStarterOfferState.Unavailable,
                _ => null,
            };
        }
    }
}