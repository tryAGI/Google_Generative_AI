namespace Google.Gemini;

/// <summary>
/// Extension methods for image generation and editing using the Gemini API.
/// </summary>
public static class GeminiClientImageExtensions
{
    /// <summary>
    /// Generates an image from a text prompt.
    /// </summary>
    /// <param name="client">The Gemini client.</param>
    /// <param name="prompt">The text prompt describing the desired image.</param>
    /// <param name="modelId">The model to use. Defaults to "gemini-2.5-flash-image".</param>
    /// <param name="imageSize">Image size: "512", "1K", "2K", "4K". Defaults to "1K".</param>
    /// <param name="aspectRatio">Optional aspect ratio (e.g., "16:9", "1:1", "9:16").</param>
    /// <param name="includeTextResponse">If true, requests both TEXT and IMAGE modalities.</param>
    /// <param name="seed">Optional seed for reproducible generation. If null, the model uses a random seed.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The generated image result.</returns>
    public static async Task<ImageResult> GenerateImageAsync(
        this GeminiClient client,
        string prompt,
        string modelId = "gemini-2.5-flash-image",
        string imageSize = "1K",
        string? aspectRatio = null,
        bool includeTextResponse = false,
        int? seed = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);

        var request = CreateGenerateImageRequest(prompt, imageSize, aspectRatio, includeTextResponse, seed);

        var response = await client.ModelsGenerateContentAsync(
            modelsId: modelId,
            request: request,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        return ParseImageResult(response, modelId);
    }

    /// <summary>
    /// Edits an existing image based on a text prompt.
    /// </summary>
    /// <param name="client">The Gemini client.</param>
    /// <param name="prompt">The text prompt describing the desired edit.</param>
    /// <param name="imageData">The source image bytes.</param>
    /// <param name="mimeType">MIME type of the source image. Defaults to "image/png".</param>
    /// <param name="modelId">The model to use. Defaults to "gemini-2.5-flash-image".</param>
    /// <param name="imageSize">Image size: "512", "1K", "2K", "4K". Defaults to "1K".</param>
    /// <param name="aspectRatio">Optional aspect ratio.</param>
    /// <param name="seed">Optional seed for reproducible generation. If null, the model uses a random seed.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The edited image result.</returns>
    public static async Task<ImageResult> EditImageAsync(
        this GeminiClient client,
        string prompt,
        byte[] imageData,
        string mimeType = "image/png",
        string modelId = "gemini-2.5-flash-image",
        string imageSize = "1K",
        string? aspectRatio = null,
        int? seed = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);
        ArgumentNullException.ThrowIfNull(imageData);

        var request = CreateEditImageRequest(prompt, imageData, mimeType, imageSize, aspectRatio, seed);

        var response = await client.ModelsGenerateContentAsync(
            modelsId: modelId,
            request: request,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        return ParseImageResult(response, modelId);
    }

    /// <summary>
    /// Generates an image using multiple reference images.
    /// </summary>
    /// <param name="client">The Gemini client.</param>
    /// <param name="prompt">The text prompt describing the desired image.</param>
    /// <param name="referenceImages">Reference images as (bytes, mimeType) tuples.</param>
    /// <param name="modelId">The model to use. Defaults to "gemini-2.5-flash-image".</param>
    /// <param name="imageSize">Image size: "512", "1K", "2K", "4K". Defaults to "1K".</param>
    /// <param name="aspectRatio">Optional aspect ratio.</param>
    /// <param name="seed">Optional seed for reproducible generation. If null, the model uses a random seed.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The generated image result.</returns>
    public static async Task<ImageResult> GenerateImageWithReferencesAsync(
        this GeminiClient client,
        string prompt,
        IEnumerable<(byte[] Data, string MimeType)> referenceImages,
        string modelId = "gemini-2.5-flash-image",
        string imageSize = "1K",
        string? aspectRatio = null,
        int? seed = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);
        ArgumentNullException.ThrowIfNull(referenceImages);

        var request = CreateGenerateImageWithReferencesRequest(prompt, referenceImages, imageSize, aspectRatio, seed);

        var response = await client.ModelsGenerateContentAsync(
            modelsId: modelId,
            request: request,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        return ParseImageResult(response, modelId);
    }

