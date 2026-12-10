#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct StepDeltaData : global::System.IEquatable<StepDeltaData>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.ArgumentsDelta? Arguments { get; init; }
#else
        public global::Google.Gemini.NextGen.ArgumentsDelta? Arguments { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Arguments))]
#endif
        public bool IsArguments => Arguments != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickArguments(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.ArgumentsDelta? value)
        {
            value = Arguments;
            return IsArguments;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.ArgumentsDelta PickArguments() => Arguments is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Arguments' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.AudioDelta? Audio { get; init; }
#else
        public global::Google.Gemini.NextGen.AudioDelta? Audio { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Audio))]
#endif
        public bool IsAudio => Audio != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAudio(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.AudioDelta? value)
        {
            value = Audio;
            return IsAudio;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.AudioDelta PickAudio() => Audio is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Audio' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.CodeExecutionCallDelta? CodeExecutionCall { get; init; }
#else
        public global::Google.Gemini.NextGen.CodeExecutionCallDelta? CodeExecutionCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CodeExecutionCall))]
#endif
        public bool IsCodeExecutionCall => CodeExecutionCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCodeExecutionCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.CodeExecutionCallDelta? value)
        {
            value = CodeExecutionCall;
            return IsCodeExecutionCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.CodeExecutionCallDelta PickCodeExecutionCall() => CodeExecutionCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CodeExecutionCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.CodeExecutionResultDelta? CodeExecutionResult { get; init; }
#else
        public global::Google.Gemini.NextGen.CodeExecutionResultDelta? CodeExecutionResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CodeExecutionResult))]
#endif
        public bool IsCodeExecutionResult => CodeExecutionResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCodeExecutionResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.CodeExecutionResultDelta? value)
        {
            value = CodeExecutionResult;
            return IsCodeExecutionResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.CodeExecutionResultDelta PickCodeExecutionResult() => CodeExecutionResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CodeExecutionResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.DocumentDelta? Document { get; init; }
#else
        public global::Google.Gemini.NextGen.DocumentDelta? Document { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Document))]
#endif
        public bool IsDocument => Document != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDocument(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.DocumentDelta? value)
        {
            value = Document;
            return IsDocument;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.DocumentDelta PickDocument() => Document is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Document' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.FileSearchCallDelta? FileSearchCall { get; init; }
#else
        public global::Google.Gemini.NextGen.FileSearchCallDelta? FileSearchCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FileSearchCall))]
#endif
        public bool IsFileSearchCall => FileSearchCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFileSearchCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.FileSearchCallDelta? value)
        {
            value = FileSearchCall;
            return IsFileSearchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.FileSearchCallDelta PickFileSearchCall() => FileSearchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileSearchCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.FileSearchResultDelta? FileSearchResult { get; init; }
#else
        public global::Google.Gemini.NextGen.FileSearchResultDelta? FileSearchResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FileSearchResult))]
#endif
        public bool IsFileSearchResult => FileSearchResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFileSearchResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.FileSearchResultDelta? value)
        {
            value = FileSearchResult;
            return IsFileSearchResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.FileSearchResultDelta PickFileSearchResult() => FileSearchResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileSearchResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.FunctionResultDelta? FunctionResult { get; init; }
#else
        public global::Google.Gemini.NextGen.FunctionResultDelta? FunctionResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FunctionResult))]
#endif
        public bool IsFunctionResult => FunctionResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFunctionResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.FunctionResultDelta? value)
        {
            value = FunctionResult;
            return IsFunctionResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.FunctionResultDelta PickFunctionResult() => FunctionResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FunctionResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.GoogleMapsCallDelta? GoogleMapsCall { get; init; }
#else
        public global::Google.Gemini.NextGen.GoogleMapsCallDelta? GoogleMapsCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GoogleMapsCall))]
#endif
        public bool IsGoogleMapsCall => GoogleMapsCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGoogleMapsCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.GoogleMapsCallDelta? value)
        {
            value = GoogleMapsCall;
            return IsGoogleMapsCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.GoogleMapsCallDelta PickGoogleMapsCall() => GoogleMapsCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GoogleMapsCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.GoogleMapsResultDelta? GoogleMapsResult { get; init; }
#else
        public global::Google.Gemini.NextGen.GoogleMapsResultDelta? GoogleMapsResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GoogleMapsResult))]
#endif
        public bool IsGoogleMapsResult => GoogleMapsResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGoogleMapsResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.GoogleMapsResultDelta? value)
        {
            value = GoogleMapsResult;
            return IsGoogleMapsResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.GoogleMapsResultDelta PickGoogleMapsResult() => GoogleMapsResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GoogleMapsResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.GoogleSearchCallDelta? GoogleSearchCall { get; init; }
#else
        public global::Google.Gemini.NextGen.GoogleSearchCallDelta? GoogleSearchCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GoogleSearchCall))]
#endif
        public bool IsGoogleSearchCall => GoogleSearchCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGoogleSearchCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.GoogleSearchCallDelta? value)
        {
            value = GoogleSearchCall;
            return IsGoogleSearchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.GoogleSearchCallDelta PickGoogleSearchCall() => GoogleSearchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GoogleSearchCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.GoogleSearchResultDelta? GoogleSearchResult { get; init; }
#else
        public global::Google.Gemini.NextGen.GoogleSearchResultDelta? GoogleSearchResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GoogleSearchResult))]
#endif
        public bool IsGoogleSearchResult => GoogleSearchResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGoogleSearchResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.GoogleSearchResultDelta? value)
        {
            value = GoogleSearchResult;
            return IsGoogleSearchResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.GoogleSearchResultDelta PickGoogleSearchResult() => GoogleSearchResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GoogleSearchResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.ImageAnnotationDelta? ImageAnnotation { get; init; }
#else
        public global::Google.Gemini.NextGen.ImageAnnotationDelta? ImageAnnotation { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ImageAnnotation))]
#endif
        public bool IsImageAnnotation => ImageAnnotation != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickImageAnnotation(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.ImageAnnotationDelta? value)
        {
            value = ImageAnnotation;
            return IsImageAnnotation;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.ImageAnnotationDelta PickImageAnnotation() => ImageAnnotation is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ImageAnnotation' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.ImageDelta? Image { get; init; }
#else
        public global::Google.Gemini.NextGen.ImageDelta? Image { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Image))]
