
#nullable enable

namespace Opik
{
    /// <summary>
    /// The starter to build. Exactly one of starter_id and goal is set
    /// </summary>
    public enum EvaluationStarterBuildRequestStarterId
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
    public static class EvaluationStarterBuildRequestStarterIdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationStarterBuildRequestStarterId value)
        {
            return value switch
            {
                EvaluationStarterBuildRequestStarterId.CompareModels => "compare_models",
                EvaluationStarterBuildRequestStarterId.CorrectAnswer => "correct_answer",
                EvaluationStarterBuildRequestStarterId.FindAndFix => "find_and_fix",
                EvaluationStarterBuildRequestStarterId.FollowsPrompt => "follows_prompt",
                EvaluationStarterBuildRequestStarterId.Grounded => "grounded",
                EvaluationStarterBuildRequestStarterId.NoPersonalData => "no_personal_data",
                EvaluationStarterBuildRequestStarterId.PromptRegression => "prompt_regression",
                EvaluationStarterBuildRequestStarterId.Remembers => "remembers",
                EvaluationStarterBuildRequestStarterId.RightTools => "right_tools",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationStarterBuildRequestStarterId? ToEnum(string value)
        {
            return value switch
            {
                "compare_models" => EvaluationStarterBuildRequestStarterId.CompareModels,
                "correct_answer" => EvaluationStarterBuildRequestStarterId.CorrectAnswer,
                "find_and_fix" => EvaluationStarterBuildRequestStarterId.FindAndFix,
                "follows_prompt" => EvaluationStarterBuildRequestStarterId.FollowsPrompt,
                "grounded" => EvaluationStarterBuildRequestStarterId.Grounded,
                "no_personal_data" => EvaluationStarterBuildRequestStarterId.NoPersonalData,
                "prompt_regression" => EvaluationStarterBuildRequestStarterId.PromptRegression,
                "remembers" => EvaluationStarterBuildRequestStarterId.Remembers,
                "right_tools" => EvaluationStarterBuildRequestStarterId.RightTools,
                _ => null,
            };
        }
    }
}