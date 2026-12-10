
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    /// Parameters for creating model interactions
    /// </summary>
    public sealed partial class CreateModelInteraction
    {
        /// <summary>
        /// The model that will complete your prompt.\n\nSee [models](https://aistudio.google.com/docs/models) for additional details.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.NextGen.JsonConverters.ModelJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Google.Gemini.NextGen.Model Model { get; set; }

        /// <summary>
        /// Configuration parameters for model interactions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generation_config")]
        public global::Google.Gemini.NextGen.GenerationConfig? GenerationConfig { get; set; }

        /// <summary>
        /// Input only. Request-level prefix caching controls for this turn. When omitted, the<br/>
        /// project or platform default applies. Not stored or inherited across<br/>
        /// `previous_interaction_id` turns.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_control")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.NextGen.JsonConverters.OneOfJsonConverter<global::Google.Gemini.NextGen.RequestCacheControl, global::Google.Gemini.NextGen.CreateModelInteractionCacheControl?>))]
        public global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.RequestCacheControl, global::Google.Gemini.NextGen.CreateModelInteractionCacheControl?>? CacheControl { get; set; }

        /// <summary>
        /// Required. Output only. A unique identifier for the interaction completion.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Required. Output only. The status of the interaction.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.NextGen.JsonConverters.CreateModelInteractionStatusJsonConverter))]
        public global::Google.Gemini.NextGen.CreateModelInteractionStatus? Status { get; set; }

        /// <summary>
        /// Required. Output only. The time at which the response was created in ISO 8601 format<br/>
        /// (YYYY-MM-DDThh:mm:ssZ).<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created")]
        public string? Created { get; set; }

        /// <summary>
        /// Required. Output only. The time at which the response was last updated in ISO 8601 format<br/>
        /// (YYYY-MM-DDThh:mm:ssZ).<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated")]
        public string? Updated { get; set; }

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
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateModelInteraction" /> class.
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
        /// `previous_interaction_id` turns.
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
        /// <param name="systemInstruction">
        /// System instruction for the interaction.
        /// </param>
        /// <param name="tools">
        /// A list of tool declarations the model may call during interaction.
        /// </param>
        /// <param name="input">
        /// The input for the interaction.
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateModelInteraction(
            global::Google.Gemini.NextGen.Model model,
            global::Google.Gemini.NextGen.GenerationConfig? generationConfig,
            global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.RequestCacheControl, global::Google.Gemini.NextGen.CreateModelInteractionCacheControl?>? cacheControl,
            string? id,
            global::Google.Gemini.NextGen.CreateModelInteractionStatus? status,
            string? created,
            string? updated,
            string? systemInstruction,
            global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.Tool>? tools,
            global::Google.Gemini.NextGen.InteractionsInput? input,
            global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.ResponseFormat?, global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.ResponseFormat>>? responseFormat,
            string? previousInteractionId,
            global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.EnvironmentConfig, string>? environment,
            string? environmentId,
            global::Google.Gemini.NextGen.ServiceTier? serviceTier,
            global::Google.Gemini.NextGen.WebhookConfig? webhookConfig,
            global::System.Collections.Generic.IList<global::Google.Gemini.NextGen.SafetySetting>? safetySettings,
            global::System.Collections.Generic.Dictionary<string, string>? labels,
            byte[]? continuationToken,
            bool? stream,
            bool? store,
            bool? background)
        {
            this.Model = model;
            this.GenerationConfig = generationConfig;
            this.CacheControl = cacheControl;
            this.Id = id;
            this.Status = status;
            this.Created = created;
            this.Updated = updated;
            this.SystemInstruction = systemInstruction;
            this.Tools = tools;
            this.Input = input;
            this.ResponseFormat = responseFormat;
            this.PreviousInteractionId = previousInteractionId;
            this.Environment = environment;
            this.EnvironmentId = environmentId;
            this.ServiceTier = serviceTier;
            this.WebhookConfig = webhookConfig;
            this.SafetySettings = safetySettings;
            this.Labels = labels;
            this.ContinuationToken = continuationToken;
            this.Stream = stream;
            this.Store = store;
            this.Background = background;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateModelInteraction" /> class.
        /// </summary>
        public CreateModelInteraction()
        {
        }

    }
}