    /// <summary>
    /// Generates an image from a text prompt and writes the decoded image
    /// payload directly into <paramref name="destination"/>, without the SDK
    /// materializing it as a <see cref="byte"/> array. See
    /// <see cref="GeminiClient.ModelsGenerateContentToAsync(string, GenerateContentRequest, System.Buffers.IBufferWriter{byte}, AutoSDKRequestOptions, CancellationToken)"/> for the
    /// allocation, retry and partial-write semantics.
    /// </summary>
    /// <param name="client">The Gemini client.</param>
    /// <param name="prompt">The text prompt describing the desired image.</param>
    /// <param name="destination">Receives the decoded image bytes.</param>
    /// <param name="modelId">The model to use. Defaults to "gemini-2.5-flash-image".</param>
    /// <param name="imageSize">Image size: "512", "1K", "2K", "4K". Defaults to "1K".</param>
    /// <param name="aspectRatio">Optional aspect ratio (e.g., "16:9", "1:1", "9:16").</param>
    /// <param name="includeTextResponse">If true, requests both TEXT and IMAGE modalities.</param>
    /// <param name="seed">Optional seed for reproducible generation.</param>
    /// <param name="requestOptions">Per-request overrides such as headers, query parameters and timeout.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Payload metadata, including the number of bytes written and the image MIME type.</returns>
    public static async Task<GeminiInlineDataResult> GenerateImageToAsync(
        this GeminiClient client,
        string prompt,
        System.Buffers.IBufferWriter<byte> destination,
        string modelId = "gemini-2.5-flash-image",
        string imageSize = "1K",
        string? aspectRatio = null,
        bool includeTextResponse = false,
        int? seed = null,
        AutoSDKRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);
        ArgumentNullException.ThrowIfNull(destination);

        var request = CreateGenerateImageRequest(prompt, imageSize, aspectRatio, includeTextResponse, seed);

