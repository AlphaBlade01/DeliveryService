using Microsoft.AspNetCore.Mvc;
using Server.Data.Models;
using Server.Logic.Authentication.Attributes;
using Server.Logic.Conversation.Model;
using Server.Logic.Services;
using Message = Server.Logic.Conversation.Model.Message;

namespace Server.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class ConversationController : Controller
{
    private ConversationService conversationService;

    public ConversationController(ConversationService conversationService)
    {
        this.conversationService = conversationService;
    }

    [HttpPost]
    [RequiresRoles([Role.Customer, Role.Manager])]
    public async Task<IActionResult> SendMessage([FromBody] Message message)
    {
        // Fetch userId and forward to conversation service
        int userId = AuthenticationService.GetUserIdFromContext(HttpContext);
        await conversationService.SendMessage(userId, message);
        return Ok();
    }

    [HttpPost]
    [RequiresRoles([Role.Customer, Role.Manager])]
    public IActionResult Connect([FromBody] Webhook webhook)
    {
        int userId = AuthenticationService.GetUserIdFromContext(HttpContext);
        conversationService.Connect(userId, webhook);
        return Ok();
    }

    [HttpPost]
    [RequiresRoles([Role.Customer, Role.Driver])]
    public IActionResult Disconnect()
    {
        int userId = AuthenticationService.GetUserIdFromContext(HttpContext);
        conversationService.Disconnect(userId);
        return Ok();
    }
}
