
#nullable enable

namespace Google.Gemini
{
    /// <summary>
    /// A datatype containing media that is part of a multi-part `Content` message. A `Part` consists of data which has an associated datatype. A `Part` can only contain one of the accepted types in `Part.data`. A `Part` must have a fixed IANA MIME type identifying the type and subtype of the media if the `inline_data` field is filled with raw bytes.
    /// </summary>
    public sealed partial class Part
    {
        /// <summary>
        /// Optional. How the model processes this part's media for understanding. Only meaningful for video parts (`inline_data` or `file_data` with video mime). Non-video parts ignore this field.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mediaProcessing")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Google.Gemini.JsonConverters.PartMediaProcessingJsonConverter))]
        public global::Google.Gemini.PartMediaProcessing? MediaProcessing { get; set; }

        /// <summary>
        /// Optional. Indicates if the part is thought from the model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thought")]
        public bool? Thought { get; set; }

        /// <summary>
        /// Optional. An opaque signature for the thought so it can be reused in subsequent requests.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thoughtSignature")]
        public byte[]? ThoughtSignature { get; set; }

        /// <summary>
        /// A predicted server-side `ToolCall` returned from the model. This message contains information about a tool that the model wants to invoke. The client is NOT expected to execute this `ToolCall`. Instead, the client should pass this `ToolCall` back to the API in a subsequent turn within a `Content` message, along with the corresponding `ToolResponse`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("toolCall")]
        public global::Google.Gemini.ToolCall? ToolCall { get; set; }

        /// <summary>
        /// Media resolution for tokenization.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mediaResolution")]
        public global::Google.Gemini.V1mainMediaResolution? MediaResolution { get; set; }

        /// <summary>
        /// The output from a server-side `ToolCall` execution. This message contains the results of a tool invocation that was initiated by a `ToolCall` from the model. The client should pass this `ToolResponse` back to the API in a subsequent turn within a `Content` message, along with the corresponding `ToolCall`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("toolResponse")]
        public global::Google.Gemini.ToolResponse? ToolResponse { get; set; }

        /// <summary>
        /// Metadata describing how the model uses an input image.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("imageMetadata")]
        public global::Google.Gemini.ImageMetadata? ImageMetadata { get; set; }

        /// <summary>
        /// Metadata describes the input spreadsheet content. Set this in `Part.spreadsheet_metadata` or `FunctionResponsePart.spreadsheet_metadata` when `inline_data` or `file_data` contains a spreadsheet to configure static spreadsheet preprocessing.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spreadsheetMetadata")]
        public global::Google.Gemini.SpreadsheetMetadata? SpreadsheetMetadata { get; set; }

        /// <summary>
        /// Metadata describes the input audio content. Set this in `Part.audio_metadata` or `FunctionResponsePart.audio_metadata` when `inline_data` or `file_data` contains audio to configure static audio preprocessing.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audioMetadata")]
        public global::Google.Gemini.AudioMetadata? AudioMetadata { get; set; }

        /// <summary>
        /// A predicted `FunctionCall` returned from the model that contains a string representing the `FunctionDeclaration.name` with the arguments and their values.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("functionCall")]
        public global::Google.Gemini.FunctionCall? FunctionCall { get; set; }

        /// <summary>
        /// Result of executing the `ExecutableCode`. Generated only when the `CodeExecution` tool is used.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("codeExecutionResult")]
        public global::Google.Gemini.CodeExecutionResult? CodeExecutionResult { get; set; }

        /// <summary>
        /// URI based data.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fileData")]
        public global::Google.Gemini.FileData? FileData { get; set; }

        /// <summary>
        /// Speech metadata for `text` parts.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speechMetadata")]
        public global::Google.Gemini.SpeechMetadata? SpeechMetadata { get; set; }

        /// <summary>
        /// Code generated by the model that is meant to be executed, and the result returned to the model. Only generated when using the `CodeExecution` tool, in which the code will be automatically executed, and a corresponding `CodeExecutionResult` will also be generated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("executableCode")]
        public global::Google.Gemini.ExecutableCode? ExecutableCode { get; set; }

