
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum EvaluationStarterBuildFlow
    {
        /// <summary>
        ///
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
    public static class EvaluationStarterBuildFlowExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationStarterBuildFlow value)
        {
            return value switch
            {
                EvaluationStarterBuildFlow.Code => "code",
                EvaluationStarterBuildFlow.Goal => "goal",
                EvaluationStarterBuildFlow.Starter => "starter",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationStarterBuildFlow? ToEnum(string value)
        {
            return value switch
            {
                "code" => EvaluationStarterBuildFlow.Code,
                "goal" => EvaluationStarterBuildFlow.Goal,
                "starter" => EvaluationStarterBuildFlow.Starter,
                _ => null,
            };
        }
    }
}