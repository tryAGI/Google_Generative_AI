#nullable enable

namespace Google.Gemini.NextGen
{
    public partial interface IInteractionsClient
    {
        /// <summary>
        /// Canceling an interaction<br/>
        /// Cancels an interaction by id. This only applies to background interactions that are still running.
        /// </summary>
        /// <param name="apiVersion"></param>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Google.Gemini.NextGen.ApiException"></exception>
        /// <remarks>
        /// using System;<br/>
        /// using Google.GenAI;<br/>
        /// using Google.GenAI.Interactions.Models.Interactions;<br/>
        /// var client = new Client();<br/>
        /// // Start a background interaction so it stays in-progress.<br/>
        /// var created = await client.Interactions.CreateAsync(new CreateModelInteraction<br/>
        /// {<br/>
        ///     Model = "gemini-4-hydrogen",<br/>
        ///     Input = "Write a long essay about the history of computing.",<br/>
        ///     Tools = [new ComputerUse()],<br/>
        ///     Background = true,<br/>
        /// });<br/>
        /// var interactionId = created.Interaction?.Id<br/>
        ///     ?? throw new InvalidOperationException("No interaction ID returned.");<br/>
        /// // Cancel the in-progress interaction.<br/>
        /// var response = await client.Interactions.CancelAsync(interactionId);<br/>
        /// Console.WriteLine(response.Interaction?.Status.Value);
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.Interaction> CancelAsync(
            string apiVersion,
            string id,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Canceling an interaction<br/>
        /// Cancels an interaction by id. This only applies to background interactions that are still running.
        /// </summary>
        /// <param name="apiVersion"></param>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Google.Gemini.NextGen.ApiException"></exception>
        /// <remarks>
        /// using System;<br/>
        /// using Google.GenAI;<br/>
        /// using Google.GenAI.Interactions.Models.Interactions;<br/>
        /// var client = new Client();<br/>
        /// // Start a background interaction so it stays in-progress.<br/>
        /// var created = await client.Interactions.CreateAsync(new CreateModelInteraction<br/>
        /// {<br/>
        ///     Model = "gemini-4-hydrogen",<br/>
        ///     Input = "Write a long essay about the history of computing.",<br/>
        ///     Tools = [new ComputerUse()],<br/>
        ///     Background = true,<br/>
        /// });<br/>
        /// var interactionId = created.Interaction?.Id<br/>
        ///     ?? throw new InvalidOperationException("No interaction ID returned.");<br/>
        /// // Cancel the in-progress interaction.<br/>
        /// var response = await client.Interactions.CancelAsync(interactionId);<br/>
        /// Console.WriteLine(response.Interaction?.Status.Value);
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.AutoSDKHttpResponse<global::Google.Gemini.NextGen.Interaction>> CancelAsResponseAsync(
            string apiVersion,
            string id,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}