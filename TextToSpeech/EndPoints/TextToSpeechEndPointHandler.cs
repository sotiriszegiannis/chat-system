using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TextToSpeech.Interfaces;

namespace TextToSpeech.EndPointHandlers
{
    public class TextToSpeechEndPoint
    {
        public string Text { get;}
        public TextToSpeechEndPoint(string text)
        {
            Text = text;
        }
    }
    internal class TextToSpeechEndPointHandler : IEndPointHandler<TextToSpeechEndPoint>
    {
        public async Task Handle(TextToSpeechEndPoint data)
        {
            await new SpeechGenerator().GenerateAndSaveAudioAsync(data.Text,"text.mp3");
        }
    }
}
