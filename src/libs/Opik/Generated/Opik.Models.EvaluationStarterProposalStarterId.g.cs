
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public enum EvaluationStarterProposalStarterId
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
    public static class EvaluationStarterProposalStarterIdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationStarterProposalStarterId value)
        {
            return value switch
            {
                EvaluationStarterProposalStarterId.CompareModels => "compare_models",
                EvaluationStarterProposalStarterId.CorrectAnswer => "correct_answer",
                EvaluationStarterProposalStarterId.FindAndFix => "find_and_fix",
                EvaluationStarterProposalStarterId.FollowsPrompt => "follows_prompt",
                EvaluationStarterProposalStarterId.Grounded => "grounded",
                EvaluationStarterProposalStarterId.NoPersonalData => "no_personal_data",
                EvaluationStarterProposalStarterId.PromptRegression => "prompt_regression",
                EvaluationStarterProposalStarterId.Remembers => "remembers",
                EvaluationStarterProposalStarterId.RightTools => "right_tools",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationStarterProposalStarterId? ToEnum(string value)
        {
            return value switch
            {
                "compare_models" => EvaluationStarterProposalStarterId.CompareModels,
                "correct_answer" => EvaluationStarterProposalStarterId.CorrectAnswer,
                "find_and_fix" => EvaluationStarterProposalStarterId.FindAndFix,
                "follows_prompt" => EvaluationStarterProposalStarterId.FollowsPrompt,
                "grounded" => EvaluationStarterProposalStarterId.Grounded,
                "no_personal_data" => EvaluationStarterProposalStarterId.NoPersonalData,
                "prompt_regression" => EvaluationStarterProposalStarterId.PromptRegression,
                "remembers" => EvaluationStarterProposalStarterId.Remembers,
                "right_tools" => EvaluationStarterProposalStarterId.RightTools,
                _ => null,
            };
        }
    }
}