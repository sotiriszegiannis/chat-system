using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.Extensions.Logging;
using Shared;
using Shared.Enums;

namespace AzureTextToSpeech;
public class SpeechGenerator : ISpeechGenerator
{
    private readonly ILogger _logger;
    private readonly string _outputDirectoryPath = "";
    private readonly AvatarGenderTypeEnum _avatarGenderType;
    private readonly string _region = "";
    private readonly string _apiKey = "";
    private readonly string _voiceName = "";
    public SpeechGenerator(ILogger<SpeechGenerator> logger, string outputDirectoryPath, string apiKey, string region, AvatarGenderTypeEnum? avatarGenderType)
    {
        _logger = logger;
        _outputDirectoryPath = outputDirectoryPath;
        _apiKey = apiKey;
        _region = region;
        _avatarGenderType = avatarGenderType ?? AvatarGenderTypeEnum.Male;
        switch (_avatarGenderType)
        {
            case AvatarGenderTypeEnum.Male:
                _voiceName = "NestorasNeural";
                break;
            case AvatarGenderTypeEnum.Female:
                _voiceName = "AthinaNeural";
                break;
        }
    }
    public async Task<Shared.TextToSpeechResponse> GenerateAsync(string text, string ssmlText, string outputFileName)
    {
        try
        {
            if (string.IsNullOrEmpty(_region) || string.IsNullOrEmpty(_apiKey))
            {
                _logger.LogInformation("Loading credentials");
            }

            _logger.LogInformation($"Audio content written to file '{outputFileName}'");

            var speechConfig = SpeechConfig.FromSubscription(_apiKey, _region);
            string ssml = $@"
                            <speak version=""1.0"" xmlns=""http://www.w3.org/2001/10/synthesis"" xml:lang=""el-GR"" xmlns:mstts=""http://www.w3.org/2001/mstts"">
                                <voice name=""el-GR-{_voiceName}"">
                                    <mstts:express-as style=""chat"">
                                        {text}
                                    </mstts:express-as>
                                </voice>
                            </speak>
                    ";
            var wavFilename = $"{outputFileName}.wav";
            var outputWavFile = Path.Combine(_outputDirectoryPath, wavFilename);
            using var audioConfig = AudioConfig.FromWavFileOutput(outputWavFile);
            using var synthesizer = new SpeechSynthesizer(speechConfig, audioConfig);
            using var result = await synthesizer.SpeakSsmlAsync(ssml);

            if (result.Reason != ResultReason.SynthesizingAudioCompleted)
                throw new Exception($"Speech synthesis failed:{result.Reason.ToString()}");

            return new TextToSpeechResponse()
            {
                Filename = wavFilename
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while generating speech");
            return new TextToSpeechResponse()
            {
                Filename = ""
            };
        }
    }
}
