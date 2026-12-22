
#nullable enable

namespace Opik
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ServiceTogglesConfig
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pythonEvaluatorEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool PythonEvaluatorEnabled { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("traceThreadPythonEvaluatorEnabled")]
        public bool TraceThreadPythonEvaluatorEnabled { get; set; } = default!;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spanLlmAsJudgeEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool SpanLlmAsJudgeEnabled { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("spanUserDefinedMetricPythonEnabled")]
        public bool SpanUserDefinedMetricPythonEnabled { get; set; } = default!;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("guardrailsEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool GuardrailsEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("guardrailsValidationsEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool GuardrailsValidationsEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("guardrailsFineTuningEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool GuardrailsFineTuningEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("opikAIEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool OpikAIEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alertsEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool AlertsEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("welcomeWizardEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool WelcomeWizardEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("exportEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ExportEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("costIntelligenceEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool CostIntelligenceEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelPricesEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ModelPricesEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("customRatesEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool CustomRatesEnabled { get; set; }

        /// <summary>
        /// Included only in requests
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("customRatesOrganizations")]
        public string? CustomRatesOrganizations { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("datasetVersioningEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool DatasetVersioningEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("datasetExportEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool DatasetExportEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("demoDataEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool DemoDataEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("openaiProviderEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool OpenaiProviderEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("anthropicProviderEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool AnthropicProviderEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("geminiProviderEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool GeminiProviderEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("openrouterProviderEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool OpenrouterProviderEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("vertexaiProviderEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool VertexaiProviderEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bedrockProviderEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool BedrockProviderEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("customllmProviderEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool CustomllmProviderEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ollamaProviderEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool OllamaProviderEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ollieEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool OllieEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agentInsightsEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool AgentInsightsEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agentInsightsGuidanceEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool AgentInsightsGuidanceEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluationStartersEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool EvaluationStartersEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("opikConnectEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool OpikConnectEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectHomepageEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ProjectHomepageEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("annotationQueueAutomationEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool AnnotationQueueAutomationEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("optimizationStudioRunsEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool OptimizationStudioRunsEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("eventBridgeAlertsEnabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool EventBridgeAlertsEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("defaultPageSize")]
        public int? DefaultPageSize { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("customChartsEnabledForWorkspace")]
        public bool? CustomChartsEnabledForWorkspace { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("topicsEnabled")]
        public bool? TopicsEnabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceTogglesConfig" /> class.
        /// </summary>
        /// <param name="pythonEvaluatorEnabled"></param>
        /// <param name="spanLlmAsJudgeEnabled"></param>
        /// <param name="guardrailsEnabled"></param>
        /// <param name="guardrailsValidationsEnabled"></param>
        /// <param name="guardrailsFineTuningEnabled"></param>
        /// <param name="opikAIEnabled"></param>
        /// <param name="alertsEnabled"></param>
        /// <param name="welcomeWizardEnabled"></param>
        /// <param name="exportEnabled"></param>
        /// <param name="costIntelligenceEnabled"></param>
        /// <param name="modelPricesEnabled"></param>
        /// <param name="customRatesEnabled"></param>
        /// <param name="datasetVersioningEnabled"></param>
        /// <param name="datasetExportEnabled"></param>
        /// <param name="demoDataEnabled"></param>
        /// <param name="openaiProviderEnabled"></param>
        /// <param name="anthropicProviderEnabled"></param>
        /// <param name="geminiProviderEnabled"></param>
        /// <param name="openrouterProviderEnabled"></param>
        /// <param name="vertexaiProviderEnabled"></param>
        /// <param name="bedrockProviderEnabled"></param>
        /// <param name="customllmProviderEnabled"></param>
        /// <param name="ollamaProviderEnabled"></param>
        /// <param name="ollieEnabled"></param>
        /// <param name="agentInsightsEnabled"></param>
        /// <param name="agentInsightsGuidanceEnabled"></param>
        /// <param name="evaluationStartersEnabled"></param>
        /// <param name="opikConnectEnabled"></param>
        /// <param name="projectHomepageEnabled"></param>
        /// <param name="annotationQueueAutomationEnabled"></param>
        /// <param name="optimizationStudioRunsEnabled"></param>
        /// <param name="eventBridgeAlertsEnabled"></param>
        /// <param name="customRatesOrganizations">
        /// Included only in requests
        /// </param>
        /// <param name="defaultPageSize"></param>
        /// <param name="customChartsEnabledForWorkspace">
        /// Included only in responses
        /// </param>
        /// <param name="topicsEnabled">
        /// Included only in responses
        /// </param>
        /// <param name="traceThreadPythonEvaluatorEnabled">
        /// Included only in responses
        /// </param>
        /// <param name="spanUserDefinedMetricPythonEnabled">
        /// Included only in responses
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServiceTogglesConfig(
            bool pythonEvaluatorEnabled,
            bool spanLlmAsJudgeEnabled,
            bool guardrailsEnabled,
            bool guardrailsValidationsEnabled,
            bool guardrailsFineTuningEnabled,
            bool opikAIEnabled,
            bool alertsEnabled,
            bool welcomeWizardEnabled,
            bool exportEnabled,
            bool costIntelligenceEnabled,
            bool modelPricesEnabled,
            bool customRatesEnabled,
            bool datasetVersioningEnabled,
            bool datasetExportEnabled,
            bool demoDataEnabled,
            bool openaiProviderEnabled,
            bool anthropicProviderEnabled,
            bool geminiProviderEnabled,
            bool openrouterProviderEnabled,
            bool vertexaiProviderEnabled,
            bool bedrockProviderEnabled,
            bool customllmProviderEnabled,
            bool ollamaProviderEnabled,
            bool ollieEnabled,
            bool agentInsightsEnabled,
            bool agentInsightsGuidanceEnabled,
            bool evaluationStartersEnabled,
            bool opikConnectEnabled,
            bool projectHomepageEnabled,
            bool annotationQueueAutomationEnabled,
            bool optimizationStudioRunsEnabled,
            bool eventBridgeAlertsEnabled,
            string? customRatesOrganizations,
            int? defaultPageSize,
            bool? customChartsEnabledForWorkspace,
            bool? topicsEnabled,
            bool traceThreadPythonEvaluatorEnabled = default!,
            bool spanUserDefinedMetricPythonEnabled = default!)
        {
            this.PythonEvaluatorEnabled = pythonEvaluatorEnabled;
            this.TraceThreadPythonEvaluatorEnabled = traceThreadPythonEvaluatorEnabled;
            this.SpanLlmAsJudgeEnabled = spanLlmAsJudgeEnabled;
            this.SpanUserDefinedMetricPythonEnabled = spanUserDefinedMetricPythonEnabled;
            this.GuardrailsEnabled = guardrailsEnabled;
            this.GuardrailsValidationsEnabled = guardrailsValidationsEnabled;
            this.GuardrailsFineTuningEnabled = guardrailsFineTuningEnabled;
            this.OpikAIEnabled = opikAIEnabled;
            this.AlertsEnabled = alertsEnabled;
            this.WelcomeWizardEnabled = welcomeWizardEnabled;
            this.ExportEnabled = exportEnabled;
            this.CostIntelligenceEnabled = costIntelligenceEnabled;
            this.ModelPricesEnabled = modelPricesEnabled;
            this.CustomRatesEnabled = customRatesEnabled;
            this.CustomRatesOrganizations = customRatesOrganizations;
            this.DatasetVersioningEnabled = datasetVersioningEnabled;
            this.DatasetExportEnabled = datasetExportEnabled;
            this.DemoDataEnabled = demoDataEnabled;
            this.OpenaiProviderEnabled = openaiProviderEnabled;
            this.AnthropicProviderEnabled = anthropicProviderEnabled;
            this.GeminiProviderEnabled = geminiProviderEnabled;
            this.OpenrouterProviderEnabled = openrouterProviderEnabled;
            this.VertexaiProviderEnabled = vertexaiProviderEnabled;
            this.BedrockProviderEnabled = bedrockProviderEnabled;
            this.CustomllmProviderEnabled = customllmProviderEnabled;
            this.OllamaProviderEnabled = ollamaProviderEnabled;
            this.OllieEnabled = ollieEnabled;
            this.AgentInsightsEnabled = agentInsightsEnabled;
            this.AgentInsightsGuidanceEnabled = agentInsightsGuidanceEnabled;
            this.EvaluationStartersEnabled = evaluationStartersEnabled;
            this.OpikConnectEnabled = opikConnectEnabled;
            this.ProjectHomepageEnabled = projectHomepageEnabled;
            this.AnnotationQueueAutomationEnabled = annotationQueueAutomationEnabled;
            this.OptimizationStudioRunsEnabled = optimizationStudioRunsEnabled;
            this.EventBridgeAlertsEnabled = eventBridgeAlertsEnabled;
            this.DefaultPageSize = defaultPageSize;
            this.CustomChartsEnabledForWorkspace = customChartsEnabledForWorkspace;
            this.TopicsEnabled = topicsEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceTogglesConfig" /> class.
        /// </summary>
        public ServiceTogglesConfig()
        {
        }

    }
}