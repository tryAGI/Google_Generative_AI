
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    /// The Interaction resource.<br/>
    /// Example: {"created":"2025-12-04T15:01:45Z","id":"v1_ChdXS0l4YWZXTk9xbk0xZThQczhEcmlROBIXV0tJeGFmV05PcW5NMWU4UHM4RHJpUTg","model":"gemini-4-hydrogen","object":"interaction","status":"completed","steps":[{"type":"model_output","content":[{"type":"text","text":"Hello! I\u0027m doing well, functioning as expected. Thank you for asking! How are you doing today?"}]}],"updated":"2025-12-04T15:01:45Z","usage":{"input_tokens_by_modality":[{"modality":"text","tokens":7}],"total_cached_tokens":0,"total_input_tokens":7,"total_output_tokens":23,"total_thought_tokens":49,"total_tokens":79,"total_tool_use_tokens":0}}
    /// </summary>
    public sealed partial class Interaction
    {
        /// <summary>
        /// Required. Output only. A unique identifier for the interaction completion.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string Id { get; set; } = default!;

        /// <summary>
        /// Required. Output only. The status of the interaction.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.NextGen.JsonConverters.InteractionStatusJsonConverter))]
        public global::Google.Gemini.NextGen.InteractionStatus Status { get; set; } = default!;

        /// <summary>
        /// Required. Output only. The time at which the response was created in ISO 8601 format<br/>
        /// (YYYY-MM-DDThh:mm:ssZ).<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("created")]
        public string Created { get; set; } = default!;

        /// <summary>
        /// Required. Output only. The time at which the response was last updated in ISO 8601 format<br/>
        /// (YYYY-MM-DDThh:mm:ssZ).<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated")]
        public string Updated { get; set; } = default!;

        /// <summary>
        /// Required. Output only. The steps that make up the interaction, when included in the response.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("steps")]
        public global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.Step> Steps { get; set; } = default!;

        /// <summary>
        /// The model that will complete your prompt.\n\nSee [models](https://aistudio.google.com/docs/models) for additional details.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.NextGen.JsonConverters.ModelJsonConverter))]
        public global::Google.Gemini.NextGen.Model? Model { get; set; }

        /// <summary>
        /// Configuration parameters for model interactions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generation_config")]
        public global::Google.Gemini.NextGen.GenerationConfig? GenerationConfig { get; set; }

        /// <summary>
        /// Input only. Request-level prefix caching controls for this turn. When omitted, the<br/>
        /// project or platform default applies. Not stored or inherited across<br/>
        /// `previous_interaction_id` turns.<br/>
        /// Included only in requests
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_control")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.NextGen.JsonConverters.OneOfJsonConverter<global::Google.Gemini.NextGen.RequestCacheControl, global::Google.Gemini.NextGen.InteractionCacheControl?>))]
        public global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.RequestCacheControl, global::Google.Gemini.NextGen.InteractionCacheControl?>? CacheControl { get; set; }

        /// <summary>
        /// System instruction for the interaction.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system_instruction")]
        public string? SystemInstruction { get; set; }

        /// <summary>
        /// A list of tool declarations the model may call during interaction.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.Tool>? Tools { get; set; }

        /// <summary>
        /// The input for the interaction.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.NextGen.JsonConverters.InteractionsInputJsonConverter))]
        public global::Google.Gemini.NextGen.InteractionsInput? Input { get; set; }

        /// <summary>
        /// Statistics on the interaction request's token usage.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        public global::Google.Gemini.NextGen.Usage? Usage { get; set; }

        /// <summary>
        /// The requested modalities of the response (TEXT, IMAGE, AUDIO).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_modalities")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.ResponseModality>? ResponseModalities { get; set; }

        /// <summary>
        /// Enforces that the generated response is a JSON object that complies with<br/>
        /// the JSON schema specified in this field.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.NextGen.JsonConverters.OneOfJsonConverter<global::Google.Gemini.NextGen.ResponseFormat?, global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.ResponseFormat>>))]
        public global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.ResponseFormat?, global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.ResponseFormat>>? ResponseFormat { get; set; }

        /// <summary>
        /// The mime type of the response. This is required if response_format is set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_mime_type")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public string? ResponseMimeType { get; set; }

        /// <summary>
        /// The ID of the previous interaction, if any.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous_interaction_id")]
        public string? PreviousInteractionId { get; set; }

        /// <summary>
        /// The environment configuration for the interaction. Can be an object<br/>
        /// specifying remote environment sources or a string referencing an existing<br/>
        /// environment ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("environment")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.NextGen.JsonConverters.OneOfJsonConverter<global::Google.Gemini.NextGen.EnvironmentConfig, string>))]
        public global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.EnvironmentConfig, string>? Environment { get; set; }

        /// <summary>
        /// Output only. The environment ID for the interaction. Only populated if environment<br/>
        /// config is set in the request.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("environment_id")]
        public string? EnvironmentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_tier")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.NextGen.JsonConverters.ServiceTierJsonConverter))]
        public global::Google.Gemini.NextGen.ServiceTier? ServiceTier { get; set; }

        /// <summary>
        /// Message for configuring webhook events for a request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_config")]
        public global::Google.Gemini.NextGen.WebhookConfig? WebhookConfig { get; set; }

        /// <summary>
        /// Safety settings for the interaction.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("safety_settings")]
        public global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.SafetySetting>? SafetySettings { get; set; }

        /// <summary>
        /// The labels with user-defined metadata for the request.<br/>
        /// Label keys and values can be no longer than 63 characters<br/>
        /// (Unicode codepoints) and can only contain lowercase letters, numeric<br/>
        /// characters, underscores, and dashes. International characters are allowed.<br/>
        /// Label values are optional. Label keys must start with a letter.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("labels")]
        public global::System.Collections.Generic.Dictionary<string, string>? Labels { get; set; }

        /// <summary>
        /// Output only. Diagnostic faults / platform errors recorded on the interaction.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("errors")]
        public global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.Error>? Errors { get; set; }

        /// <summary>
        /// Opaque token to resume a long decode. Output: set when status is<br/>
        /// REQUIRES_CONTINUATION and decoding can be resumed. Input: pass the latest<br/>
        /// token back unchanged when creating the next interaction to continue<br/>
        /// decoding.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("continuation_token")]
        public byte[]? ContinuationToken { get; set; }

        /// <summary>
        /// Input only. Whether the interaction will be streamed.<br/>
        /// Included only in requests
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stream")]
        public bool? Stream { get; set; }

        /// <summary>
        /// Input only. Whether to store the response and request for later retrieval.<br/>
        /// Included only in requests
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("store")]
        public bool? Store { get; set; }

        /// <summary>
        /// Input only. Whether to run the model interaction in the background.<br/>
        /// Included only in requests
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("background")]
        public bool? Background { get; set; }

        /// <summary>
        /// The agent to interact with.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.NextGen.JsonConverters.AgentOptionJsonConverter))]
        public global::Google.Gemini.NextGen.AgentOption? Agent { get; set; }

        /// <summary>
        /// Configuration parameters for the agent interaction.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_config")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.NextGen.JsonConverters.OneOfJsonConverter<global::Google.Gemini.NextGen.AntigravityAgentConfig, global::Google.Gemini.NextGen.DeepResearchAgentConfig, global::Google.Gemini.NextGen.DynamicAgentConfig>))]
        public global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.AntigravityAgentConfig, global::Google.Gemini.NextGen.DeepResearchAgentConfig, global::Google.Gemini.NextGen.DynamicAgentConfig>? AgentConfig { get; set; }

        /// <summary>
        /// Max total tokens for the agent run.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_total_tokens")]
        public string? MaxTotalTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Interaction" /> class.
        /// </summary>
        /// <param name="model">
        /// The model that will complete your prompt.\n\nSee [models](https://aistudio.google.com/docs/models) for additional details.
        /// </param>
        /// <param name="generationConfig">
        /// Configuration parameters for model interactions.
        /// </param>
        /// <param name="cacheControl">
        /// Input only. Request-level prefix caching controls for this turn. When omitted, the<br/>
        /// project or platform default applies. Not stored or inherited across<br/>
        /// `previous_interaction_id` turns.<br/>
        /// Included only in requests
        /// </param>
        /// <param name="systemInstruction">
        /// System instruction for the interaction.
        /// </param>
        /// <param name="tools">
        /// A list of tool declarations the model may call during interaction.
        /// </param>
        /// <param name="input">
        /// The input for the interaction.
        /// </param>
        /// <param name="usage">
        /// Statistics on the interaction request's token usage.
        /// </param>
        /// <param name="responseFormat">
        /// Enforces that the generated response is a JSON object that complies with<br/>
        /// the JSON schema specified in this field.
        /// </param>
        /// <param name="previousInteractionId">
        /// The ID of the previous interaction, if any.
        /// </param>
        /// <param name="environment">
        /// The environment configuration for the interaction. Can be an object<br/>
        /// specifying remote environment sources or a string referencing an existing<br/>
        /// environment ID.
        /// </param>
        /// <param name="environmentId">
        /// Output only. The environment ID for the interaction. Only populated if environment<br/>
        /// config is set in the request.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="serviceTier"></param>
        /// <param name="webhookConfig">
        /// Message for configuring webhook events for a request.
        /// </param>
        /// <param name="safetySettings">
        /// Safety settings for the interaction.
        /// </param>
        /// <param name="labels">
        /// The labels with user-defined metadata for the request.<br/>
        /// Label keys and values can be no longer than 63 characters<br/>
        /// (Unicode codepoints) and can only contain lowercase letters, numeric<br/>
        /// characters, underscores, and dashes. International characters are allowed.<br/>
        /// Label values are optional. Label keys must start with a letter.
        /// </param>
        /// <param name="errors">
        /// Output only. Diagnostic faults / platform errors recorded on the interaction.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="continuationToken">
        /// Opaque token to resume a long decode. Output: set when status is<br/>
        /// REQUIRES_CONTINUATION and decoding can be resumed. Input: pass the latest<br/>
        /// token back unchanged when creating the next interaction to continue<br/>
        /// decoding.
        /// </param>
        /// <param name="stream">
        /// Input only. Whether the interaction will be streamed.<br/>
        /// Included only in requests
        /// </param>
        /// <param name="store">
        /// Input only. Whether to store the response and request for later retrieval.<br/>
        /// Included only in requests
        /// </param>
        /// <param name="background">
        /// Input only. Whether to run the model interaction in the background.<br/>
        /// Included only in requests
        /// </param>
        /// <param name="agent">
        /// The agent to interact with.
        /// </param>
        /// <param name="agentConfig">
        /// Configuration parameters for the agent interaction.
        /// </param>
        /// <param name="maxTotalTokens">
        /// Max total tokens for the agent run.
        /// </param>
        /// <param name="id">
        /// Required. Output only. A unique identifier for the interaction completion.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="status">
        /// Required. Output only. The status of the interaction.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="created">
        /// Required. Output only. The time at which the response was created in ISO 8601 format<br/>
        /// (YYYY-MM-DDThh:mm:ssZ).<br/>
        /// Included only in responses
        /// </param>
        /// <param name="updated">
        /// Required. Output only. The time at which the response was last updated in ISO 8601 format<br/>
        /// (YYYY-MM-DDThh:mm:ssZ).<br/>
        /// Included only in responses
        /// </param>
        /// <param name="steps">
        /// Required. Output only. The steps that make up the interaction, when included in the response.<br/>
        /// Included only in responses
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Interaction(
            global::Google.Gemini.NextGen.Model? model,
            global::Google.Gemini.NextGen.GenerationConfig? generationConfig,
            global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.RequestCacheControl, global::Google.Gemini.NextGen.InteractionCacheControl?>? cacheControl,
            string? systemInstruction,
            global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.Tool>? tools,
            global::Google.Gemini.NextGen.InteractionsInput? input,
            global::Google.Gemini.NextGen.Usage? usage,
            global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.ResponseFormat?, global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.ResponseFormat>>? responseFormat,
            string? previousInteractionId,
            global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.EnvironmentConfig, string>? environment,
            string? environmentId,
            global::Google.Gemini.NextGen.ServiceTier? serviceTier,
            global::Google.Gemini.NextGen.WebhookConfig? webhookConfig,
            global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.SafetySetting>? safetySettings,
            global::System.Collections.Generic.Dictionary<string, string>? labels,
            global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.Error>? errors,
            byte[]? continuationToken,
            bool? stream,
            bool? store,
            bool? background,
            global::Google.Gemini.NextGen.AgentOption? agent,
            global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.AntigravityAgentConfig, global::Google.Gemini.NextGen.DeepResearchAgentConfig, global::Google.Gemini.NextGen.DynamicAgentConfig>? agentConfig,
            string? maxTotalTokens,
            string id = default!,
            global::Google.Gemini.NextGen.InteractionStatus status = default!,
            string created = default!,
            string updated = default!,
            global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.Step> steps = default!)
        {
            this.Id = id;
            this.Status = status;
            this.Created = created;
            this.Updated = updated;
            this.Steps = steps;
            this.Model = model;
            this.GenerationConfig = generationConfig;
            this.CacheControl = cacheControl;
            this.SystemInstruction = systemInstruction;
            this.Tools = tools;
            this.Input = input;
            this.Usage = usage;
            this.ResponseFormat = responseFormat;
            this.PreviousInteractionId = previousInteractionId;
            this.Environment = environment;
            this.EnvironmentId = environmentId;
            this.ServiceTier = serviceTier;
            this.WebhookConfig = webhookConfig;
            this.SafetySettings = safetySettings;
            this.Labels = labels;
            this.Errors = errors;
            this.ContinuationToken = continuationToken;
            this.Stream = stream;
            this.Store = store;
            this.Background = background;
            this.Agent = agent;
            this.AgentConfig = agentConfig;
            this.MaxTotalTokens = maxTotalTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Interaction" /> class.
        /// </summary>
        public Interaction()
        {
        }

    }
}