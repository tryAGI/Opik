
#nullable enable

namespace Opik
{
    /// <summary>
    /// The Opik REST API is currently in beta and subject to change. If you have any questions or feedback about the APIs, please reach out on GitHub: https://github.com/comet-ml/opik.<br/>
    /// All of the methods listed in this documentation are used by either the SDK or the UI to interact with the Opik server. As a result,<br/>
    /// the methods have been optimized for these use-cases in mind. If you are looking for a method that is not listed above, please create<br/>
    /// and issue on GitHub or raise a PR!<br/>
    /// Opik includes two main deployment options that results in slightly different API usage:<br/>
    /// - **Self-hosted Opik instance:** You will simply need to specify the URL as `http://localhost:5173/api/&lt;endpoint_path&gt;` or similar. This is the default option for the docs.<br/>
    /// - **Opik Cloud:** You will need to specify the Opik API Key and Opik Workspace in the header. The format of the header should be:<br/>
    ///   ```<br/>
    ///   {<br/>
    ///     "Comet-Workspace": "your-workspace-name",<br/>
    ///     "authorization": "your-api-key"<br/>
    ///   }<br/>
    ///   ```<br/>
    ///   The full payload would therefore look like:<br/>
    ///   <br/>
    ///   ```<br/>
    ///   curl -X GET 'https://www.comet.com/opik/api/v1/private/projects' \<br/>
    ///   -H 'Accept: application/json' \<br/>
    ///   -H 'Comet-Workspace: &lt;your-workspace-name&gt;' \<br/>
    ///   -H 'authorization: &lt;your-api-key&gt;'<br/>
    ///   ```<br/>
    ///   Do take note here that the authorization header value does not include the `Bearer ` prefix. To switch to using the Opik Cloud in the documentation, you can<br/>
    ///   click on the edit button displayed when hovering over the `Base URL` displayed on the right hand side of the docs.<br/>
    /// If no httpClient is provided, a new one will be created.<br/>
    /// If no baseUri is provided, the default baseUri from OpenAPI spec will be used.
    /// </summary>
    public partial interface IOpikClient : global::System.IDisposable
    {
        /// <summary>
        /// The HttpClient instance.
        /// </summary>
        public global::System.Net.Http.HttpClient HttpClient { get; }

        /// <summary>
        /// The base URL for the API.
        /// </summary>
        public System.Uri? BaseUri { get; }


        /// <summary>
        /// The server options available for this client.
        /// </summary>
        public global::System.Collections.Generic.IReadOnlyList<global::Opik.AutoSDKServer> AvailableServers { get; }

        /// <summary>
        /// The currently selected server for this client, if any.
        /// </summary>
        public global::Opik.AutoSDKServer? SelectedServer { get; set; }

        /// <summary>
        /// Selects one of the generated server options by id.
        /// </summary>
        public bool TrySelectServer(string serverId);

        /// <summary>
        /// Clears the currently selected server.
        /// </summary>
        public void ClearSelectedServer();