        return await client.ModelsGenerateContentToAsync(
            modelsId: modelId,
            request: request,
            destination: destination,
            requestOptions: requestOptions,
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Generates an image from a text prompt and writes the decoded image
    /// payload directly into <paramref name="destination"/>, reporting each
    /// written chunk to <paramref name="onChunkWritten"/> as soon as it has
    /// been advanced into the destination, without the SDK materializing the
    /// payload as a <see cref="byte"/> array. See
    /// <see cref="GeminiClient.ModelsGenerateContentToAsync(string, GenerateContentRequest, System.Buffers.IBufferWriter{byte}, Func{long, int, CancellationToken, ValueTask}, AutoSDKRequestOptions, CancellationToken)"/>
    /// for the chunk, allocation, retry, error and partial-write semantics:
    /// the callback is awaited before more of the response is decoded and
    /// receives <c>(totalBytesWritten, chunkBytes, cancellationToken)</c>, so
    /// the new bytes are exactly the destination-owned range
    /// <c>[totalBytesWritten - chunkBytes, totalBytesWritten)</c> and can be
    /// delivered incrementally without a copy.
    /// </summary>
    /// <param name="client">The Gemini client.</param>
    /// <param name="prompt">The text prompt describing the desired image.</param>
    /// <param name="destination">Receives the decoded image bytes.</param>
    /// <param name="onChunkWritten">Invoked and awaited after each chunk is advanced into <paramref name="destination"/>.</param>
    /// <param name="modelId">The model to use. Defaults to "gemini-2.5-flash-image".</param>
    /// <param name="imageSize">Image size: "512", "1K", "2K", "4K". Defaults to "1K".</param>
    /// <param name="aspectRatio">Optional aspect ratio (e.g., "16:9", "1:1", "9:16").</param>
    /// <param name="includeTextResponse">If true, requests both TEXT and IMAGE modalities.</param>
    /// <param name="seed">Optional seed for reproducible generation.</param>
    /// <param name="requestOptions">Per-request overrides such as headers, query parameters and timeout.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Payload metadata, including the number of bytes written and the image MIME type.</returns>
    public static async Task<GeminiInlineDataResult> GenerateImageToAsync(
        this GeminiClient client,
        string prompt,
        System.Buffers.IBufferWriter<byte> destination,
        Func<long, int, CancellationToken, ValueTask> onChunkWritten,
        string modelId = "gemini-2.5-flash-image",
        string imageSize = "1K",
        string? aspectRatio = null,
        bool includeTextResponse = false,
        int? seed = null,
        AutoSDKRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(onChunkWritten);

        var request = CreateGenerateImageRequest(prompt, imageSize, aspectRatio, includeTextResponse, seed);

        return await client.ModelsGenerateContentToAsync(
            modelsId: modelId,
            request: request,
            destination: destination,
            onChunkWritten: onChunkWritten,
            requestOptions: requestOptions,
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Edits an existing image and writes the decoded image payload directly
    /// into <paramref name="destination"/>, without the SDK materializing the
    /// result as a <see cref="byte"/> array. To also pass the source image
    /// without a copy, use the overload taking
    /// <see cref="ReadOnlyMemory{T}"/> of <see cref="byte"/>. See <see cref="GeminiClient.ModelsGenerateContentToAsync(string, GenerateContentRequest, System.Buffers.IBufferWriter{byte}, AutoSDKRequestOptions, CancellationToken)"/>.
    /// </summary>
    /// <param name="client">The Gemini client.</param>
    /// <param name="prompt">The text prompt describing the desired edit.</param>
    /// <param name="imageData">The source image bytes.</param>
    /// <param name="destination">Receives the decoded image bytes.</param>
    /// <param name="mimeType">MIME type of the source image. Defaults to "image/png".</param>
    /// <param name="modelId">The model to use. Defaults to "gemini-2.5-flash-image".</param>
    /// <param name="imageSize">Image size: "512", "1K", "2K", "4K". Defaults to "1K".</param>
    /// <param name="aspectRatio">Optional aspect ratio.</param>
    /// <param name="seed">Optional seed for reproducible generation.</param>
    /// <param name="requestOptions">Per-request overrides such as headers, query parameters and timeout.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Payload metadata, including the number of bytes written and the image MIME type.</returns>
    public static async Task<GeminiInlineDataResult> EditImageToAsync(
        this GeminiClient client,
        string prompt,
        byte[] imageData,
        System.Buffers.IBufferWriter<byte> destination,
        string mimeType = "image/png",
        string modelId = "gemini-2.5-flash-image",
        string imageSize = "1K",
        string? aspectRatio = null,
        int? seed = null,
        AutoSDKRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);
        ArgumentNullException.ThrowIfNull(imageData);
        ArgumentNullException.ThrowIfNull(destination);

        var request = CreateEditImageRequest(prompt, imageData, mimeType, imageSize, aspectRatio, seed);

        return await client.ModelsGenerateContentToAsync(
            modelsId: modelId,
            request: request,
            destination: destination,
            requestOptions: requestOptions,
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Edits an existing image and writes the decoded image payload directly
    /// into <paramref name="destination"/>, reporting each written chunk to
    /// <paramref name="onChunkWritten"/> as soon as it has been advanced into
    /// the destination, without the SDK materializing the result as a
    /// <see cref="byte"/> array. The source image is still passed as a
    /// <see cref="byte"/> array because the request model holds it that way.
    /// See
    /// <see cref="GeminiClient.ModelsGenerateContentToAsync(string, GenerateContentRequest, System.Buffers.IBufferWriter{byte}, Func{long, int, CancellationToken, ValueTask}, AutoSDKRequestOptions, CancellationToken)"/>
    /// for the chunk, allocation, retry, error and partial-write semantics:
    /// the callback is awaited before more of the response is decoded and
    /// receives <c>(totalBytesWritten, chunkBytes, cancellationToken)</c>, so
    /// the new bytes are exactly the destination-owned range
    /// <c>[totalBytesWritten - chunkBytes, totalBytesWritten)</c> and can be
    /// delivered incrementally without a copy.
    /// </summary>
    /// <param name="client">The Gemini client.</param>
    /// <param name="prompt">The text prompt describing the desired edit.</param>
    /// <param name="imageData">The source image bytes.</param>
    /// <param name="destination">Receives the decoded image bytes.</param>
    /// <param name="onChunkWritten">Invoked and awaited after each chunk is advanced into <paramref name="destination"/>.</param>
    /// <param name="mimeType">MIME type of the source image. Defaults to "image/png".</param>
    /// <param name="modelId">The model to use. Defaults to "gemini-2.5-flash-image".</param>
    /// <param name="imageSize">Image size: "512", "1K", "2K", "4K". Defaults to "1K".</param>
    /// <param name="aspectRatio">Optional aspect ratio.</param>
    /// <param name="seed">Optional seed for reproducible generation.</param>
    /// <param name="requestOptions">Per-request overrides such as headers, query parameters and timeout.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Payload metadata, including the number of bytes written and the image MIME type.</returns>
    public static async Task<GeminiInlineDataResult> EditImageToAsync(
        this GeminiClient client,
        string prompt,
        byte[] imageData,
        System.Buffers.IBufferWriter<byte> destination,
        Func<long, int, CancellationToken, ValueTask> onChunkWritten,
        string mimeType = "image/png",
        string modelId = "gemini-2.5-flash-image",
        string imageSize = "1K",
        string? aspectRatio = null,
        int? seed = null,
        AutoSDKRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);
        ArgumentNullException.ThrowIfNull(imageData);
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(onChunkWritten);

        var request = CreateEditImageRequest(prompt, imageData, mimeType, imageSize, aspectRatio, seed);

        return await client.ModelsGenerateContentToAsync(
            modelsId: modelId,
            request: request,
            destination: destination,
            onChunkWritten: onChunkWritten,
            requestOptions: requestOptions,
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Generates an image using multiple reference images and writes the
    /// decoded image payload directly into <paramref name="destination"/>,
    /// without the SDK materializing the result as a <see cref="byte"/>
    /// array. See <see cref="GeminiClient.ModelsGenerateContentToAsync(string, GenerateContentRequest, System.Buffers.IBufferWriter{byte}, AutoSDKRequestOptions, CancellationToken)"/>.
    /// </summary>
    /// <param name="client">The Gemini client.</param>
    /// <param name="prompt">The text prompt describing the desired image.</param>
    /// <param name="referenceImages">Reference images as (bytes, mimeType) tuples.</param>
    /// <param name="destination">Receives the decoded image bytes.</param>
    /// <param name="modelId">The model to use. Defaults to "gemini-2.5-flash-image".</param>
    /// <param name="imageSize">Image size: "512", "1K", "2K", "4K". Defaults to "1K".</param>
    /// <param name="aspectRatio">Optional aspect ratio.</param>
    /// <param name="seed">Optional seed for reproducible generation.</param>
    /// <param name="requestOptions">Per-request overrides such as headers, query parameters and timeout.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Payload metadata, including the number of bytes written and the image MIME type.</returns>
    public static async Task<GeminiInlineDataResult> GenerateImageWithReferencesToAsync(
        this GeminiClient client,
        string prompt,
        IEnumerable<(byte[] Data, string MimeType)> referenceImages,
        System.Buffers.IBufferWriter<byte> destination,
        string modelId = "gemini-2.5-flash-image",
        string imageSize = "1K",
        string? aspectRatio = null,
        int? seed = null,
        AutoSDKRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);
        ArgumentNullException.ThrowIfNull(referenceImages);
        ArgumentNullException.ThrowIfNull(destination);

        var request = CreateGenerateImageWithReferencesRequest(prompt, referenceImages, imageSize, aspectRatio, seed);

        return await client.ModelsGenerateContentToAsync(
            modelsId: modelId,
            request: request,
            destination: destination,
            requestOptions: requestOptions,
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Generates an image using multiple reference images and writes the
    /// decoded image payload directly into <paramref name="destination"/>,
    /// reporting each written chunk to <paramref name="onChunkWritten"/> as
    /// soon as it has been advanced into the destination, without the SDK
    /// materializing the result as a <see cref="byte"/> array. See
    /// <see cref="GeminiClient.ModelsGenerateContentToAsync(string, GenerateContentRequest, System.Buffers.IBufferWriter{byte}, Func{long, int, CancellationToken, ValueTask}, AutoSDKRequestOptions, CancellationToken)"/>
    /// for the chunk, allocation, retry, error and partial-write semantics:
    /// the callback is awaited before more of the response is decoded and
    /// receives <c>(totalBytesWritten, chunkBytes, cancellationToken)</c>, so
    /// the new bytes are exactly the destination-owned range
    /// <c>[totalBytesWritten - chunkBytes, totalBytesWritten)</c> and can be
    /// delivered incrementally without a copy.
    /// </summary>
    /// <param name="client">The Gemini client.</param>
    /// <param name="prompt">The text prompt describing the desired image.</param>
    /// <param name="referenceImages">Reference images as (bytes, mimeType) tuples.</param>
    /// <param name="destination">Receives the decoded image bytes.</param>
    /// <param name="onChunkWritten">Invoked and awaited after each chunk is advanced into <paramref name="destination"/>.</param>
    /// <param name="modelId">The model to use. Defaults to "gemini-2.5-flash-image".</param>
    /// <param name="imageSize">Image size: "512", "1K", "2K", "4K". Defaults to "1K".</param>
    /// <param name="aspectRatio">Optional aspect ratio.</param>
    /// <param name="seed">Optional seed for reproducible generation.</param>
    /// <param name="requestOptions">Per-request overrides such as headers, query parameters and timeout.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Payload metadata, including the number of bytes written and the image MIME type.</returns>
    public static async Task<GeminiInlineDataResult> GenerateImageWithReferencesToAsync(
        this GeminiClient client,
        string prompt,
        IEnumerable<(byte[] Data, string MimeType)> referenceImages,
        System.Buffers.IBufferWriter<byte> destination,
        Func<long, int, CancellationToken, ValueTask> onChunkWritten,
        string modelId = "gemini-2.5-flash-image",
        string imageSize = "1K",
        string? aspectRatio = null,
        int? seed = null,
        AutoSDKRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);
        ArgumentNullException.ThrowIfNull(referenceImages);
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(onChunkWritten);

        var request = CreateGenerateImageWithReferencesRequest(prompt, referenceImages, imageSize, aspectRatio, seed);

        return await client.ModelsGenerateContentToAsync(
            modelsId: modelId,
            request: request,
            destination: destination,
            onChunkWritten: onChunkWritten,
            requestOptions: requestOptions,
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Edits an existing image based on a text prompt, taking the source
    /// image as borrowed memory: it is streamed into the JSON request body
    /// as base64 chunk by chunk, without the SDK copying it into a
    /// <see cref="byte"/> array or materializing the whole body or its
    /// base64 text as a string.
    /// </summary>
    /// <remarks>
    /// <paramref name="imageData"/> is borrowed: the SDK only reads it while
    /// the request is being sent, never retains or copies it, so it must
    /// stay alive and unmodified until the returned task completes,
    /// including any retries (each attempt re-reads the same memory through
    /// a fresh request content). The result image is materialized as a
    /// <see cref="byte"/> array, exactly like the
    /// <see cref="EditImageAsync(GeminiClient, string, byte[], string, string, string, string?, int?, CancellationToken)"/>
    /// overload; use an <c>EditImageToAsync</c> overload to also avoid that.
    /// </remarks>
    /// <param name="client">The Gemini client.</param>
    /// <param name="prompt">The text prompt describing the desired edit.</param>
    /// <param name="imageData">The borrowed source image bytes.</param>
    /// <param name="mimeType">MIME type of the source image. Defaults to "image/png".</param>
    /// <param name="modelId">The model to use. Defaults to "gemini-2.5-flash-image".</param>
    /// <param name="imageSize">Image size: "512", "1K", "2K", "4K". Defaults to "1K".</param>
    /// <param name="aspectRatio">Optional aspect ratio.</param>
    /// <param name="seed">Optional seed for reproducible generation.</param>
    /// <param name="requestOptions">Per-request overrides such as headers, query parameters and timeout.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The edited image result.</returns>
    public static async Task<ImageResult> EditImageAsync(
        this GeminiClient client,
        string prompt,
        ReadOnlyMemory<byte> imageData,
        string mimeType = "image/png",
        string modelId = "gemini-2.5-flash-image",
        string imageSize = "1K",
        string? aspectRatio = null,
        int? seed = null,
        AutoSDKRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default)
    {
        var destination = new System.Buffers.ArrayBufferWriter<byte>();
        var result = await client.EditImageToAsync(
            prompt,
            imageData,
            destination,
            mimeType,
            modelId,
            imageSize,
            aspectRatio,
            seed,
            requestOptions,
            cancellationToken).ConfigureAwait(false);

        return new ImageResult
        {
            ImageData = result.BytesWritten > 0 ? destination.WrittenSpan.ToArray() : null,
            MimeType = result.MimeType,
            TextResponse = result.TextResponse,
            ModelId = result.ModelId,
        };
    }

    /// <summary>
    /// Edits an existing image, taking the source image as borrowed memory
    /// and writing the decoded result directly into
    /// <paramref name="destination"/>: neither side is materialized as a
    /// <see cref="byte"/> array by the SDK. The source image is streamed
    /// into the JSON request body as base64 chunk by chunk.
    /// </summary>
    /// <remarks>
    /// <paramref name="imageData"/> is borrowed: the SDK only reads it while
    /// the request is being sent, never retains or copies it, so it must
    /// stay alive and unmodified until the returned task completes,
    /// including any retries (each attempt re-reads the same memory through
    /// a fresh request content). For the destination, allocation, retry and
    /// partial-write semantics see
    /// <see cref="GeminiClient.ModelsGenerateContentToAsync(string, GenerateContentRequest, System.Buffers.IBufferWriter{byte}, AutoSDKRequestOptions, CancellationToken)"/>.
    /// </remarks>
    /// <param name="client">The Gemini client.</param>
    /// <param name="prompt">The text prompt describing the desired edit.</param>
    /// <param name="imageData">The borrowed source image bytes.</param>
    /// <param name="destination">Receives the decoded image bytes.</param>
    /// <param name="mimeType">MIME type of the source image. Defaults to "image/png".</param>
    /// <param name="modelId">The model to use. Defaults to "gemini-2.5-flash-image".</param>
    /// <param name="imageSize">Image size: "512", "1K", "2K", "4K". Defaults to "1K".</param>
    /// <param name="aspectRatio">Optional aspect ratio.</param>
    /// <param name="seed">Optional seed for reproducible generation.</param>
    /// <param name="requestOptions">Per-request overrides such as headers, query parameters and timeout.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Payload metadata, including the number of bytes written and the image MIME type.</returns>
    public static Task<GeminiInlineDataResult> EditImageToAsync(
        this GeminiClient client,
        string prompt,
        ReadOnlyMemory<byte> imageData,
        System.Buffers.IBufferWriter<byte> destination,
        string mimeType = "image/png",
        string modelId = "gemini-2.5-flash-image",
        string imageSize = "1K",
        string? aspectRatio = null,
        int? seed = null,
        AutoSDKRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);
        ArgumentNullException.ThrowIfNull(destination);

        // The request model holds the image as a byte array, so the borrowed
        // overload serializes a skeleton with an empty inline-data
        // placeholder and splices the borrowed memory in as streamed
        // base64; see BorrowedBase64JsonContent.
        var request = CreateEditImageRequest(
            prompt, [], mimeType, imageSize, aspectRatio, seed);

        return client.ModelsGenerateContentToCoreAsync(
            modelsId: modelId,
            request: request,
            destination: destination,
            onChunkWritten: null,
            requestOptions: requestOptions,
            cancellationToken: cancellationToken,
            borrowedInlineData: [imageData]);
    }

    /// <summary>
    /// Edits an existing image, taking the source image as borrowed memory
    /// and writing the decoded result directly into
    /// <paramref name="destination"/>, reporting each written chunk to
    /// <paramref name="onChunkWritten"/> as soon as it has been advanced
    /// into the destination. Neither side is materialized as a
    /// <see cref="byte"/> array by the SDK.
    /// </summary>
    /// <remarks>
    /// <paramref name="imageData"/> is borrowed: the SDK only reads it while
    /// the request is being sent, never retains or copies it, so it must
    /// stay alive and unmodified until the returned task completes,
    /// including any retries (each attempt re-reads the same memory through
    /// a fresh request content). For the chunk, allocation, retry, error
    /// and partial-write semantics see
    /// <see cref="GeminiClient.ModelsGenerateContentToAsync(string, GenerateContentRequest, System.Buffers.IBufferWriter{byte}, Func{long, int, CancellationToken, ValueTask}, AutoSDKRequestOptions, CancellationToken)"/>.
    /// </remarks>
    /// <param name="client">The Gemini client.</param>
    /// <param name="prompt">The text prompt describing the desired edit.</param>
    /// <param name="imageData">The borrowed source image bytes.</param>
    /// <param name="destination">Receives the decoded image bytes.</param>
    /// <param name="onChunkWritten">Invoked and awaited after each chunk is advanced into <paramref name="destination"/>.</param>
    /// <param name="mimeType">MIME type of the source image. Defaults to "image/png".</param>
    /// <param name="modelId">The model to use. Defaults to "gemini-2.5-flash-image".</param>
    /// <param name="imageSize">Image size: "512", "1K", "2K", "4K". Defaults to "1K".</param>
    /// <param name="aspectRatio">Optional aspect ratio.</param>
    /// <param name="seed">Optional seed for reproducible generation.</param>
    /// <param name="requestOptions">Per-request overrides such as headers, query parameters and timeout.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Payload metadata, including the number of bytes written and the image MIME type.</returns>
    public static Task<GeminiInlineDataResult> EditImageToAsync(
        this GeminiClient client,
        string prompt,
        ReadOnlyMemory<byte> imageData,
        System.Buffers.IBufferWriter<byte> destination,
        Func<long, int, CancellationToken, ValueTask> onChunkWritten,
        string mimeType = "image/png",
        string modelId = "gemini-2.5-flash-image",
        string imageSize = "1K",
        string? aspectRatio = null,
        int? seed = null,
        AutoSDKRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(onChunkWritten);

        var request = CreateEditImageRequest(
            prompt, [], mimeType, imageSize, aspectRatio, seed);

        return client.ModelsGenerateContentToCoreAsync(
            modelsId: modelId,
            request: request,
            destination: destination,
            onChunkWritten: onChunkWritten,
            requestOptions: requestOptions,
            cancellationToken: cancellationToken,
            borrowedInlineData: [imageData]);
    }

    /// <summary>
    /// Generates an image using multiple reference images taken as borrowed
    /// memory: each reference is streamed into the JSON request body as
    /// base64 chunk by chunk, without the SDK copying it into a
    /// <see cref="byte"/> array or materializing the whole body or its
    /// base64 text as a string.
    /// </summary>
    /// <remarks>
    /// The reference memory is borrowed: the SDK only reads it while the
    /// request is being sent, never retains or copies it, so every
    /// reference must stay alive and unmodified until the returned task
    /// completes, including any retries (each attempt re-reads the same
    /// memory through a fresh request content). The result image is
    /// materialized as a <see cref="byte"/> array; use a
    /// <c>GenerateImageWithReferencesToAsync</c> overload to also avoid that.
    /// </remarks>
    /// <param name="client">The Gemini client.</param>
    /// <param name="prompt">The text prompt describing the desired image.</param>
    /// <param name="referenceImages">Reference images as (borrowed bytes, mimeType) tuples.</param>
    /// <param name="modelId">The model to use. Defaults to "gemini-2.5-flash-image".</param>
    /// <param name="imageSize">Image size: "512", "1K", "2K", "4K". Defaults to "1K".</param>
    /// <param name="aspectRatio">Optional aspect ratio.</param>
    /// <param name="seed">Optional seed for reproducible generation.</param>
    /// <param name="requestOptions">Per-request overrides such as headers, query parameters and timeout.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The generated image result.</returns>
    public static async Task<ImageResult> GenerateImageWithReferencesAsync(
        this GeminiClient client,
        string prompt,
        IReadOnlyList<(ReadOnlyMemory<byte> Data, string MimeType)> referenceImages,
        string modelId = "gemini-2.5-flash-image",
        string imageSize = "1K",
        string? aspectRatio = null,
        int? seed = null,
        AutoSDKRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default)
    {
        var destination = new System.Buffers.ArrayBufferWriter<byte>();
        var result = await client.GenerateImageWithReferencesToAsync(
            prompt,
            referenceImages,
            destination,
            modelId,
            imageSize,
            aspectRatio,
            seed,
            requestOptions,
            cancellationToken).ConfigureAwait(false);

        return new ImageResult
        {
            ImageData = result.BytesWritten > 0 ? destination.WrittenSpan.ToArray() : null,
            MimeType = result.MimeType,
            TextResponse = result.TextResponse,
            ModelId = result.ModelId,
        };
    }

    /// <summary>
    /// Generates an image using multiple reference images taken as borrowed
    /// memory and writes the decoded result directly into
    /// <paramref name="destination"/>: neither side is materialized as a
    /// <see cref="byte"/> array by the SDK.
    /// </summary>
    /// <remarks>
    /// The reference memory is borrowed: the SDK only reads it while the
    /// request is being sent, never retains or copies it, so every
    /// reference must stay alive and unmodified until the returned task
    /// completes, including any retries (each attempt re-reads the same
    /// memory through a fresh request content). For the destination,
    /// allocation, retry and partial-write semantics see
    /// <see cref="GeminiClient.ModelsGenerateContentToAsync(string, GenerateContentRequest, System.Buffers.IBufferWriter{byte}, AutoSDKRequestOptions, CancellationToken)"/>.
    /// </remarks>
    /// <param name="client">The Gemini client.</param>
    /// <param name="prompt">The text prompt describing the desired image.</param>
    /// <param name="referenceImages">Reference images as (borrowed bytes, mimeType) tuples.</param>
    /// <param name="destination">Receives the decoded image bytes.</param>
    /// <param name="modelId">The model to use. Defaults to "gemini-2.5-flash-image".</param>
    /// <param name="imageSize">Image size: "512", "1K", "2K", "4K". Defaults to "1K".</param>
    /// <param name="aspectRatio">Optional aspect ratio.</param>
    /// <param name="seed">Optional seed for reproducible generation.</param>
    /// <param name="requestOptions">Per-request overrides such as headers, query parameters and timeout.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Payload metadata, including the number of bytes written and the image MIME type.</returns>
    public static Task<GeminiInlineDataResult> GenerateImageWithReferencesToAsync(
        this GeminiClient client,
        string prompt,
        IReadOnlyList<(ReadOnlyMemory<byte> Data, string MimeType)> referenceImages,
        System.Buffers.IBufferWriter<byte> destination,
        string modelId = "gemini-2.5-flash-image",
        string imageSize = "1K",
        string? aspectRatio = null,
        int? seed = null,
        AutoSDKRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);
        ArgumentNullException.ThrowIfNull(referenceImages);
        ArgumentNullException.ThrowIfNull(destination);

        var (request, borrowed) = CreateBorrowedReferencesRequest(
            prompt, referenceImages, imageSize, aspectRatio, seed);

        return client.ModelsGenerateContentToCoreAsync(
            modelsId: modelId,
            request: request,
            destination: destination,
            onChunkWritten: null,
            requestOptions: requestOptions,
            cancellationToken: cancellationToken,
            borrowedInlineData: borrowed);
    }

    /// <summary>
    /// Generates an image using multiple reference images taken as borrowed
    /// memory and writes the decoded result directly into
    /// <paramref name="destination"/>, reporting each written chunk to
    /// <paramref name="onChunkWritten"/> as soon as it has been advanced
    /// into the destination. Neither side is materialized as a
    /// <see cref="byte"/> array by the SDK.
    /// </summary>
    /// <remarks>
    /// The reference memory is borrowed: the SDK only reads it while the
    /// request is being sent, never retains or copies it, so every
    /// reference must stay alive and unmodified until the returned task
    /// completes, including any retries (each attempt re-reads the same
    /// memory through a fresh request content). For the chunk, allocation,
    /// retry, error and partial-write semantics see
    /// <see cref="GeminiClient.ModelsGenerateContentToAsync(string, GenerateContentRequest, System.Buffers.IBufferWriter{byte}, Func{long, int, CancellationToken, ValueTask}, AutoSDKRequestOptions, CancellationToken)"/>.
    /// </remarks>
    /// <param name="client">The Gemini client.</param>
    /// <param name="prompt">The text prompt describing the desired image.</param>
    /// <param name="referenceImages">Reference images as (borrowed bytes, mimeType) tuples.</param>
    /// <param name="destination">Receives the decoded image bytes.</param>
    /// <param name="onChunkWritten">Invoked and awaited after each chunk is advanced into <paramref name="destination"/>.</param>
    /// <param name="modelId">The model to use. Defaults to "gemini-2.5-flash-image".</param>
    /// <param name="imageSize">Image size: "512", "1K", "2K", "4K". Defaults to "1K".</param>
    /// <param name="aspectRatio">Optional aspect ratio.</param>
    /// <param name="seed">Optional seed for reproducible generation.</param>
    /// <param name="requestOptions">Per-request overrides such as headers, query parameters and timeout.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Payload metadata, including the number of bytes written and the image MIME type.</returns>
    public static Task<GeminiInlineDataResult> GenerateImageWithReferencesToAsync(
        this GeminiClient client,
        string prompt,
        IReadOnlyList<(ReadOnlyMemory<byte> Data, string MimeType)> referenceImages,
        System.Buffers.IBufferWriter<byte> destination,
        Func<long, int, CancellationToken, ValueTask> onChunkWritten,
        string modelId = "gemini-2.5-flash-image",
        string imageSize = "1K",
        string? aspectRatio = null,
        int? seed = null,
        AutoSDKRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);
        ArgumentNullException.ThrowIfNull(referenceImages);
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(onChunkWritten);

        var (request, borrowed) = CreateBorrowedReferencesRequest(
            prompt, referenceImages, imageSize, aspectRatio, seed);

        return client.ModelsGenerateContentToCoreAsync(
            modelsId: modelId,
            request: request,
            destination: destination,
            onChunkWritten: onChunkWritten,
            requestOptions: requestOptions,
            cancellationToken: cancellationToken,
            borrowedInlineData: borrowed);
    }

    private static (GenerateContentRequest Request, IReadOnlyList<ReadOnlyMemory<byte>> Borrowed)
        CreateBorrowedReferencesRequest(
            string prompt,
            IReadOnlyList<(ReadOnlyMemory<byte> Data, string MimeType)> referenceImages,
            string imageSize,
            string? aspectRatio,
            int? seed)
    {
        // Skeleton placeholders: empty inline data, spliced with the borrowed
        // memory in order when the body is streamed; see
        // BorrowedBase64JsonContent.
        var skeleton = referenceImages
            .Select(reference => (Data: Array.Empty<byte>(), reference.MimeType))
            .ToList();
        var request = CreateGenerateImageWithReferencesRequest(
            prompt, skeleton, imageSize, aspectRatio, seed);
        var borrowed = referenceImages
            .Select(reference => reference.Data)
            .ToList();
        return (request, borrowed);
    }

    private static GenerateContentRequest CreateGenerateImageRequest(
        string prompt,
        string imageSize,
        string? aspectRatio,
        bool includeTextResponse,
        int? seed)
    {
        var modalities = includeTextResponse
            ? new List<GenerationConfigResponseModalitie>
            {
                GenerationConfigResponseModalitie.Text,
                GenerationConfigResponseModalitie.Image,
            }
            : new List<GenerationConfigResponseModalitie>
            {
                GenerationConfigResponseModalitie.Image,
            };

        return new GenerateContentRequest
        {
            Contents =
            [
                new Content
                {
                    Parts = [new Part { Text = prompt }],
                },
            ],
            GenerationConfig = new GenerationConfig
            {
                ResponseModalities = modalities,
                ImageConfig = new ImageConfig
                {
                    ImageSize = imageSize,
                    AspectRatio = aspectRatio,
                },
                Seed = seed,
            },
        };
    }

    private static GenerateContentRequest CreateEditImageRequest(
        string prompt,
        byte[] imageData,
        string mimeType,
        string imageSize,
        string? aspectRatio,
        int? seed)
    {
        return new GenerateContentRequest
        {
            Contents =
            [
                new Content
                {
                    Parts =
                    [
                        new Part { Text = prompt },
                        new Part
                        {
                            InlineData = new Blob
                            {
                                MimeType = mimeType,
                                Data = imageData,
                            },
                        },
                    ],
                },
            ],
            GenerationConfig = new GenerationConfig
            {
                ResponseModalities =
                [
                    GenerationConfigResponseModalitie.Image,
                ],
                ImageConfig = new ImageConfig
                {
                    ImageSize = imageSize,
                    AspectRatio = aspectRatio,
                },
                Seed = seed,
            },
        };
    }

    private static GenerateContentRequest CreateGenerateImageWithReferencesRequest(
        string prompt,
        IEnumerable<(byte[] Data, string MimeType)> referenceImages,
        string imageSize,
        string? aspectRatio,
        int? seed)
    {
        var parts = new List<Part> { new() { Text = prompt } };

        foreach (var (data, mime) in referenceImages)
        {
            parts.Add(new Part
            {
                InlineData = new Blob
                {
                    MimeType = mime,
                    Data = data,
                },
            });
        }

        return new GenerateContentRequest
        {
            Contents =
            [
                new Content { Parts = parts },
            ],
            GenerationConfig = new GenerationConfig
            {
                ResponseModalities =
                [
                    GenerationConfigResponseModalitie.Image,
                ],
                ImageConfig = new ImageConfig
                {
                    ImageSize = imageSize,
                    AspectRatio = aspectRatio,
                },
                Seed = seed,
            },
        };
    }

    private static ImageResult ParseImageResult(GenerateContentResponse response, string modelId)
    {
        var candidate = response.Candidates is { Count: > 0 } ? response.Candidates[0] : null;
        var parts = candidate?.Content?.Parts;

        byte[]? imageData = null;
        string? mimeType = null;
        string? textResponse = null;

        if (parts is not null)
        {
            foreach (var part in parts)
            {
                if (part.InlineData is { Data: not null } blob)
                {
                    imageData = blob.Data;
                    mimeType = blob.MimeType;
                }
                else if (part.Text is { } text)
                {
                    textResponse = text;
                }
            }
        }

        return new ImageResult
        {
            ImageData = imageData,
            MimeType = mimeType,
            TextResponse = textResponse,
            ModelId = response.ModelVersion ?? modelId,
        };
    }
}

/// <summary>
/// Result of an image generation or editing operation.
/// </summary>
public record ImageResult
{
    /// <summary>
    /// The generated image bytes.
    /// </summary>
#pragma warning disable CA1819
    public byte[]? ImageData { get; init; }
#pragma warning restore CA1819

    /// <summary>
    /// MIME type of the generated image (e.g., "image/png").
    /// </summary>
    public string? MimeType { get; init; }

    /// <summary>
    /// Optional text response from the model.
    /// </summary>
    public string? TextResponse { get; init; }

    /// <summary>
    /// The model version used.
    /// </summary>
    public string? ModelId { get; init; }

    /// <summary>
    /// Whether the result contains image data.
    /// </summary>
    public bool HasImage => ImageData is { Length: > 0 };
}
