using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;
using ProtectedApiSample.ChatServices;
using ProtectedApiSample.models;

namespace ProtectedApiSample.Controllers
{
       
    // Add Authorize to protect this endpoint [Authorize]
    [Route("[controller]")]
    [RequiredScope("Chat.Post")]
    [ApiController]
    public class ChatController : ControllerBase
    {

        private readonly ILogger<ChatController> _logger;
        private readonly ChatService _chatService;

        public ChatController(ILogger<ChatController> logger, ChatService chatService)
        {
            _logger = logger;
            _chatService = chatService;
        }

        [HttpPost(Name = "chat")]
        public async Task<string> Post(string Message)
        {
            var response = await _chatService.GetChatResponse(Message);
           
            return response;
        }
        
    }
}