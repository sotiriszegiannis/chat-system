using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;
using Shared.Requests;
using Tcp;
using WebApiGateway.Models;

namespace WebApiGateway.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("[controller]")]
    [RequiredScope(RequiredScopesConfigurationKey = "AzureAd:Scopes")]
    public class TextToSpeechController : ControllerBase
    {
        private readonly ILogger<TextToSpeechController> _logger;
        private readonly Client _client;
        private readonly ServerConfiguration _speechServerConfiguration;
        private static string _userChatHistory = string.Empty;
        private static string _agentChatHistory = string.Empty;
        public TextToSpeechController(ILogger<TextToSpeechController> logger,Client client,ServerConfiguration serverConfiguration)
        {
            _logger = logger;
            _client = client;
            _speechServerConfiguration = serverConfiguration;
        }

        [HttpPost(Name = "Generate")]
        public async Task<ActionResult<TextToSpeechResponse>> Generate(string text)
        {
            _logger.LogInformation("Generating speech for text: {text}", text);
            var guid = Guid.NewGuid().ToString();
            //TODO:properly await or queue the process
            ProcessText(text,guid);            
            return Ok(new TextToSpeechResponse()
            {
                FileName = guid
            });
        }        
        private async Task ProcessText(string text,string guid)
        {            
            var responseFromChatGpt = await new ChatGptClient.Chat().Submit(text,_userChatHistory,_agentChatHistory);
            _logger.LogInformation("got response from chat: {response}", responseFromChatGpt);
            _userChatHistory += "\n" + text;
            _agentChatHistory += "\n" + responseFromChatGpt.ClearTextFormat;
            var responseFromSpeechServer=await _client.Send(new TcpRequest("TextToSpeech",
                JsonSerializer.Serialize(new TextToSpeechRequest
                {
                    Text = responseFromChatGpt.SsmlFormat,
                    Guid = guid
                }
               )),_speechServerConfiguration.IpAddress,_speechServerConfiguration.Port);
            if(responseFromSpeechServer)
                _logger.LogInformation("sent request to text to speech service for guid"+guid);
            else
                _logger.LogError("Error occurred while sending request to text to speech service for guid" + guid);
        }
    }
}
