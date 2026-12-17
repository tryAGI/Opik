
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum EvaluationStarterOptionId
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
    public static class EvaluationStarterOptionIdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationStarterOptionId value)
        {
            return value switch
            {
                EvaluationStarterOptionId.CompareModels => "compare_models",
                EvaluationStarterOptionId.CorrectAnswer => "correct_answer",
                EvaluationStarterOptionId.FindAndFix => "find_and_fix",
                EvaluationStarterOptionId.FollowsPrompt => "follows_prompt",
                EvaluationStarterOptionId.Grounded => "grounded",
                EvaluationStarterOptionId.NoPersonalData => "no_personal_data",
                EvaluationStarterOptionId.PromptRegression => "prompt_regression",
                EvaluationStarterOptionId.Remembers => "remembers",
                EvaluationStarterOptionId.RightTools => "right_tools",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationStarterOptionId? ToEnum(string value)
        {
            return value switch
            {
                "compare_models" => EvaluationStarterOptionId.CompareModels,
                "correct_answer" => EvaluationStarterOptionId.CorrectAnswer,
                "find_and_fix" => EvaluationStarterOptionId.FindAndFix,
                "follows_prompt" => EvaluationStarterOptionId.FollowsPrompt,
                "grounded" => EvaluationStarterOptionId.Grounded,
                "no_personal_data" => EvaluationStarterOptionId.NoPersonalData,
                "prompt_regression" => EvaluationStarterOptionId.PromptRegression,
                "remembers" => EvaluationStarterOptionId.Remembers,
                "right_tools" => EvaluationStarterOptionId.RightTools,
                _ => null,
            };
        }
    }
}