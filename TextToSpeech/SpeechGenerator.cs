using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Windows.Media.SpeechSynthesis;
using Windows.Storage;
namespace TextToSpeech
{
    public class SpeechGenerator
    {
        public async Task GenerateAndSaveAudioAsync(string text, string fileName)
        {
            var synthesizer = new SpeechSynthesizer();
            var greekVoice = SpeechSynthesizer.AllVoices.FirstOrDefault(v => v.DisplayName == "Microsoft Stefanos");

            if (greekVoice != null)
            {
                synthesizer.Voice = greekVoice;
                //string ssml = @"
                //            <speak version='1.0' xmlns='http://www.w3.org/2001/10/synthesis' xml:lang='el-GR'>
                //                <voice name='Microsoft Stefanos'>
                //                    <prosody rate='medium' pitch='high'>
                //                        <p>Γειά σου! Είμαι τόσο χαρούμενος που σε βλέπω!</p>
                //                    </prosody>
                //                    <prosody rate='medium' pitch='high'>
                //                        <p>Σήμερα είναι μια υπέροχη μέρα, ας κάνουμε κάτι διασκεδαστικό!</p>
                //                    </prosody>
                //                    <break time='300ms'/>
                //                    <prosody rate=""medium"" pitch=""high"">
                //                        <emphasis level=""strong"">Χαμογέλα, γιατί όλα πάνε καλά!</emphasis>
                //                    </prosody>
                //                </voice>
                //            </speak>";

                var stream = await synthesizer.SynthesizeSsmlToStreamAsync(text);

                // Save the audio to a file in the local folder
                var storageFile = await ApplicationData.Current.LocalFolder.CreateFileAsync(fileName, CreationCollisionOption.ReplaceExisting);

                using (var outputStream = await storageFile.OpenStreamForWriteAsync())
                {
                    await stream.AsStreamForRead().CopyToAsync(outputStream);
                }
            }
        }
    }
}

