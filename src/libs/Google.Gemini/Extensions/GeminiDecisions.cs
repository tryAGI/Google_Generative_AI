#nullable enable

namespace Google.Gemini.NextGen;

/// <summary>Model IDs accepted by the Gemini Decisions API. The request takes any string, so newer IDs work too.</summary>
public static class GeminiDecisionModels
{
    /// <summary>Gemini Decision 2. Noul answers use the full 0 to 1 range.</summary>
    public const string Decision2 = "gemini-decision-2";

    /// <summary>Gemini Decision 1. Thresholds tuned on it need recalibration for Decision 2.</summary>
    public const string Decision1 = "gemini-decision-1";
}

/// <summary>Creates the inputs that a decision is made about: text, images, audio, video and documents.</summary>
public static class DecisionInputs
{
    /// <summary>Text evidence.</summary>
    public static DecisionInputContent Text(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        return new TextContent { Type = "text", Text = text };
    }

    /// <summary>An inline image. Raise <paramref name="resolution"/> to read small print.</summary>
    public static DecisionInputContent Image(
        byte[] data, ImageContentMimeType mimeType, MediaResolution? resolution = null) =>
        new ImageContent { Type = "image", Data = Require(data), MimeType = mimeType, Resolution = resolution };

    /// <summary>An image from the Files API or a public HTTPS URL.</summary>
    public static DecisionInputContent Image(
        Uri uri, ImageContentMimeType? mimeType = null, MediaResolution? resolution = null) =>
        new ImageContent { Type = "image", Uri = Require(uri), MimeType = mimeType, Resolution = resolution };

    /// <summary>Inline audio. The model hears it directly, so tone and pacing can be judged without a transcript.</summary>
    public static DecisionInputContent Audio(byte[] data, AudioContentMimeType mimeType) =>
        new AudioContent { Type = "audio", Data = Require(data), MimeType = mimeType };

    /// <summary>Audio from the Files API or a public HTTPS URL.</summary>
    public static DecisionInputContent Audio(Uri uri, AudioContentMimeType? mimeType = null) =>
        new AudioContent { Type = "audio", Uri = Require(uri), MimeType = mimeType };

    /// <summary>An inline video. The API does not accept <see cref="MediaResolution.UltraHigh"/> for video.</summary>
    public static DecisionInputContent Video(
        byte[] data, VideoContentMimeType mimeType, MediaResolution? resolution = null) =>
        new VideoContent
        {
            Type = "video", Data = Require(data), MimeType = mimeType, Resolution = RequireUpToHigh(resolution),
        };

    /// <summary>A video from the Files API, YouTube or a public HTTPS URL.</summary>
    public static DecisionInputContent Video(
        Uri uri, VideoContentMimeType? mimeType = null, MediaResolution? resolution = null) =>
        new VideoContent
        {
            Type = "video", Uri = Require(uri), MimeType = mimeType, Resolution = RequireUpToHigh(resolution),
        };

    /// <summary>An inline PDF. The API does not accept <see cref="MediaResolution.UltraHigh"/> for documents.</summary>
    public static DecisionInputContent Pdf(byte[] data, MediaResolution? resolution = null) =>
        new DocumentContent
        {
            Type = "document", Data = Require(data), MimeType = DocumentContentMimeType.ApplicationPdf,
            Resolution = RequireUpToHigh(resolution),
        };

    /// <summary>A PDF from the Files API or a public HTTPS URL.</summary>
    public static DecisionInputContent Pdf(Uri uri, MediaResolution? resolution = null) =>
        new DocumentContent
        {
            Type = "document", Uri = Require(uri), MimeType = DocumentContentMimeType.ApplicationPdf,
            Resolution = RequireUpToHigh(resolution),
        };

    /// <summary>Reads a local image, audio, video or PDF file, choosing the input type from its extension.</summary>
    public static async Task<DecisionInputContent> FromFileAsync(
        string path, MediaResolution? resolution = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        Func<byte[], DecisionInputContent> create = Path.GetExtension(path).ToUpperInvariant() switch
        {
            ".PNG" => data => Image(data, ImageContentMimeType.ImagePng, resolution),
            ".JPG" or ".JPEG" => data => Image(data, ImageContentMimeType.ImageJpeg, resolution),
            ".WEBP" => data => Image(data, ImageContentMimeType.ImageWebp, resolution),
            ".HEIC" => data => Image(data, ImageContentMimeType.ImageHeic, resolution),
            ".HEIF" => data => Image(data, ImageContentMimeType.ImageHeif, resolution),
            ".WAV" => data => Audio(data, AudioContentMimeType.AudioWav),
            ".MP3" => data => Audio(data, AudioContentMimeType.AudioMp3),
            ".M4A" => data => Audio(data, AudioContentMimeType.AudioM4a),
            ".AAC" => data => Audio(data, AudioContentMimeType.AudioAac),
            ".FLAC" => data => Audio(data, AudioContentMimeType.AudioFlac),
            ".OGG" => data => Audio(data, AudioContentMimeType.AudioOgg),
            ".OPUS" => data => Audio(data, AudioContentMimeType.AudioOpus),
            ".MP4" => data => Video(data, VideoContentMimeType.VideoMp4, resolution),
            ".MOV" => data => Video(data, VideoContentMimeType.VideoMov, resolution),
            ".WEBM" => data => Video(data, VideoContentMimeType.VideoWebm, resolution),
            ".PDF" => data => Pdf(data, resolution),
            var extension => throw new NotSupportedException(
                $"No decision input type is known for '{extension}'. Create the content explicitly."),
        };

        return create(await System.IO.File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false));
    }

    private static byte[] Require(byte[] data)
    {
        ArgumentNullException.ThrowIfNull(data);
        return data.Length > 0 ? data : throw new ArgumentException("Media must not be empty.", nameof(data));
    }

    private static string Require(Uri uri)
    {
        ArgumentNullException.ThrowIfNull(uri);
        return uri.IsAbsoluteUri ? uri.AbsoluteUri : throw new ArgumentException("A media URI must be absolute.", nameof(uri));
    }

    private static MediaResolution? RequireUpToHigh(MediaResolution? resolution) =>
        resolution == MediaResolution.UltraHigh
            ? throw new ArgumentOutOfRangeException(nameof(resolution), "Ultra-high resolution is available for images only.")
            : resolution;
}

