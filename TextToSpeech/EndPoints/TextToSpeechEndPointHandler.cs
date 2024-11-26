using System.Threading.Tasks;
using TextToSpeech.Interfaces;

namespace TextToSpeech.EndPointHandlers
{
    public class TextToSpeechEndPoint
    {
        public string Text { get;}
        public string Guid { get; set; }
        public TextToSpeechEndPoint(string text, string guid)
        {
            Text = text;
            Guid = guid;
        }
    }
    internal class TextToSpeechEndPointHandler : IEndPointHandler<TextToSpeechEndPoint>
    {
        public async Task Handle(TextToSpeechEndPoint data)
        {
            await new SpeechGenerator().GenerateAndSaveAudioAsync(data.Text,$"{data.Guid}.mp3");
        }
    }
}
