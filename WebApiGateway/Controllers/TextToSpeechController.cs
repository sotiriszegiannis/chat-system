using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;
using Shared.Requests;
using Tcp;

namespace WebApiGateway.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("[controller]")]
    [RequiredScope(RequiredScopesConfigurationKey = "AzureAd:Scopes")]
    public class TextToSpeechController : ControllerBase
    {
        private readonly ILogger<TextToSpeechController> _logger;

        public TextToSpeechController(ILogger<TextToSpeechController> logger)
        {
            _logger = logger;
        }

        [HttpPost(Name = "Generate")]
        public async Task<IActionResult> Generate(string text)
        {
            var response=await new ChatGptClient.Chat().Submit(text);
            await new Tcp.Client().Send(new TcpRequest("TextToSpeech", 
                JsonSerializer.Serialize(new TextToSpeechRequest { 
                    Text = response
                }
               )));
            return Ok();
        }
    }
}