        /// <summary>
        /// Metadata describes the input document content. Set this in `Part.document_metadata` or `FunctionResponsePart.document_metadata` when `inline_data` or `file_data` contains a document to configure static document preprocessing.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("documentMetadata")]
        public global::Google.Gemini.DocumentMetadata? DocumentMetadata { get; set; }

        /// <summary>
        /// Raw media bytes. Text should not be sent as raw bytes, use the 'text' field.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inlineData")]
        public global::Google.Gemini.Blob? InlineData { get; set; }

        /// <summary>
        /// Inline text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public string? Text { get; set; }

        /// <summary>
        /// Metadata describes the input video content. Set this in `Part.video_metadata` or `FunctionResponsePart.video_metadata` when `inline_data` or `file_data` contains video to configure static video preprocessing (such as time clipping, frame rate, maximum frame count, or extracted content layers).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("videoMetadata")]
        public global::Google.Gemini.VideoMetadata? VideoMetadata { get; set; }

        /// <summary>
        /// The result output from a `FunctionCall` that contains a string representing the `FunctionDeclaration.name` and a structured JSON object containing any output from the function is used as context to the model. This should contain the result of a`FunctionCall` made based on model prediction.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("functionResponse")]
        public global::Google.Gemini.FunctionResponse? FunctionResponse { get; set; }

        /// <summary>
        /// Custom metadata associated with the Part. Agents using genai.Part as content representation may need to keep track of the additional information. For example it can be name of a file/source from which the Part originates or a way to multiplex multiple Part streams.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("partMetadata")]
        public object? PartMetadata { get; set; }

