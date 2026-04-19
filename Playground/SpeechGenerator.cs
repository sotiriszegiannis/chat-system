using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using System;

namespace Playground
{
    public class SpeechGenerator
    {
        public void GenerateAndSaveAudio(string text, string fileName)
        {
            Task.Run(async () =>
            {
                try
                {
                    var azureApiKey = Environment.GetEnvironmentVariable("AZURE_SPEECH_KEY");
                    if (string.IsNullOrWhiteSpace(azureApiKey))
                        throw new InvalidOperationException("AZURE_SPEECH_KEY environment variable is not configured.");

                    var speechConfig = SpeechConfig.FromSubscription(azureApiKey, "westeurope");
                    string ssml = @"
        <speak version=""1.0"" xmlns=""http://www.w3.org/2001/10/synthesis"" xml:lang=""el-GR""
       xmlns:mstts=""http://www.w3.org/2001/mstts"">
    <voice name=""el-GR-NestorasNeural"">
        <mstts:express-as style=""chat"">
            Γεια σου! Αυτό είναι ένα πιο φυσικό παράδειγμα συνθετικής ομιλίας.
        </mstts:express-as>
    </voice>
</speak>
";
                    string outputFilePath = "output.mp3";
                    using var audioConfig = AudioConfig.FromWavFileOutput(outputFilePath);
                    using var synthesizer = new SpeechSynthesizer(speechConfig, audioConfig);
                    using var result = await synthesizer.SpeakSsmlAsync(ssml);

                    if (result.Reason == ResultReason.SynthesizingAudioCompleted)
                        Console.WriteLine("Speech synthesis succeeded!");
                    else
                        Console.WriteLine($"Speech synthesis failed: {result.Reason}");

                }
                catch (Exception ex)
                {
                    throw new Exception("Error occurred while generating and saving audio", ex);
                }
            });
        }
    }
}