/// <summary>Creates the typed questions of a decision request.</summary>
public static class DecisionQuestions
{
    private const int MaxCriteria = 255;

    /// <summary>A yes/no question answered with a probability from 0 to 1.</summary>
    public static Question Noul(string instructions, string? whenTrue = null, string? whenFalse = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instructions);
        return new NoulQuestion
        {
            Type = "noul",
            Instructions = instructions,
            NoulCriteria = whenTrue is null && whenFalse is null
                ? null
                : new NoulCriteria { TrueDescription = whenTrue, FalseDescription = whenFalse },
        };
    }

    /// <summary>Picks one of 2 to 255 named options. Keys are returned; values say when each option applies.</summary>
    public static Question Choice(string instructions, IReadOnlyDictionary<string, string> options)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instructions);
        ArgumentNullException.ThrowIfNull(options);
        RequireCount(options.Count, nameof(options));
        return new ChoiceQuestion
        {
            Type = "choice", Instructions = instructions, Criteria = new Dictionary<string, string>(options),
        };
    }

    /// <summary>Rates the input on 2 to 255 ordered levels, lowest first.</summary>
    public static Question Score(string instructions, params string[] levels)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instructions);
        ArgumentNullException.ThrowIfNull(levels);
        RequireCount(levels.Length, nameof(levels));
        return new ScoreQuestion { Type = "score", Instructions = instructions, Criteria = [.. levels] };
    }

    private static void RequireCount(int count, string name)
    {
        if (count is < 2 or > MaxCriteria)
        {
            throw new ArgumentException($"A question needs 2 to {MaxCriteria} criteria, but {count} were given.", name);
        }
    }
}

/// <summary>Convenience calls for the Gemini Decisions API.</summary>
public static class GeminiDecisionExtensions
{
    private const int MaxQuestions = 1000;

    /// <summary>Answers named questions about one or more text, image, audio, video or PDF inputs.</summary>
    public static async Task<CreateDecisionResponse> DecideAsync(
        this IDecisionsClient client,
        IEnumerable<DecisionInputContent> input,
        IReadOnlyDictionary<string, Question> questions,
        string model = GeminiDecisionModels.Decision2,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(questions);
        ArgumentException.ThrowIfNullOrWhiteSpace(model);

        List<DecisionInputContent> content = [.. input];
        if (content.Count == 0)
        {
            throw new ArgumentException("At least one input is required.", nameof(input));
        }

        if (questions.Count is < 1 or > MaxQuestions)
        {
            throw new ArgumentException($"A request needs 1 to {MaxQuestions} questions.", nameof(questions));
        }

        foreach (var name in questions.Keys)
        {
            if (name.Length is < 1 or > 64 || name.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('_' or '-')))
            {
                throw new ArgumentException(
                    $"Question name '{name}' must be 1 to 64 ASCII letters, digits, '_' or '-'.", nameof(questions));
            }
        }

        return await client.CreateAsync(new CreateDecisionRequest
        {
            Model = model,
            Input = content,
            Questions = new Dictionary<string, Question>(questions),
        }, cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Answers named questions about a text.</summary>
    public static Task<CreateDecisionResponse> DecideAsync(
        this IDecisionsClient client,
        string text,
        IReadOnlyDictionary<string, Question> questions,
        string model = GeminiDecisionModels.Decision2,
        CancellationToken cancellationToken = default) =>
        client.DecideAsync([DecisionInputs.Text(text)], questions, model, cancellationToken);

    /// <summary>Gets a yes/no answer by question name.</summary>
    public static NoulAnswer GetNoul(this CreateDecisionResponse response, string name) =>
        Find(response, name).Noul ?? throw WrongType(name, "noul");

    /// <summary>Gets a choice answer by question name.</summary>
    public static ChoiceAnswer GetChoice(this CreateDecisionResponse response, string name) =>
        Find(response, name).Choice ?? throw WrongType(name, "choice");

    /// <summary>Gets a score answer by question name.</summary>
    public static ScoreAnswer GetScore(this CreateDecisionResponse response, string name) =>
        Find(response, name).Score ?? throw WrongType(name, "score");

    private static Answer Find(CreateDecisionResponse response, string name)
    {
        ArgumentNullException.ThrowIfNull(response);
        return response.Answers is { } answers && answers.TryGetValue(name, out var answer)
            ? answer
            : throw new KeyNotFoundException($"The response has no answer named '{name}'.");
    }

    private static InvalidOperationException WrongType(string name, string expected) =>
        new($"Answer '{name}' is not a {expected} answer.");
}