        /// <summary>
        /// The transcription of an audio part. For multi-speaker audio, each speaker segment is a separate Part with its own AudioTranscription carrying the speaker_label.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audioTranscription")]
        public global::Google.Gemini.AudioTranscription? AudioTranscription { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Part" /> class.
        /// </summary>
        /// <param name="mediaProcessing">
        /// Optional. How the model processes this part's media for understanding. Only meaningful for video parts (`inline_data` or `file_data` with video mime). Non-video parts ignore this field.
        /// </param>
        /// <param name="thought">
        /// Optional. Indicates if the part is thought from the model.
        /// </param>
        /// <param name="thoughtSignature">
        /// Optional. An opaque signature for the thought so it can be reused in subsequent requests.
        /// </param>
        /// <param name="toolCall">
        /// A predicted server-side `ToolCall` returned from the model. This message contains information about a tool that the model wants to invoke. The client is NOT expected to execute this `ToolCall`. Instead, the client should pass this `ToolCall` back to the API in a subsequent turn within a `Content` message, along with the corresponding `ToolResponse`.
        /// </param>
        /// <param name="mediaResolution">
        /// Media resolution for tokenization.
        /// </param>
        /// <param name="toolResponse">
        /// The output from a server-side `ToolCall` execution. This message contains the results of a tool invocation that was initiated by a `ToolCall` from the model. The client should pass this `ToolResponse` back to the API in a subsequent turn within a `Content` message, along with the corresponding `ToolCall`.
        /// </param>
        /// <param name="imageMetadata">
        /// Metadata describing how the model uses an input image.
        /// </param>
        /// <param name="spreadsheetMetadata">
        /// Metadata describes the input spreadsheet content. Set this in `Part.spreadsheet_metadata` or `FunctionResponsePart.spreadsheet_metadata` when `inline_data` or `file_data` contains a spreadsheet to configure static spreadsheet preprocessing.
        /// </param>
        /// <param name="audioMetadata">
        /// Metadata describes the input audio content. Set this in `Part.audio_metadata` or `FunctionResponsePart.audio_metadata` when `inline_data` or `file_data` contains audio to configure static audio preprocessing.
        /// </param>
        /// <param name="functionCall">
        /// A predicted `FunctionCall` returned from the model that contains a string representing the `FunctionDeclaration.name` with the arguments and their values.
        /// </param>
        /// <param name="codeExecutionResult">
        /// Result of executing the `ExecutableCode`. Generated only when the `CodeExecution` tool is used.
        /// </param>
        /// <param name="fileData">
        /// URI based data.
        /// </param>
        /// <param name="speechMetadata">
        /// Speech metadata for `text` parts.
        /// </param>
        /// <param name="executableCode">
        /// Code generated by the model that is meant to be executed, and the result returned to the model. Only generated when using the `CodeExecution` tool, in which the code will be automatically executed, and a corresponding `CodeExecutionResult` will also be generated.
        /// </param>
        /// <param name="documentMetadata">
        /// Metadata describes the input document content. Set this in `Part.document_metadata` or `FunctionResponsePart.document_metadata` when `inline_data` or `file_data` contains a document to configure static document preprocessing.
        /// </param>
        /// <param name="inlineData">
        /// Raw media bytes. Text should not be sent as raw bytes, use the 'text' field.
        /// </param>
        /// <param name="text">
        /// Inline text.
        /// </param>
        /// <param name="videoMetadata">
        /// Metadata describes the input video content. Set this in `Part.video_metadata` or `FunctionResponsePart.video_metadata` when `inline_data` or `file_data` contains video to configure static video preprocessing (such as time clipping, frame rate, maximum frame count, or extracted content layers).
        /// </param>
        /// <param name="functionResponse">
        /// The result output from a `FunctionCall` that contains a string representing the `FunctionDeclaration.name` and a structured JSON object containing any output from the function is used as context to the model. This should contain the result of a`FunctionCall` made based on model prediction.
        /// </param>
        /// <param name="partMetadata">
        /// Custom metadata associated with the Part. Agents using genai.Part as content representation may need to keep track of the additional information. For example it can be name of a file/source from which the Part originates or a way to multiplex multiple Part streams.
        /// </param>
        /// <param name="audioTranscription">
        /// The transcription of an audio part. For multi-speaker audio, each speaker segment is a separate Part with its own AudioTranscription carrying the speaker_label.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Part(
            global::Google.Gemini.PartMediaProcessing? mediaProcessing,
            bool? thought,
            byte[]? thoughtSignature,
            global::Google.Gemini.ToolCall? toolCall,
            global::Google.Gemini.V1mainMediaResolution? mediaResolution,
            global::Google.Gemini.ToolResponse? toolResponse,
            global::Google.Gemini.ImageMetadata? imageMetadata,
            global::Google.Gemini.SpreadsheetMetadata? spreadsheetMetadata,
            global::Google.Gemini.AudioMetadata? audioMetadata,
            global::Google.Gemini.FunctionCall? functionCall,
            global::Google.Gemini.CodeExecutionResult? codeExecutionResult,
            global::Google.Gemini.FileData? fileData,
            global::Google.Gemini.SpeechMetadata? speechMetadata,
            global::Google.Gemini.ExecutableCode? executableCode,
            global::Google.Gemini.DocumentMetadata? documentMetadata,
            global::Google.Gemini.Blob? inlineData,
            string? text,
            global::Google.Gemini.VideoMetadata? videoMetadata,
            global::Google.Gemini.FunctionResponse? functionResponse,
            object? partMetadata,
            global::Google.Gemini.AudioTranscription? audioTranscription)
        {
            this.MediaProcessing = mediaProcessing;
            this.Thought = thought;
            this.ThoughtSignature = thoughtSignature;
            this.ToolCall = toolCall;
            this.MediaResolution = mediaResolution;
            this.ToolResponse = toolResponse;
            this.ImageMetadata = imageMetadata;
            this.SpreadsheetMetadata = spreadsheetMetadata;
            this.AudioMetadata = audioMetadata;
            this.FunctionCall = functionCall;
            this.CodeExecutionResult = codeExecutionResult;
            this.FileData = fileData;
            this.SpeechMetadata = speechMetadata;
            this.ExecutableCode = executableCode;
            this.DocumentMetadata = documentMetadata;
            this.InlineData = inlineData;
            this.Text = text;
            this.VideoMetadata = videoMetadata;
            this.FunctionResponse = functionResponse;
            this.PartMetadata = partMetadata;
            this.AudioTranscription = audioTranscription;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Part" /> class.
        /// </summary>
        public Part()
        {
        }

    }
}