#endif
        public bool IsImage => Image != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickImage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.ImageDelta? value)
        {
            value = Image;
            return IsImage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.ImageDelta PickImage() => Image is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Image' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.McpServerToolCallDelta? McpServerToolCall { get; init; }
#else
        public global::Google.Gemini.NextGen.McpServerToolCallDelta? McpServerToolCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(McpServerToolCall))]
#endif
        public bool IsMcpServerToolCall => McpServerToolCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcpServerToolCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.McpServerToolCallDelta? value)
        {
            value = McpServerToolCall;
            return IsMcpServerToolCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.McpServerToolCallDelta PickMcpServerToolCall() => McpServerToolCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpServerToolCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.McpServerToolResultDelta? McpServerToolResult { get; init; }
#else
        public global::Google.Gemini.NextGen.McpServerToolResultDelta? McpServerToolResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(McpServerToolResult))]
#endif
        public bool IsMcpServerToolResult => McpServerToolResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcpServerToolResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.McpServerToolResultDelta? value)
        {
            value = McpServerToolResult;
            return IsMcpServerToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.McpServerToolResultDelta PickMcpServerToolResult() => McpServerToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpServerToolResult' but the value was {ToString()}.");

        /// <summary>
        /// Streaming delta for a server-initiated media processing step.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.ProcessingCallDelta? ProcessingCall { get; init; }
#else
        public global::Google.Gemini.NextGen.ProcessingCallDelta? ProcessingCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ProcessingCall))]
#endif
        public bool IsProcessingCall => ProcessingCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProcessingCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.ProcessingCallDelta? value)
        {
            value = ProcessingCall;
            return IsProcessingCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.ProcessingCallDelta PickProcessingCall() => ProcessingCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProcessingCall' but the value was {ToString()}.");

        /// <summary>
        /// Streaming delta for the result of a server-initiated media processing step.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.ProcessingResultDelta? ProcessingResult { get; init; }
#else
        public global::Google.Gemini.NextGen.ProcessingResultDelta? ProcessingResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ProcessingResult))]
#endif
        public bool IsProcessingResult => ProcessingResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProcessingResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.ProcessingResultDelta? value)
        {
            value = ProcessingResult;
            return IsProcessingResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.ProcessingResultDelta PickProcessingResult() => ProcessingResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProcessingResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.TextAnnotationDelta? TextAnnotation { get; init; }
#else
        public global::Google.Gemini.NextGen.TextAnnotationDelta? TextAnnotation { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TextAnnotation))]
#endif
        public bool IsTextAnnotation => TextAnnotation != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTextAnnotation(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.TextAnnotationDelta? value)
        {
            value = TextAnnotation;
            return IsTextAnnotation;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.TextAnnotationDelta PickTextAnnotation() => TextAnnotation is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TextAnnotation' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.TextDelta? Text { get; init; }
#else
        public global::Google.Gemini.NextGen.TextDelta? Text { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Text))]
#endif
        public bool IsText => Text != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickText(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.TextDelta? value)
        {
            value = Text;
            return IsText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.TextDelta PickText() => Text is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Text' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.ThoughtSignatureDelta? ThoughtSignature { get; init; }
#else
        public global::Google.Gemini.NextGen.ThoughtSignatureDelta? ThoughtSignature { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ThoughtSignature))]
#endif
        public bool IsThoughtSignature => ThoughtSignature != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickThoughtSignature(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.ThoughtSignatureDelta? value)
        {
            value = ThoughtSignature;
            return IsThoughtSignature;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.ThoughtSignatureDelta PickThoughtSignature() => ThoughtSignature is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ThoughtSignature' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.ThoughtSummaryDelta? ThoughtSummary { get; init; }
#else
        public global::Google.Gemini.NextGen.ThoughtSummaryDelta? ThoughtSummary { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ThoughtSummary))]
#endif
        public bool IsThoughtSummary => ThoughtSummary != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickThoughtSummary(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.ThoughtSummaryDelta? value)
        {
            value = ThoughtSummary;
            return IsThoughtSummary;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.ThoughtSummaryDelta PickThoughtSummary() => ThoughtSummary is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ThoughtSummary' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.ToolSearchCallDelta? ToolSearchCall { get; init; }
#else
        public global::Google.Gemini.NextGen.ToolSearchCallDelta? ToolSearchCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolSearchCall))]
#endif
        public bool IsToolSearchCall => ToolSearchCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolSearchCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.ToolSearchCallDelta? value)
        {
            value = ToolSearchCall;
            return IsToolSearchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.ToolSearchCallDelta PickToolSearchCall() => ToolSearchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearchCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.ToolSearchResultDelta? ToolSearchResult { get; init; }
#else
        public global::Google.Gemini.NextGen.ToolSearchResultDelta? ToolSearchResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolSearchResult))]
#endif
        public bool IsToolSearchResult => ToolSearchResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolSearchResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.ToolSearchResultDelta? value)
        {
            value = ToolSearchResult;
            return IsToolSearchResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.ToolSearchResultDelta PickToolSearchResult() => ToolSearchResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearchResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.URLContextCallDelta? URLContextCall { get; init; }
#else
        public global::Google.Gemini.NextGen.URLContextCallDelta? URLContextCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(URLContextCall))]
#endif
        public bool IsURLContextCall => URLContextCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickURLContextCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.URLContextCallDelta? value)
        {
            value = URLContextCall;
            return IsURLContextCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.URLContextCallDelta PickURLContextCall() => URLContextCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'URLContextCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.URLContextResultDelta? URLContextResult { get; init; }
#else
        public global::Google.Gemini.NextGen.URLContextResultDelta? URLContextResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(URLContextResult))]
#endif
        public bool IsURLContextResult => URLContextResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickURLContextResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.URLContextResultDelta? value)
        {
            value = URLContextResult;
            return IsURLContextResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.URLContextResultDelta PickURLContextResult() => URLContextResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'URLContextResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.VideoDelta? Video { get; init; }
#else
        public global::Google.Gemini.NextGen.VideoDelta? Video { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Video))]
