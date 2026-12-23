/*
order: 330
title: Decide From Audio
slug: decide-from-audio
*/

using Google.Gemini.NextGen;

namespace Google.Gemini.IntegrationTests;

public partial class Tests
{
    [TestMethod]
    public async Task Decisions_Audio()
    {
        using var speech = GetAuthenticatedClient();

        //// Generate a short voice message to judge.
        var recording = await speech.SpeakAsync("Hi, my card was charged twice and I need this fixed today.");
        using var wav = new MemoryStream();
        recording.WriteWavTo(wav);

        using var client = GetAuthenticatedNextGenClient();

        //// Ask several typed questions about the recording itself. No transcript is needed.
        var decision = await client.Decisions.DecideAsync(
            [DecisionInputs.Audio(wav.ToArray(), AudioContentMimeType.AudioWav)],
            new Dictionary<string, Question>
            {
                ["urgent"] = DecisionQuestions.Noul("Does the caller need help today?"),
                ["topic"] = DecisionQuestions.Choice("What is the call about?", new Dictionary<string, string>
                {
                    ["billing"] = "Charges, refunds or invoices",
                    ["technical"] = "A product fault",
                    ["other"] = "Anything else",
                }),
                ["calm"] = DecisionQuestions.Score("How calm does the voice sound?", "Tense", "Neutral", "Calm"),
            });

        //// Every answer has a probability or a confidence that code can compare with a threshold.
        Console.WriteLine($"Urgent: {decision.GetNoul("urgent").Noul:P0}");
        Console.WriteLine($"Topic: {decision.GetChoice("topic").Choice}");
        Console.WriteLine($"Calm: {decision.GetScore("calm").Score:F2}");

        decision.GetChoice("topic").Choice.Should().Be("billing");
    }
}