        /// <summary>
        /// The authorizations to use for the requests.
        /// </summary>
        public global::System.Collections.Generic.List<global::Opik.EndPointAuthorization> Authorizations { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the response content should be read as a string.
        /// True by default in debug builds, false otherwise.
        /// When false, successful responses are deserialized directly from the response stream for better performance.
        /// Error responses are always read as strings regardless of this setting,
        /// ensuring <see cref="ApiException.ResponseBody"/> is populated.
        /// </summary>
        public bool ReadResponseAsString { get; set; }
        /// <summary>
        /// Client-wide request defaults such as headers, query parameters, retries, and timeout.
        /// </summary>
        public global::Opik.AutoSDKClientOptions Options { get; }

        /// <summary>
        /// Creates idempotency keys for generated idempotent requests when the caller does not provide one.
        /// </summary>
        public global::System.Func<string> CreateIdempotencyKey { get; set; }

        /// <summary>
        ///
        /// </summary>
        global::System.Text.Json.Serialization.JsonSerializerContext JsonSerializerContext { get; set; }


        /// <summary>
        /// Agent configuration management.
        /// </summary>
        public AgentConfigsClient AgentConfigs { get; }

        /// <summary>
        /// Agent Insights report results.
        /// </summary>
        public AgentInsightsClient AgentInsights { get; }

        /// <summary>
        /// Internal auto-first-run rollout enrollment.
        /// </summary>
        public AgentInsightsEnrollmentClient AgentInsightsEnrollment { get; }

        /// <summary>
        /// Per-(workspace, project) Agent Insights report configuration.
        /// </summary>
        public AgentInsightsJobsClient AgentInsightsJobs { get; }

        /// <summary>
        /// Alert resources.
        /// </summary>
        public AlertsClient Alerts { get; }

        /// <summary>
        /// Free-form analytics SQL for Custom Charts.
        /// </summary>
        public AnalyticsQueriesClient AnalyticsQueries { get; }

        /// <summary>
        /// Private annotation queue operations.
        /// </summary>
        public AnnotationQueuesClient AnnotationQueues { get; }

        /// <summary>
        /// Assertion result related resources.
        /// </summary>
        public AssertionResultsClient AssertionResults { get; }

        /// <summary>
        /// Attachments related resources.
        /// </summary>
        public AttachmentsClient Attachments { get; }

        /// <summary>
        /// Automation rule evaluators resource.
        /// </summary>
        public AutomationRuleEvaluatorsClient AutomationRuleEvaluators { get; }

        /// <summary>
        /// Chat Completions related resources.
        /// </summary>
        public ChatCompletionsClient ChatCompletions { get; }

        /// <summary>
        /// Access check resources.
        /// </summary>
        public CheckClient Check { get; }

        /// <summary>
        /// Saved queries Ollie chart and view widgets run.
        /// </summary>
        public DashboardSavedQueriesClient DashboardSavedQueries { get; }

        /// <summary>
        /// Workspace Dashboard resources.
        /// </summary>
        public DashboardsClient Dashboards { get; }

        /// <summary>
        /// Dataset resources.
        /// </summary>
        public DatasetsClient Datasets { get; }

        /// <summary>
        /// Environment related resources.
        /// </summary>
        public EnvironmentsClient Environments { get; }

        /// <summary>
        /// Internal endpoint for evaluation starter build results.
        /// </summary>
        public EvaluationStarterBuildReportsClient EvaluationStarterBuildReports { get; }

        /// <summary>
        /// Ready-made dataset and test suite definitions offered per project.
        /// </summary>
        public EvaluationStartersClient EvaluationStarters { get; }

        /// <summary>
        /// Experiment resources.
        /// </summary>
        public ExperimentsClient Experiments { get; }

        /// <summary>
        /// Feedback definitions related resources.
        /// </summary>
        public FeedbackDefinitionsClient FeedbackDefinitions { get; }

        /// <summary>
        /// Guardrail models a workspace trains on its own labelled data.
        /// </summary>
        public GuardrailModelsClient GuardrailModels { get; }

        /// <summary>
        /// Workspace guardrail policy resources.
        /// </summary>
        public GuardrailPoliciesClient GuardrailPolicies { get; }

        /// <summary>
        /// Guardrails related resources.
        /// </summary>
        public GuardrailsClient Guardrails { get; }

        /// <summary>
        /// Insights View resources.
        /// </summary>
        public InsightsViewsClient InsightsViews { get; }

        /// <summary>
        /// LLM model registry resources.
        /// </summary>
        public LlmModelsClient LlmModels { get; }

        /// <summary>
        /// LLM Provider Key.
        /// </summary>
        public LlmProviderKeyClient LlmProviderKey { get; }

        /// <summary>
        /// Manual evaluation resources for traces, threads, and spans.
        /// </summary>
        public ManualEvaluationClient ManualEvaluation { get; }

        /// <summary>
        /// MCP OAuth 2.1 Authorization Server resources.
        /// </summary>
        public McpOAuthClient McpOAuth { get; }

        /// <summary>
        /// Custom model prices of the workspace's organization.
        /// </summary>
        public ModelPricesClient ModelPrices { get; }

        /// <summary>
        /// Ollama provider configuration endpoints with OpenAI-compatible API support.
        /// </summary>
        public OllamaClient Ollama { get; }

        /// <summary>
        /// Ollie pod state persistence.
        /// </summary>
        public OllieStateClient OllieState { get; }

        /// <summary>
        /// Resource to ingest Traces and Spans via OpenTelemetry.
        /// </summary>
        public OpenTelemetryIngestionClient OpenTelemetryIngestion { get; }

        /// <summary>
        /// Optimization resources.
        /// </summary>
        public OptimizationsClient Optimizations { get; }

        /// <summary>
        /// Pairing sessions for the `opik connect` and `opik endpoint` CLI commands.
        /// </summary>
        public PairingClient Pairing { get; }

        /// <summary>
        /// Project related resources.
        /// </summary>
        public ProjectsClient Projects { get; }

        /// <summary>
        /// Prompt resources.
        /// </summary>
        public PromptsClient Prompts { get; }

        /// <summary>
        /// Redirects for SDK generated links.
        /// </summary>
        public RedirectClient Redirect { get; }

        /// <summary>
        /// Generic failure log for reports/jobs.
        /// </summary>
        public ReportFailuresClient ReportFailures { get; }

        /// <summary>
        /// Ollie daily report management.
        /// </summary>
        public ReportsClient Reports { get; }

        /// <summary>
        /// Data retention rule management.
        /// </summary>
        public RetentionRulesClient RetentionRules { get; }

        /// <summary>
        /// Local runner management endpoints.
        /// </summary>
        public RunnersClient Runners { get; }

        /// <summary>
        /// Service Toggles resources.
        /// </summary>
        public ServiceTogglesClient ServiceToggles { get; }

        /// <summary>
        /// Span related resources.
        /// </summary>
        public SpansClient Spans { get; }

        /// <summary>
        /// Internal endpoints to run free-form analytics SQL.
        /// </summary>
        public SystemAnalyticsQueriesClient SystemAnalyticsQueries { get; }

        /// <summary>
        /// Internal endpoints for the queries Ollie chart and view widgets run.
        /// </summary>
        public SystemDashboardSavedQueriesClient SystemDashboardSavedQueries { get; }

        /// <summary>
        /// System usage related resource.
        /// </summary>
        public SystemUsageClient SystemUsage { get; }

        /// <summary>
        /// Internal topics operations.
        /// </summary>
        public TopicsClient Topics { get; }

        /// <summary>
        /// Trace related resources.
        /// </summary>
        public TracesClient Traces { get; }

        /// <summary>
        /// Generated view resources.
        /// </summary>
        public ViewsClient Views { get; }

        /// <summary>
        /// Welcome wizard tracking resources.
        /// </summary>
        public WelcomeWizardClient WelcomeWizard { get; }

        /// <summary>
        /// Workspace permissions related resources.
        /// </summary>
        public WorkspacePermissionsClient WorkspacePermissions { get; }

        /// <summary>
        /// Workspace related resources.
        /// </summary>
        public WorkspacesClient Workspaces { get; }

    }
}