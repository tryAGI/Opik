
#nullable enable

namespace Opik
{
    /// <summary>
    /// The starter the goal was mapped to. Required when the build was started with a goal and is ready
    /// </summary>
    public enum EvaluationStarterBuildReportStarterId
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
    public static class EvaluationStarterBuildReportStarterIdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationStarterBuildReportStarterId value)
        {
            return value switch
            {
                EvaluationStarterBuildReportStarterId.CompareModels => "compare_models",
                EvaluationStarterBuildReportStarterId.CorrectAnswer => "correct_answer",
                EvaluationStarterBuildReportStarterId.FindAndFix => "find_and_fix",
                EvaluationStarterBuildReportStarterId.FollowsPrompt => "follows_prompt",
                EvaluationStarterBuildReportStarterId.Grounded => "grounded",
                EvaluationStarterBuildReportStarterId.NoPersonalData => "no_personal_data",
                EvaluationStarterBuildReportStarterId.PromptRegression => "prompt_regression",
                EvaluationStarterBuildReportStarterId.Remembers => "remembers",
                EvaluationStarterBuildReportStarterId.RightTools => "right_tools",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationStarterBuildReportStarterId? ToEnum(string value)
        {
            return value switch
            {
                "compare_models" => EvaluationStarterBuildReportStarterId.CompareModels,
                "correct_answer" => EvaluationStarterBuildReportStarterId.CorrectAnswer,
                "find_and_fix" => EvaluationStarterBuildReportStarterId.FindAndFix,
                "follows_prompt" => EvaluationStarterBuildReportStarterId.FollowsPrompt,
                "grounded" => EvaluationStarterBuildReportStarterId.Grounded,
                "no_personal_data" => EvaluationStarterBuildReportStarterId.NoPersonalData,
                "prompt_regression" => EvaluationStarterBuildReportStarterId.PromptRegression,
                "remembers" => EvaluationStarterBuildReportStarterId.Remembers,
                "right_tools" => EvaluationStarterBuildReportStarterId.RightTools,
                _ => null,
            };
        }
    }
}