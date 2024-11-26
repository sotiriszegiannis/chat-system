using System;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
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
        private static string _userChatHistory = string.Empty;
        private static string _agentChatHistory = string.Empty;
        public TextToSpeechController(ILogger<TextToSpeechController> logger)
        {
            _logger = logger;
        }

        [HttpPost(Name = "Generate")]
        public async Task<ActionResult<TextToSpeechResponse>> Generate(string text)
        {
            var guid = Guid.NewGuid().ToString();
            //TODO:properly await or queue the process
            ProcessText(text,guid);            
            return Ok(new TextToSpeechResponse()
            {
                FileName = guid
            });
            
            
        }
        [HttpGet]
        public async Task GetSpeechAudioUrl(string guid)
        {
            Response.ContentType = "text/event-stream";

            for (int i = 0; i < 10; i++)
            {
                await Response.WriteAsync($"data: Message {i} at {DateTime.Now}\n\n");
                await Response.Body.FlushAsync();
                await Task.Delay(1000); // Simulate periodic updates
            }
        }
        private async Task ProcessText(string text,string guid)
        {            
            var response = await new ChatGptClient.Chat().Submit(text,_userChatHistory,_agentChatHistory);
            _userChatHistory += "\n" + text;
            _agentChatHistory += "\n" + response.ClearTextFormat;
            await new Tcp.Client().Send(new TcpRequest("TextToSpeech",
                JsonSerializer.Serialize(new TextToSpeechRequest
                {
                    Text = response.SsmlFormat,
                    Guid = guid
                }
               )));
        }
    }
}
