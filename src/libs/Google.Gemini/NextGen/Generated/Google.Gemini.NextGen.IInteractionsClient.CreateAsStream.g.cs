#nullable enable

namespace Google.Gemini.NextGen
{
    public partial interface IInteractionsClient
    {
        /// <summary>
        /// Creating an interaction<br/>
        /// Creates a new interaction.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Google.Gemini.NextGen.ApiException"></exception>
        /// <remarks>
        /// using System;<br/>
        /// using Google.GenAI;<br/>
        /// using Google.GenAI.Interactions.Models.Interactions;<br/>
        /// var client = new Client();<br/>
        /// var response = await client.Interactions.CreateAsync(new CreateModelInteraction<br/>
        /// {<br/>
        ///     Model = "gemini-4-hydrogen",<br/>
        ///     Input = "Hello, how are you?",<br/>
        /// });<br/>
        /// Console.WriteLine(response.Interaction?.OutputText);
        /// </remarks>
        global::System.Collections.Generic.IAsyncEnumerable<global::Google.Gemini.NextGen.InteractionSSEStreamEvent> CreateAsStreamAsync(

            global::Google.Gemini.NextGen.OneOf<global::Google.Gemini.NextGen.CreateAgentInteraction, global::Google.Gemini.NextGen.CreateModelInteraction> request,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Creating an interaction<br/>
        /// Creates a new interaction.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Collections.Generic.IAsyncEnumerable<global::Google.Gemini.NextGen.InteractionSSEStreamEvent> CreateAsStreamAsync(
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}