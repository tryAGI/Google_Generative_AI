#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Google.Gemini.NextGen
{
    /// <summary>
    /// Metadata and annotations for an image.
    /// </summary>
    public readonly partial struct ImageAnnotation : global::System.IEquatable<ImageAnnotation>
    {
        /// <summary>
        /// Metadata describing how the model uses an input image.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.ImageMetadata? Metadata { get; init; }
#else
        public global::Google.Gemini.NextGen.ImageMetadata? Metadata { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Metadata))]
#endif
        public bool IsMetadata => Metadata != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMetadata(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.ImageMetadata? value)
        {
            value = Metadata;
            return IsMetadata;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.ImageMetadata PickMetadata() => Metadata is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Metadata' but the value was {ToString()}.");

        /// <summary>
        /// A URL citation annotation.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Google.Gemini.NextGen.ImageUrlCitation? UrlCitation { get; init; }
#else
        public global::Google.Gemini.NextGen.ImageUrlCitation? UrlCitation { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UrlCitation))]
#endif
        public bool IsUrlCitation => UrlCitation != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUrlCitation(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Google.Gemini.NextGen.ImageUrlCitation? value)
        {
            value = UrlCitation;
            return IsUrlCitation;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Google.Gemini.NextGen.ImageUrlCitation PickUrlCitation() => UrlCitation is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UrlCitation' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ImageAnnotation(global::Google.Gemini.NextGen.ImageMetadata value) => new ImageAnnotation((global::Google.Gemini.NextGen.ImageMetadata?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.ImageMetadata?(ImageAnnotation @this) => @this.Metadata;

        /// <summary>
        ///
        /// </summary>
        public ImageAnnotation(global::Google.Gemini.NextGen.ImageMetadata? value)
        {
            Metadata = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ImageAnnotation FromMetadata(global::Google.Gemini.NextGen.ImageMetadata? value) => new ImageAnnotation(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ImageAnnotation(global::Google.Gemini.NextGen.ImageUrlCitation value) => new ImageAnnotation((global::Google.Gemini.NextGen.ImageUrlCitation?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Google.Gemini.NextGen.ImageUrlCitation?(ImageAnnotation @this) => @this.UrlCitation;

        /// <summary>
        ///
        /// </summary>
        public ImageAnnotation(global::Google.Gemini.NextGen.ImageUrlCitation? value)
        {
            UrlCitation = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ImageAnnotation FromUrlCitation(global::Google.Gemini.NextGen.ImageUrlCitation? value) => new ImageAnnotation(value);

        /// <summary>
        ///
        /// </summary>
        public ImageAnnotation(
            global::Google.Gemini.NextGen.ImageMetadata? metadata,
            global::Google.Gemini.NextGen.ImageUrlCitation? urlCitation
            )
        {
            Metadata = metadata;
            UrlCitation = urlCitation;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            UrlCitation as object ??
            Metadata as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Metadata?.ToString() ??
            UrlCitation?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsMetadata && !IsUrlCitation || !IsMetadata && IsUrlCitation;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Google.Gemini.NextGen.ImageMetadata, TResult>? metadata = null,
            global::System.Func<global::Google.Gemini.NextGen.ImageUrlCitation, TResult>? urlCitation = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Metadata is { } __value0 && metadata != null)
            {
                return metadata(__value0);
            }
            else if (UrlCitation is { } __value1 && urlCitation != null)
            {
                return urlCitation(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Google.Gemini.NextGen.ImageMetadata>? metadata = null,

            global::System.Action<global::Google.Gemini.NextGen.ImageUrlCitation>? urlCitation = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Metadata is { } __value0)
            {
                metadata?.Invoke(__value0);
            }
            else if (UrlCitation is { } __value1)
            {
                urlCitation?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Google.Gemini.NextGen.ImageMetadata>? metadata = null,
            global::System.Action<global::Google.Gemini.NextGen.ImageUrlCitation>? urlCitation = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Metadata is { } __value0)
            {
                metadata?.Invoke(__value0);
            }
            else if (UrlCitation is { } __value1)
            {
                urlCitation?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Metadata,
                typeof(global::Google.Gemini.NextGen.ImageMetadata),
                UrlCitation,
                typeof(global::Google.Gemini.NextGen.ImageUrlCitation),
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
        public bool Equals(ImageAnnotation other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.ImageMetadata?>.Default.Equals(Metadata, other.Metadata) &&
                global::System.Collections.Generic.EqualityComparer<global::Google.Gemini.NextGen.ImageUrlCitation?>.Default.Equals(UrlCitation, other.UrlCitation)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ImageAnnotation obj1, ImageAnnotation obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ImageAnnotation>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ImageAnnotation obj1, ImageAnnotation obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ImageAnnotation o && Equals(o);
        }
    }
}
