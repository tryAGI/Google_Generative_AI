#nullable enable

namespace Google.Gemini.NextGen
{
    public partial interface ITriggersClient
    {
        /// <summary>
        /// Creates a new trigger that will invoke the specified agent on the given<br/>
        /// cron schedule.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Google.Gemini.NextGen.ApiException"></exception>
        /// <remarks>
        /// using System;<br/>
        /// using Google.GenAI;<br/>
        /// using Google.GenAI.Interactions.Models.Agents;<br/>
        /// using Google.GenAI.Interactions.Models.Interactions;<br/>
        /// using Google.GenAI.Interactions.Models.Triggers;<br/>
        /// using HttpOptions = Google.GenAI.Types.HttpOptions;<br/>
        /// var client = new Client(httpOptions: new HttpOptions { ApiVersion = "v1beta" });<br/>
        /// var response = await client.Triggers.CreateAsync(new TriggerCreateParams<br/>
        /// {<br/>
        ///     Schedule = "0 9 * * *",<br/>
        ///     TimeZone = "America/New_York",<br/>
        ///     Interaction = new CreateAgentInteraction<br/>
        ///     {<br/>
        ///         Agent = "antigravity-preview-09-2026",<br/>
        ///         Input = "Summarize top news stories.",<br/>
        ///         Environment = "remote",<br/>
        ///     },<br/>
        /// });<br/>
        /// var triggerId = response.Trigger?.Id;<br/>
        /// Console.WriteLine($"{triggerId} {response.Trigger?.Interaction?.Agent}");
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.Trigger> CreateTriggerAsync(

            global::Google.Gemini.NextGen.Trigger request,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Creates a new trigger that will invoke the specified agent on the given<br/>
        /// cron schedule.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Google.Gemini.NextGen.ApiException"></exception>
        /// <remarks>
        /// using System;<br/>
        /// using Google.GenAI;<br/>
        /// using Google.GenAI.Interactions.Models.Agents;<br/>
        /// using Google.GenAI.Interactions.Models.Interactions;<br/>
        /// using Google.GenAI.Interactions.Models.Triggers;<br/>
        /// using HttpOptions = Google.GenAI.Types.HttpOptions;<br/>
        /// var client = new Client(httpOptions: new HttpOptions { ApiVersion = "v1beta" });<br/>
        /// var response = await client.Triggers.CreateAsync(new TriggerCreateParams<br/>
        /// {<br/>
        ///     Schedule = "0 9 * * *",<br/>
        ///     TimeZone = "America/New_York",<br/>
        ///     Interaction = new CreateAgentInteraction<br/>
        ///     {<br/>
        ///         Agent = "antigravity-preview-09-2026",<br/>
        ///         Input = "Summarize top news stories.",<br/>
        ///         Environment = "remote",<br/>
        ///     },<br/>
        /// });<br/>
        /// var triggerId = response.Trigger?.Id;<br/>
        /// Console.WriteLine($"{triggerId} {response.Trigger?.Interaction?.Agent}");
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.AutoSDKHttpResponse<global::Google.Gemini.NextGen.Trigger>> CreateTriggerAsResponseAsync(

            global::Google.Gemini.NextGen.Trigger request,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Creates a new trigger that will invoke the specified agent on the given<br/>
        /// cron schedule.
        /// </summary>
        /// <param name="schedule">
        /// Required. The cron schedule on which the trigger should run.<br/>
        /// Standard cron format.
        /// </param>
        /// <param name="timeZone">
        /// Required. Time zone in which the schedule should be interpreted.
        /// </param>
        /// <param name="createAgentInteraction">
        /// Parameters for creating agent interactions
        /// </param>
        /// <param name="displayName">
        /// Optional. The display name of the trigger.
        /// </param>
        /// <param name="environmentId">
        /// Optional. The environment ID for the trigger execution.
        /// </param>
        /// <param name="maxConsecutiveFailures">
        /// Optional. The maximum number of consecutive failures allowed before<br/>
        /// the trigger is automatically paused (status becomes ERROR).
        /// </param>
        /// <param name="executionTimeoutSeconds">
        /// Optional. The execution timeout for the triggered interaction.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Google.Gemini.NextGen.Trigger> CreateTriggerAsync(
            string schedule,
            string timeZone,
            global::Google.Gemini.NextGen.CreateAgentInteraction createAgentInteraction,
            string? displayName = default,
            string? environmentId = default,
            int? maxConsecutiveFailures = default,
            int? executionTimeoutSeconds = default,
            global::Google.Gemini.NextGen.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}