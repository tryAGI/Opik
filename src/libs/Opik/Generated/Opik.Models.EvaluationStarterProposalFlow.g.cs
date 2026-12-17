
#nullable enable

namespace Opik
{
    /// <summary>
    /// How the cases were made. May be left out: it is 'code' without a build, and the build's own with one
    /// </summary>
    public enum EvaluationStarterProposalFlow
    {
        /// <summary>
        /// it is 'code' without a build, and the build's own with one
        /// </summary>
        Code,
        /// <summary>
        ///
        /// </summary>
        Goal,
        /// <summary>
        ///
        /// </summary>
        Starter,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EvaluationStarterProposalFlowExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationStarterProposalFlow value)
        {
            return value switch
            {
                EvaluationStarterProposalFlow.Code => "code",
                EvaluationStarterProposalFlow.Goal => "goal",
                EvaluationStarterProposalFlow.Starter => "starter",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationStarterProposalFlow? ToEnum(string value)
        {
            return value switch
            {
                "code" => EvaluationStarterProposalFlow.Code,
                "goal" => EvaluationStarterProposalFlow.Goal,
                "starter" => EvaluationStarterProposalFlow.Starter,
                _ => null,
            };
        }
    }
}