#endif
        public bool IsVideo => Video != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVideo(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.VideoDelta? value)
        {
            value = Video;
            return IsVideo;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.VideoDelta PickVideo() => Video is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Video' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.ArgumentsDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.ArgumentsDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.ArgumentsDelta?(StepDeltaData @this) => @this.Arguments;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.ArgumentsDelta? value)
        {
            Arguments = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromArguments(global::Google.Gemini.NextGen.ArgumentsDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.AudioDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.AudioDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.AudioDelta?(StepDeltaData @this) => @this.Audio;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.AudioDelta? value)
        {
            Audio = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromAudio(global::Google.Gemini.NextGen.AudioDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.CodeExecutionCallDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.CodeExecutionCallDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.CodeExecutionCallDelta?(StepDeltaData @this) => @this.CodeExecutionCall;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.CodeExecutionCallDelta? value)
        {
            CodeExecutionCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromCodeExecutionCall(global::Google.Gemini.NextGen.CodeExecutionCallDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.CodeExecutionResultDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.CodeExecutionResultDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.CodeExecutionResultDelta?(StepDeltaData @this) => @this.CodeExecutionResult;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.CodeExecutionResultDelta? value)
        {
            CodeExecutionResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromCodeExecutionResult(global::Google.Gemini.NextGen.CodeExecutionResultDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.DocumentDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.DocumentDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.DocumentDelta?(StepDeltaData @this) => @this.Document;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.DocumentDelta? value)
        {
            Document = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromDocument(global::Google.Gemini.NextGen.DocumentDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.FileSearchCallDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.FileSearchCallDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.FileSearchCallDelta?(StepDeltaData @this) => @this.FileSearchCall;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.FileSearchCallDelta? value)
        {
            FileSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromFileSearchCall(global::Google.Gemini.NextGen.FileSearchCallDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.FileSearchResultDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.FileSearchResultDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.FileSearchResultDelta?(StepDeltaData @this) => @this.FileSearchResult;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.FileSearchResultDelta? value)
        {
            FileSearchResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromFileSearchResult(global::Google.Gemini.NextGen.FileSearchResultDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.FunctionResultDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.FunctionResultDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.FunctionResultDelta?(StepDeltaData @this) => @this.FunctionResult;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.FunctionResultDelta? value)
        {
            FunctionResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromFunctionResult(global::Google.Gemini.NextGen.FunctionResultDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.GoogleMapsCallDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.GoogleMapsCallDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.GoogleMapsCallDelta?(StepDeltaData @this) => @this.GoogleMapsCall;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.GoogleMapsCallDelta? value)
        {
            GoogleMapsCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromGoogleMapsCall(global::Google.Gemini.NextGen.GoogleMapsCallDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.GoogleMapsResultDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.GoogleMapsResultDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.GoogleMapsResultDelta?(StepDeltaData @this) => @this.GoogleMapsResult;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.GoogleMapsResultDelta? value)
        {
            GoogleMapsResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromGoogleMapsResult(global::Google.Gemini.NextGen.GoogleMapsResultDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.GoogleSearchCallDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.GoogleSearchCallDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.GoogleSearchCallDelta?(StepDeltaData @this) => @this.GoogleSearchCall;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.GoogleSearchCallDelta? value)
        {
            GoogleSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromGoogleSearchCall(global::Google.Gemini.NextGen.GoogleSearchCallDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.GoogleSearchResultDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.GoogleSearchResultDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.GoogleSearchResultDelta?(StepDeltaData @this) => @this.GoogleSearchResult;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.GoogleSearchResultDelta? value)
        {
            GoogleSearchResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromGoogleSearchResult(global::Google.Gemini.NextGen.GoogleSearchResultDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.ImageAnnotationDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.ImageAnnotationDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.ImageAnnotationDelta?(StepDeltaData @this) => @this.ImageAnnotation;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.ImageAnnotationDelta? value)
        {
            ImageAnnotation = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromImageAnnotation(global::Google.Gemini.NextGen.ImageAnnotationDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.ImageDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.ImageDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.ImageDelta?(StepDeltaData @this) => @this.Image;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.ImageDelta? value)
        {
            Image = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromImage(global::Google.Gemini.NextGen.ImageDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.McpServerToolCallDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.McpServerToolCallDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.McpServerToolCallDelta?(StepDeltaData @this) => @this.McpServerToolCall;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.McpServerToolCallDelta? value)
        {
            McpServerToolCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromMcpServerToolCall(global::Google.Gemini.NextGen.McpServerToolCallDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.McpServerToolResultDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.McpServerToolResultDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.McpServerToolResultDelta?(StepDeltaData @this) => @this.McpServerToolResult;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.McpServerToolResultDelta? value)
        {
            McpServerToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromMcpServerToolResult(global::Google.Gemini.NextGen.McpServerToolResultDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.ProcessingCallDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.ProcessingCallDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.ProcessingCallDelta?(StepDeltaData @this) => @this.ProcessingCall;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.ProcessingCallDelta? value)
        {
            ProcessingCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromProcessingCall(global::Google.Gemini.NextGen.ProcessingCallDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.ProcessingResultDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.ProcessingResultDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.ProcessingResultDelta?(StepDeltaData @this) => @this.ProcessingResult;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.ProcessingResultDelta? value)
        {
            ProcessingResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromProcessingResult(global::Google.Gemini.NextGen.ProcessingResultDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.TextAnnotationDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.TextAnnotationDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.TextAnnotationDelta?(StepDeltaData @this) => @this.TextAnnotation;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.TextAnnotationDelta? value)
        {
            TextAnnotation = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromTextAnnotation(global::Google.Gemini.NextGen.TextAnnotationDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.TextDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.TextDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.TextDelta?(StepDeltaData @this) => @this.Text;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.TextDelta? value)
        {
            Text = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromText(global::Google.Gemini.NextGen.TextDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.ThoughtSignatureDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.ThoughtSignatureDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.ThoughtSignatureDelta?(StepDeltaData @this) => @this.ThoughtSignature;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.ThoughtSignatureDelta? value)
        {
            ThoughtSignature = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromThoughtSignature(global::Google.Gemini.NextGen.ThoughtSignatureDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.ThoughtSummaryDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.ThoughtSummaryDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.ThoughtSummaryDelta?(StepDeltaData @this) => @this.ThoughtSummary;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.ThoughtSummaryDelta? value)
        {
            ThoughtSummary = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromThoughtSummary(global::Google.Gemini.NextGen.ThoughtSummaryDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.ToolSearchCallDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.ToolSearchCallDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.ToolSearchCallDelta?(StepDeltaData @this) => @this.ToolSearchCall;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.ToolSearchCallDelta? value)
        {
            ToolSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromToolSearchCall(global::Google.Gemini.NextGen.ToolSearchCallDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.ToolSearchResultDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.ToolSearchResultDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.ToolSearchResultDelta?(StepDeltaData @this) => @this.ToolSearchResult;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.ToolSearchResultDelta? value)
        {
            ToolSearchResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromToolSearchResult(global::Google.Gemini.NextGen.ToolSearchResultDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.URLContextCallDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.URLContextCallDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.URLContextCallDelta?(StepDeltaData @this) => @this.URLContextCall;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.URLContextCallDelta? value)
        {
            URLContextCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromURLContextCall(global::Google.Gemini.NextGen.URLContextCallDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.URLContextResultDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.URLContextResultDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.URLContextResultDelta?(StepDeltaData @this) => @this.URLContextResult;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.URLContextResultDelta? value)
        {
            URLContextResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromURLContextResult(global::Google.Gemini.NextGen.URLContextResultDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StepDeltaData(global::Google.Gemini.NextGen.VideoDelta value) => new StepDeltaData((global::Google.Gemini.NextGen.VideoDelta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.VideoDelta?(StepDeltaData @this) => @this.Video;

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(global::Google.Gemini.NextGen.VideoDelta? value)
        {
            Video = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StepDeltaData FromVideo(global::Google.Gemini.NextGen.VideoDelta? value) => new StepDeltaData(value);

        /// <summary>
        ///
        /// </summary>
        public StepDeltaData(
            global::Google.Gemini.NextGen.ArgumentsDelta? arguments,
            global::Google.Gemini.NextGen.AudioDelta? audio,
            global::Google.Gemini.NextGen.CodeExecutionCallDelta? codeExecutionCall,
            global::Google.Gemini.NextGen.CodeExecutionResultDelta? codeExecutionResult,
            global::Google.Gemini.NextGen.DocumentDelta? document,
            global::Google.Gemini.NextGen.FileSearchCallDelta? fileSearchCall,
            global::Google.Gemini.NextGen.FileSearchResultDelta? fileSearchResult,
            global::Google.Gemini.NextGen.FunctionResultDelta? functionResult,
            global::Google.Gemini.NextGen.GoogleMapsCallDelta? googleMapsCall,
            global::Google.Gemini.NextGen.GoogleMapsResultDelta? googleMapsResult,
            global::Google.Gemini.NextGen.GoogleSearchCallDelta? googleSearchCall,
            global::Google.Gemini.NextGen.GoogleSearchResultDelta? googleSearchResult,
            global::Google.Gemini.NextGen.ImageAnnotationDelta? imageAnnotation,
            global::Google.Gemini.NextGen.ImageDelta? image,
            global::Google.Gemini.NextGen.McpServerToolCallDelta? mcpServerToolCall,
            global::Google.Gemini.NextGen.McpServerToolResultDelta? mcpServerToolResult,
            global::Google.Gemini.NextGen.ProcessingCallDelta? processingCall,
            global::Google.Gemini.NextGen.ProcessingResultDelta? processingResult,
            global::Google.Gemini.NextGen.TextAnnotationDelta? textAnnotation,
            global::Google.Gemini.NextGen.TextDelta? text,
            global::Google.Gemini.NextGen.ThoughtSignatureDelta? thoughtSignature,
            global::Google.Gemini.NextGen.ThoughtSummaryDelta? thoughtSummary,
            global::Google.Gemini.NextGen.ToolSearchCallDelta? toolSearchCall,
            global::Google.Gemini.NextGen.ToolSearchResultDelta? toolSearchResult,
            global::Google.Gemini.NextGen.URLContextCallDelta? uRLContextCall,
            global::Google.Gemini.NextGen.URLContextResultDelta? uRLContextResult,
            global::Google.Gemini.NextGen.VideoDelta? video
            )
        {
            Arguments = arguments;
            Audio = audio;
            CodeExecutionCall = codeExecutionCall;
            CodeExecutionResult = codeExecutionResult;
            Document = document;
            FileSearchCall = fileSearchCall;
            FileSearchResult = fileSearchResult;
            FunctionResult = functionResult;
            GoogleMapsCall = googleMapsCall;
            GoogleMapsResult = googleMapsResult;
            GoogleSearchCall = googleSearchCall;
            GoogleSearchResult = googleSearchResult;
            ImageAnnotation = imageAnnotation;
            Image = image;
            McpServerToolCall = mcpServerToolCall;
            McpServerToolResult = mcpServerToolResult;
            ProcessingCall = processingCall;
            ProcessingResult = processingResult;
            TextAnnotation = textAnnotation;
            Text = text;
            ThoughtSignature = thoughtSignature;
            ThoughtSummary = thoughtSummary;
            ToolSearchCall = toolSearchCall;
            ToolSearchResult = toolSearchResult;
            URLContextCall = uRLContextCall;
            URLContextResult = uRLContextResult;
            Video = video;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Video as object ??
            URLContextResult as object ??
            URLContextCall as object ??
            ToolSearchResult as object ??
            ToolSearchCall as object ??
            ThoughtSummary as object ??
            ThoughtSignature as object ??
            Text as object ??
            TextAnnotation as object ??
            ProcessingResult as object ??
            ProcessingCall as object ??
            McpServerToolResult as object ??
            McpServerToolCall as object ??
            Image as object ??
            ImageAnnotation as object ??
            GoogleSearchResult as object ??
            GoogleSearchCall as object ??
            GoogleMapsResult as object ??
            GoogleMapsCall as object ??
            FunctionResult as object ??
            FileSearchResult as object ??
            FileSearchCall as object ??
            Document as object ??
            CodeExecutionResult as object ??
            CodeExecutionCall as object ??
            Audio as object ??
            Arguments as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Arguments?.ToString() ??
            Audio?.ToString() ??
            CodeExecutionCall?.ToString() ??
            CodeExecutionResult?.ToString() ??
            Document?.ToString() ??
            FileSearchCall?.ToString() ??
            FileSearchResult?.ToString() ??
            FunctionResult?.ToString() ??
            GoogleMapsCall?.ToString() ??
            GoogleMapsResult?.ToString() ??
            GoogleSearchCall?.ToString() ??
            GoogleSearchResult?.ToString() ??
            ImageAnnotation?.ToString() ??
            Image?.ToString() ??
            McpServerToolCall?.ToString() ??
            McpServerToolResult?.ToString() ??
            ProcessingCall?.ToString() ??
            ProcessingResult?.ToString() ??
            TextAnnotation?.ToString() ??
            Text?.ToString() ??
            ThoughtSignature?.ToString() ??
            ThoughtSummary?.ToString() ??
            ToolSearchCall?.ToString() ??
            ToolSearchResult?.ToString() ??
            URLContextCall?.ToString() ??
            URLContextResult?.ToString() ??
            Video?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && IsURLContextCall && !IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && IsURLContextResult && !IsVideo || !IsArguments && !IsAudio && !IsCodeExecutionCall && !IsCodeExecutionResult && !IsDocument && !IsFileSearchCall && !IsFileSearchResult && !IsFunctionResult && !IsGoogleMapsCall && !IsGoogleMapsResult && !IsGoogleSearchCall && !IsGoogleSearchResult && !IsImageAnnotation && !IsImage && !IsMcpServerToolCall && !IsMcpServerToolResult && !IsProcessingCall && !IsProcessingResult && !IsTextAnnotation && !IsText && !IsThoughtSignature && !IsThoughtSummary && !IsToolSearchCall && !IsToolSearchResult && !IsURLContextCall && !IsURLContextResult && IsVideo;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Google.Gemini.NextGen.ArgumentsDelta, TResult>? arguments = null,
            global::System.Func<global::Google.Gemini.NextGen.AudioDelta, TResult>? audio = null,
            global::System.Func<global::Google.Gemini.NextGen.CodeExecutionCallDelta, TResult>? codeExecutionCall = null,
            global::System.Func<global::Google.Gemini.NextGen.CodeExecutionResultDelta, TResult>? codeExecutionResult = null,
            global::System.Func<global::Google.Gemini.NextGen.DocumentDelta, TResult>? document = null,
            global::System.Func<global::Google.Gemini.NextGen.FileSearchCallDelta, TResult>? fileSearchCall = null,
            global::System.Func<global::Google.Gemini.NextGen.FileSearchResultDelta, TResult>? fileSearchResult = null,
            global::System.Func<global::Google.Gemini.NextGen.FunctionResultDelta, TResult>? functionResult = null,
            global::System.Func<global::Google.Gemini.NextGen.GoogleMapsCallDelta, TResult>? googleMapsCall = null,
            global::System.Func<global::Google.Gemini.NextGen.GoogleMapsResultDelta, TResult>? googleMapsResult = null,
            global::System.Func<global::Google.Gemini.NextGen.GoogleSearchCallDelta, TResult>? googleSearchCall = null,
            global::System.Func<global::Google.Gemini.NextGen.GoogleSearchResultDelta, TResult>? googleSearchResult = null,
            global::System.Func<global::Google.Gemini.NextGen.ImageAnnotationDelta, TResult>? imageAnnotation = null,
            global::System.Func<global::Google.Gemini.NextGen.ImageDelta, TResult>? image = null,
            global::System.Func<global::Google.Gemini.NextGen.McpServerToolCallDelta, TResult>? mcpServerToolCall = null,
            global::System.Func<global::Google.Gemini.NextGen.McpServerToolResultDelta, TResult>? mcpServerToolResult = null,
            global::System.Func<global::Google.Gemini.NextGen.ProcessingCallDelta, TResult>? processingCall = null,
            global::System.Func<global::Google.Gemini.NextGen.ProcessingResultDelta, TResult>? processingResult = null,
            global::System.Func<global::Google.Gemini.NextGen.TextAnnotationDelta, TResult>? textAnnotation = null,
            global::System.Func<global::Google.Gemini.NextGen.TextDelta, TResult>? text = null,
            global::System.Func<global::Google.Gemini.NextGen.ThoughtSignatureDelta, TResult>? thoughtSignature = null,
            global::System.Func<global::Google.Gemini.NextGen.ThoughtSummaryDelta, TResult>? thoughtSummary = null,
            global::System.Func<global::Google.Gemini.NextGen.ToolSearchCallDelta, TResult>? toolSearchCall = null,
            global::System.Func<global::Google.Gemini.NextGen.ToolSearchResultDelta, TResult>? toolSearchResult = null,
            global::System.Func<global::Google.Gemini.NextGen.URLContextCallDelta, TResult>? uRLContextCall = null,
            global::System.Func<global::Google.Gemini.NextGen.URLContextResultDelta, TResult>? uRLContextResult = null,
            global::System.Func<global::Google.Gemini.NextGen.VideoDelta, TResult>? video = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Arguments is { } __value0 && arguments != null)
            {
                return arguments(__value0);
            }
            else if (Audio is { } __value1 && audio != null)
            {
                return audio(__value1);
            }
            else if (CodeExecutionCall is { } __value2 && codeExecutionCall != null)
            {
                return codeExecutionCall(__value2);
            }
            else if (CodeExecutionResult is { } __value3 && codeExecutionResult != null)
            {
                return codeExecutionResult(__value3);
            }
            else if (Document is { } __value4 && document != null)
            {
                return document(__value4);
            }
            else if (FileSearchCall is { } __value5 && fileSearchCall != null)
            {
                return fileSearchCall(__value5);
            }
            else if (FileSearchResult is { } __value6 && fileSearchResult != null)
            {
                return fileSearchResult(__value6);
            }
            else if (FunctionResult is { } __value7 && functionResult != null)
            {
                return functionResult(__value7);
            }
            else if (GoogleMapsCall is { } __value8 && googleMapsCall != null)
            {
                return googleMapsCall(__value8);
            }
            else if (GoogleMapsResult is { } __value9 && googleMapsResult != null)
            {
                return googleMapsResult(__value9);
            }
            else if (GoogleSearchCall is { } __value10 && googleSearchCall != null)
            {
                return googleSearchCall(__value10);
            }
            else if (GoogleSearchResult is { } __value11 && googleSearchResult != null)
            {
                return googleSearchResult(__value11);
            }
            else if (ImageAnnotation is { } __value12 && imageAnnotation != null)
            {
                return imageAnnotation(__value12);
            }
            else if (Image is { } __value13 && image != null)
            {
                return image(__value13);
            }
            else if (McpServerToolCall is { } __value14 && mcpServerToolCall != null)
            {
                return mcpServerToolCall(__value14);
            }
            else if (McpServerToolResult is { } __value15 && mcpServerToolResult != null)
            {
                return mcpServerToolResult(__value15);
            }
            else if (ProcessingCall is { } __value16 && processingCall != null)
            {
                return processingCall(__value16);
            }
            else if (ProcessingResult is { } __value17 && processingResult != null)
            {
                return processingResult(__value17);
            }
            else if (TextAnnotation is { } __value18 && textAnnotation != null)
            {
                return textAnnotation(__value18);
            }
            else if (Text is { } __value19 && text != null)
            {
                return text(__value19);
            }
            else if (ThoughtSignature is { } __value20 && thoughtSignature != null)
            {
                return thoughtSignature(__value20);
            }
            else if (ThoughtSummary is { } __value21 && thoughtSummary != null)
            {
                return thoughtSummary(__value21);
            }
            else if (ToolSearchCall is { } __value22 && toolSearchCall != null)
            {
                return toolSearchCall(__value22);
            }
            else if (ToolSearchResult is { } __value23 && toolSearchResult != null)
            {
                return toolSearchResult(__value23);
            }
            else if (URLContextCall is { } __value24 && uRLContextCall != null)
            {
                return uRLContextCall(__value24);
            }
            else if (URLContextResult is { } __value25 && uRLContextResult != null)
            {
                return uRLContextResult(__value25);
            }
            else if (Video is { } __value26 && video != null)
            {
                return video(__value26);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Google.Gemini.NextGen.ArgumentsDelta>? arguments = null,

            global::System.Action<global::Google.Gemini.NextGen.AudioDelta>? audio = null,

            global::System.Action<global::Google.Gemini.NextGen.CodeExecutionCallDelta>? codeExecutionCall = null,

            global::System.Action<global::Google.Gemini.NextGen.CodeExecutionResultDelta>? codeExecutionResult = null,

            global::System.Action<global::Google.Gemini.NextGen.DocumentDelta>? document = null,

            global::System.Action<global::Google.Gemini.NextGen.FileSearchCallDelta>? fileSearchCall = null,

            global::System.Action<global::Google.Gemini.NextGen.FileSearchResultDelta>? fileSearchResult = null,

            global::System.Action<global::Google.Gemini.NextGen.FunctionResultDelta>? functionResult = null,

            global::System.Action<global::Google.Gemini.NextGen.GoogleMapsCallDelta>? googleMapsCall = null,

            global::System.Action<global::Google.Gemini.NextGen.GoogleMapsResultDelta>? googleMapsResult = null,

            global::System.Action<global::Google.Gemini.NextGen.GoogleSearchCallDelta>? googleSearchCall = null,

            global::System.Action<global::Google.Gemini.NextGen.GoogleSearchResultDelta>? googleSearchResult = null,

            global::System.Action<global::Google.Gemini.NextGen.ImageAnnotationDelta>? imageAnnotation = null,

            global::System.Action<global::Google.Gemini.NextGen.ImageDelta>? image = null,

            global::System.Action<global::Google.Gemini.NextGen.McpServerToolCallDelta>? mcpServerToolCall = null,

            global::System.Action<global::Google.Gemini.NextGen.McpServerToolResultDelta>? mcpServerToolResult = null,

            global::System.Action<global::Google.Gemini.NextGen.ProcessingCallDelta>? processingCall = null,

            global::System.Action<global::Google.Gemini.NextGen.ProcessingResultDelta>? processingResult = null,

            global::System.Action<global::Google.Gemini.NextGen.TextAnnotationDelta>? textAnnotation = null,

            global::System.Action<global::Google.Gemini.NextGen.TextDelta>? text = null,

            global::System.Action<global::Google.Gemini.NextGen.ThoughtSignatureDelta>? thoughtSignature = null,

            global::System.Action<global::Google.Gemini.NextGen.ThoughtSummaryDelta>? thoughtSummary = null,

            global::System.Action<global::Google.Gemini.NextGen.ToolSearchCallDelta>? toolSearchCall = null,

            global::System.Action<global::Google.Gemini.NextGen.ToolSearchResultDelta>? toolSearchResult = null,

            global::System.Action<global::Google.Gemini.NextGen.URLContextCallDelta>? uRLContextCall = null,

            global::System.Action<global::Google.Gemini.NextGen.URLContextResultDelta>? uRLContextResult = null,

            global::System.Action<global::Google.Gemini.NextGen.VideoDelta>? video = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Arguments is { } __value0)
            {
                arguments?.Invoke(__value0);
            }
            else if (Audio is { } __value1)
            {
                audio?.Invoke(__value1);
            }
            else if (CodeExecutionCall is { } __value2)
            {
                codeExecutionCall?.Invoke(__value2);
            }
            else if (CodeExecutionResult is { } __value3)
            {
                codeExecutionResult?.Invoke(__value3);
            }
            else if (Document is { } __value4)
            {
                document?.Invoke(__value4);
            }
            else if (FileSearchCall is { } __value5)
            {
                fileSearchCall?.Invoke(__value5);
            }
            else if (FileSearchResult is { } __value6)
            {
                fileSearchResult?.Invoke(__value6);
            }
            else if (FunctionResult is { } __value7)
            {
                functionResult?.Invoke(__value7);
            }
            else if (GoogleMapsCall is { } __value8)
            {
                googleMapsCall?.Invoke(__value8);
            }
            else if (GoogleMapsResult is { } __value9)
            {
                googleMapsResult?.Invoke(__value9);
            }
            else if (GoogleSearchCall is { } __value10)
            {
                googleSearchCall?.Invoke(__value10);
            }
            else if (GoogleSearchResult is { } __value11)
            {
                googleSearchResult?.Invoke(__value11);
            }
            else if (ImageAnnotation is { } __value12)
            {
                imageAnnotation?.Invoke(__value12);
            }
            else if (Image is { } __value13)
            {
                image?.Invoke(__value13);
            }
            else if (McpServerToolCall is { } __value14)
            {
                mcpServerToolCall?.Invoke(__value14);
            }
            else if (McpServerToolResult is { } __value15)
            {
                mcpServerToolResult?.Invoke(__value15);
            }
            else if (ProcessingCall is { } __value16)
            {
                processingCall?.Invoke(__value16);
            }
            else if (ProcessingResult is { } __value17)
            {
                processingResult?.Invoke(__value17);
            }
            else if (TextAnnotation is { } __value18)
            {
                textAnnotation?.Invoke(__value18);
            }
            else if (Text is { } __value19)
            {
                text?.Invoke(__value19);
            }
            else if (ThoughtSignature is { } __value20)
            {
                thoughtSignature?.Invoke(__value20);
            }
            else if (ThoughtSummary is { } __value21)
            {
                thoughtSummary?.Invoke(__value21);
            }
            else if (ToolSearchCall is { } __value22)
            {
                toolSearchCall?.Invoke(__value22);
            }
            else if (ToolSearchResult is { } __value23)
            {
                toolSearchResult?.Invoke(__value23);
            }
            else if (URLContextCall is { } __value24)
            {
                uRLContextCall?.Invoke(__value24);
            }
            else if (URLContextResult is { } __value25)
            {
                uRLContextResult?.Invoke(__value25);
            }
            else if (Video is { } __value26)
            {
                video?.Invoke(__value26);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Google.Gemini.NextGen.ArgumentsDelta>? arguments = null,
            global::System.Action<global::Google.Gemini.NextGen.AudioDelta>? audio = null,
            global::System.Action<global::Google.Gemini.NextGen.CodeExecutionCallDelta>? codeExecutionCall = null,
            global::System.Action<global::Google.Gemini.NextGen.CodeExecutionResultDelta>? codeExecutionResult = null,
            global::System.Action<global::Google.Gemini.NextGen.DocumentDelta>? document = null,
            global::System.Action<global::Google.Gemini.NextGen.FileSearchCallDelta>? fileSearchCall = null,
            global::System.Action<global::Google.Gemini.NextGen.FileSearchResultDelta>? fileSearchResult = null,
            global::System.Action<global::Google.Gemini.NextGen.FunctionResultDelta>? functionResult = null,
            global::System.Action<global::Google.Gemini.NextGen.GoogleMapsCallDelta>? googleMapsCall = null,
            global::System.Action<global::Google.Gemini.NextGen.GoogleMapsResultDelta>? googleMapsResult = null,
            global::System.Action<global::Google.Gemini.NextGen.GoogleSearchCallDelta>? googleSearchCall = null,
            global::System.Action<global::Google.Gemini.NextGen.GoogleSearchResultDelta>? googleSearchResult = null,
            global::System.Action<global::Google.Gemini.NextGen.ImageAnnotationDelta>? imageAnnotation = null,
            global::System.Action<global::Google.Gemini.NextGen.ImageDelta>? image = null,
            global::System.Action<global::Google.Gemini.NextGen.McpServerToolCallDelta>? mcpServerToolCall = null,
            global::System.Action<global::Google.Gemini.NextGen.McpServerToolResultDelta>? mcpServerToolResult = null,
            global::System.Action<global::Google.Gemini.NextGen.ProcessingCallDelta>? processingCall = null,
            global::System.Action<global::Google.Gemini.NextGen.ProcessingResultDelta>? processingResult = null,
            global::System.Action<global::Google.Gemini.NextGen.TextAnnotationDelta>? textAnnotation = null,
            global::System.Action<global::Google.Gemini.NextGen.TextDelta>? text = null,
            global::System.Action<global::Google.Gemini.NextGen.ThoughtSignatureDelta>? thoughtSignature = null,
            global::System.Action<global::Google.Gemini.NextGen.ThoughtSummaryDelta>? thoughtSummary = null,
            global::System.Action<global::Google.Gemini.NextGen.ToolSearchCallDelta>? toolSearchCall = null,
            global::System.Action<global::Google.Gemini.NextGen.ToolSearchResultDelta>? toolSearchResult = null,
            global::System.Action<global::Google.Gemini.NextGen.URLContextCallDelta>? uRLContextCall = null,
            global::System.Action<global::Google.Gemini.NextGen.URLContextResultDelta>? uRLContextResult = null,
            global::System.Action<global::Google.Gemini.NextGen.VideoDelta>? video = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Arguments is { } __value0)
            {
                arguments?.Invoke(__value0);
            }
            else if (Audio is { } __value1)
            {
                audio?.Invoke(__value1);
            }
            else if (CodeExecutionCall is { } __value2)
            {
                codeExecutionCall?.Invoke(__value2);
            }
            else if (CodeExecutionResult is { } __value3)
            {
                codeExecutionResult?.Invoke(__value3);
            }
            else if (Document is { } __value4)
            {
                document?.Invoke(__value4);
            }
            else if (FileSearchCall is { } __value5)
            {
                fileSearchCall?.Invoke(__value5);
            }
            else if (FileSearchResult is { } __value6)
            {
                fileSearchResult?.Invoke(__value6);
            }
            else if (FunctionResult is { } __value7)
            {
                functionResult?.Invoke(__value7);
            }
            else if (GoogleMapsCall is { } __value8)
            {
                googleMapsCall?.Invoke(__value8);
            }
            else if (GoogleMapsResult is { } __value9)
            {
                googleMapsResult?.Invoke(__value9);
            }
            else if (GoogleSearchCall is { } __value10)
            {
                googleSearchCall?.Invoke(__value10);
            }
            else if (GoogleSearchResult is { } __value11)
            {
                googleSearchResult?.Invoke(__value11);
            }
            else if (ImageAnnotation is { } __value12)
            {
                imageAnnotation?.Invoke(__value12);
            }
            else if (Image is { } __value13)
            {
                image?.Invoke(__value13);
            }
            else if (McpServerToolCall is { } __value14)
            {
                mcpServerToolCall?.Invoke(__value14);
            }
            else if (McpServerToolResult is { } __value15)
            {
                mcpServerToolResult?.Invoke(__value15);
            }
            else if (ProcessingCall is { } __value16)
            {
                processingCall?.Invoke(__value16);
            }
            else if (ProcessingResult is { } __value17)
            {
                processingResult?.Invoke(__value17);
            }
            else if (TextAnnotation is { } __value18)
            {
                textAnnotation?.Invoke(__value18);
            }
            else if (Text is { } __value19)
            {
                text?.Invoke(__value19);
            }
            else if (ThoughtSignature is { } __value20)
            {
                thoughtSignature?.Invoke(__value20);
            }
            else if (ThoughtSummary is { } __value21)
            {
                thoughtSummary?.Invoke(__value21);
            }
            else if (ToolSearchCall is { } __value22)
            {
                toolSearchCall?.Invoke(__value22);
            }
            else if (ToolSearchResult is { } __value23)
            {
                toolSearchResult?.Invoke(__value23);
            }
            else if (URLContextCall is { } __value24)
            {
                uRLContextCall?.Invoke(__value24);
            }
            else if (URLContextResult is { } __value25)
            {
                uRLContextResult?.Invoke(__value25);
            }
            else if (Video is { } __value26)
            {
                video?.Invoke(__value26);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Arguments,
                typeof(global::Google.Gemini.NextGen.ArgumentsDelta),
                Audio,
                typeof(global::Google.Gemini.NextGen.AudioDelta),
                CodeExecutionCall,
                typeof(global::Google.Gemini.NextGen.CodeExecutionCallDelta),
                CodeExecutionResult,
                typeof(global::Google.Gemini.NextGen.CodeExecutionResultDelta),
                Document,
                typeof(global::Google.Gemini.NextGen.DocumentDelta),
                FileSearchCall,
                typeof(global::Google.Gemini.NextGen.FileSearchCallDelta),
                FileSearchResult,
                typeof(global::Google.Gemini.NextGen.FileSearchResultDelta),
                FunctionResult,
                typeof(global::Google.Gemini.NextGen.FunctionResultDelta),
                GoogleMapsCall,
                typeof(global::Google.Gemini.NextGen.GoogleMapsCallDelta),
                GoogleMapsResult,
                typeof(global::Google.Gemini.NextGen.GoogleMapsResultDelta),
                GoogleSearchCall,
                typeof(global::Google.Gemini.NextGen.GoogleSearchCallDelta),
                GoogleSearchResult,
                typeof(global::Google.Gemini.NextGen.GoogleSearchResultDelta),
                ImageAnnotation,
                typeof(global::Google.Gemini.NextGen.ImageAnnotationDelta),
                Image,
                typeof(global::Google.Gemini.NextGen.ImageDelta),
                McpServerToolCall,
                typeof(global::Google.Gemini.NextGen.McpServerToolCallDelta),
                McpServerToolResult,
                typeof(global::Google.Gemini.NextGen.McpServerToolResultDelta),
                ProcessingCall,
                typeof(global::Google.Gemini.NextGen.ProcessingCallDelta),
                ProcessingResult,
                typeof(global::Google.Gemini.NextGen.ProcessingResultDelta),
                TextAnnotation,
                typeof(global::Google.Gemini.NextGen.TextAnnotationDelta),
                Text,
                typeof(global::Google.Gemini.NextGen.TextDelta),
                ThoughtSignature,
                typeof(global::Google.Gemini.NextGen.ThoughtSignatureDelta),
                ThoughtSummary,
                typeof(global::Google.Gemini.NextGen.ThoughtSummaryDelta),
                ToolSearchCall,
                typeof(global::Google.Gemini.NextGen.ToolSearchCallDelta),
                ToolSearchResult,
                typeof(global::Google.Gemini.NextGen.ToolSearchResultDelta),
                URLContextCall,
                typeof(global::Google.Gemini.NextGen.URLContextCallDelta),
                URLContextResult,
                typeof(global::Google.Gemini.NextGen.URLContextResultDelta),
                Video,
                typeof(global::Google.Gemini.NextGen.VideoDelta),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(StepDeltaData other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.ArgumentsDelta?>.Default.Equals(Arguments, other.Arguments) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.AudioDelta?>.Default.Equals(Audio, other.Audio) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.CodeExecutionCallDelta?>.Default.Equals(CodeExecutionCall, other.CodeExecutionCall) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.CodeExecutionResultDelta?>.Default.Equals(CodeExecutionResult, other.CodeExecutionResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.DocumentDelta?>.Default.Equals(Document, other.Document) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.FileSearchCallDelta?>.Default.Equals(FileSearchCall, other.FileSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.FileSearchResultDelta?>.Default.Equals(FileSearchResult, other.FileSearchResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.FunctionResultDelta?>.Default.Equals(FunctionResult, other.FunctionResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.GoogleMapsCallDelta?>.Default.Equals(GoogleMapsCall, other.GoogleMapsCall) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.GoogleMapsResultDelta?>.Default.Equals(GoogleMapsResult, other.GoogleMapsResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.GoogleSearchCallDelta?>.Default.Equals(GoogleSearchCall, other.GoogleSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.GoogleSearchResultDelta?>.Default.Equals(GoogleSearchResult, other.GoogleSearchResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.ImageAnnotationDelta?>.Default.Equals(ImageAnnotation, other.ImageAnnotation) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.ImageDelta?>.Default.Equals(Image, other.Image) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.McpServerToolCallDelta?>.Default.Equals(McpServerToolCall, other.McpServerToolCall) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.McpServerToolResultDelta?>.Default.Equals(McpServerToolResult, other.McpServerToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.ProcessingCallDelta?>.Default.Equals(ProcessingCall, other.ProcessingCall) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.ProcessingResultDelta?>.Default.Equals(ProcessingResult, other.ProcessingResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.TextAnnotationDelta?>.Default.Equals(TextAnnotation, other.TextAnnotation) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.TextDelta?>.Default.Equals(Text, other.Text) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.ThoughtSignatureDelta?>.Default.Equals(ThoughtSignature, other.ThoughtSignature) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.ThoughtSummaryDelta?>.Default.Equals(ThoughtSummary, other.ThoughtSummary) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.ToolSearchCallDelta?>.Default.Equals(ToolSearchCall, other.ToolSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.ToolSearchResultDelta?>.Default.Equals(ToolSearchResult, other.ToolSearchResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.URLContextCallDelta?>.Default.Equals(URLContextCall, other.URLContextCall) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.URLContextResultDelta?>.Default.Equals(URLContextResult, other.URLContextResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.VideoDelta?>.Default.Equals(Video, other.Video)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(StepDeltaData obj1, StepDeltaData obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<StepDeltaData>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(StepDeltaData obj1, StepDeltaData obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is StepDeltaData o && Equals(o);
        }
    }
}
