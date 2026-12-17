
#nullable enable

namespace Opik
{
    /// <summary>
    /// Null while a goal has not been mapped to a starter yet
    /// </summary>
    public enum EvaluationStarterBuildStarterId
    {
        /// <summary>
        ///
        /// </summary>
        CompareModels,
        /// <summary>
        ///
        /// </summary>
        CorrectAnswer,
        /// <summary>
        ///
        /// </summary>
        FindAndFix,
        /// <summary>
        ///
        /// </summary>
        FollowsPrompt,
        /// <summary>
        ///
        /// </summary>
        Grounded,
        /// <summary>
        ///
        /// </summary>
        NoPersonalData,
        /// <summary>
        ///
        /// </summary>
        PromptRegression,
        /// <summary>
        ///
        /// </summary>
        Remembers,
        /// <summary>
        ///
        /// </summary>
        RightTools,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EvaluationStarterBuildStarterIdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationStarterBuildStarterId value)
        {
            return value switch
            {
                EvaluationStarterBuildStarterId.CompareModels => "compare_models",
                EvaluationStarterBuildStarterId.CorrectAnswer => "correct_answer",
                EvaluationStarterBuildStarterId.FindAndFix => "find_and_fix",
                EvaluationStarterBuildStarterId.FollowsPrompt => "follows_prompt",
                EvaluationStarterBuildStarterId.Grounded => "grounded",
                EvaluationStarterBuildStarterId.NoPersonalData => "no_personal_data",
                EvaluationStarterBuildStarterId.PromptRegression => "prompt_regression",
                EvaluationStarterBuildStarterId.Remembers => "remembers",
                EvaluationStarterBuildStarterId.RightTools => "right_tools",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationStarterBuildStarterId? ToEnum(string value)
        {
            return value switch
            {
                "compare_models" => EvaluationStarterBuildStarterId.CompareModels,
                "correct_answer" => EvaluationStarterBuildStarterId.CorrectAnswer,
                "find_and_fix" => EvaluationStarterBuildStarterId.FindAndFix,
                "follows_prompt" => EvaluationStarterBuildStarterId.FollowsPrompt,
                "grounded" => EvaluationStarterBuildStarterId.Grounded,
                "no_personal_data" => EvaluationStarterBuildStarterId.NoPersonalData,
                "prompt_regression" => EvaluationStarterBuildStarterId.PromptRegression,
                "remembers" => EvaluationStarterBuildStarterId.Remembers,
                "right_tools" => EvaluationStarterBuildStarterId.RightTools,
                _ => null,
            };
        }
    }
}