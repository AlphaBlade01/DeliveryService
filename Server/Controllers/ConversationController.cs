using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Data.Contexts;
using Server.Data.Models;
using Server.Logic.Authentication.Attributes;
using Server.Logic.Conversation.Model;
using Server.Logic.Services;
using System.Text.RegularExpressions;
using Message = Server.Logic.Conversation.Model.Message;

namespace Server.Controllers;

class ConversationResponse : Conversation
{
    public int CustomerId { get; set; }
    public int DriverId { get; set; }

    public ConversationResponse(Conversation conversation)
    {
        ConversationId = conversation.ConversationId;
        CustomerUserId = conversation.CustomerUserId;
        DriverUserId = conversation.DriverUserId;
        CustomerUser = conversation.CustomerUser;
        DriverUser = conversation.DriverUser;
    }
}

[ApiController]
[Route("[controller]/[action]")]
public class ConversationController : Controller
{
    private DeliveryServiceContext deliveryServiceContext;
    private ConversationService conversationService;

    public ConversationController(ConversationService conversationService, DeliveryServiceContext deliveryServiceContext)
    {
        this.conversationService = conversationService;
        this.deliveryServiceContext = deliveryServiceContext;
    }

    [HttpGet]
    [RequiresRoles([Role.Customer, Role.Driver])]
    public async Task<IActionResult> GetConversations()
    {
        // Fetch authenticated user
        int userId = AuthenticationService.GetUserIdFromContext(HttpContext);
        string query = $"SELECT * FROM \"Conversations\" WHERE \"CustomerUserId\" = {userId} OR \"DriverUserId\" = {userId}";
        // Fetch conversations & include customer & driver entities for each conversation
        List<Conversation> conversations = deliveryServiceContext.Conversations.FromSqlRaw(query)
            .Include(c => c.CustomerUser)
            .Include(c => c.DriverUser).ToList();
        // Removing sensitive information
        conversations.ForEach(c => {
            c.CustomerUser.PasswordHash = null;
            c.CustomerUser.RefreshToken = null;
            c.CustomerUser.TokenExpiration = new DateTime();
            c.DriverUser.PasswordHash = null;
            c.DriverUser.RefreshToken = null;
            c.CustomerUser.TokenExpiration = new DateTime();
        });
        // Add customer id and driver id to each conversation
        List<ConversationResponse> response = conversations.Select(c => new ConversationResponse(c)).ToList();
        foreach (ConversationResponse item in response)
        {
            item.CustomerId = deliveryServiceContext.Customers.Where(c => c.UserId ==  item.CustomerUserId).First().CustomerId;
            item.DriverId = deliveryServiceContext.Drivers.Where(d => d.UserId == item.DriverUserId).First().DriverId;
        }

        return Ok(response);
    }

    [HttpGet]
    [RequiresRoles([Role.Customer, Role.Driver])]
    public async Task<IActionResult> GetMessages(int conversationId)
    {
        int userId = AuthenticationService.GetUserIdFromContext(HttpContext);
        string getConvo = $"SELECT * FROM \"Conversations\" WHERE \"ConversationId\" = {conversationId}";
        string getMessages = $"SELECT * FROM \"Messages\" WHERE \"ConversationId\" = {conversationId}";

        // Fetch conversation from database and ensure it exists and that user is a participant
        Conversation? conversation = deliveryServiceContext.Conversations.FromSqlRaw(getConvo).FirstOrDefault();
        if (conversation == null) return NotFound();
        if (userId != conversation.CustomerUserId && userId != conversation.DriverUserId) return Unauthorized();

        // Fetch messages and send back to client
        IQueryable<Data.Models.Message> messages = deliveryServiceContext.Messages.FromSqlRaw(getMessages);
        await messages.ForEachAsync(m => m.Conversation = null);
        return Ok(messages);
    }

    [HttpPost]
    [RequiresRoles([Role.Customer, Role.Driver])]
    public async Task<IActionResult> SendMessage([FromBody] Message message)
    {
        // Forward message to conversation service using authenticated user
        int userId = AuthenticationService.GetUserIdFromContext(HttpContext);
        await conversationService.SendMessage(userId, message);
        return Ok();
    }

    [HttpPost]
    [RequiresRoles([Role.Customer, Role.Driver])]
    public IActionResult Connect([FromBody] Webhook webhook)
    {
        // Ensure URL is in the correct format (either domain name or ip address)
        Regex urlPattern = new(@"https?:\/\/(([a-z]+\.){1,2}[a-z]+)|(([0-9]+\.){3}[0-9]+)(:\d*)?\/[^\s]*\/");
        if (!urlPattern.IsMatch(webhook.CallbackUrl))
            return BadRequest("Url must be in the form http://www.example.com/ or http://192.168.0.1/");

        // Connect authenticated user to conversation service
        int userId = AuthenticationService.GetUserIdFromContext(HttpContext);
        conversationService.Connect(userId, webhook);
        return Ok();
    }

    [HttpPost]
    [RequiresRoles([Role.Customer, Role.Driver])]
    public IActionResult Disconnect()
    {
        // Disconnect authenticated user from conversation service
        int userId = AuthenticationService.GetUserIdFromContext(HttpContext);
        conversationService.Disconnect(userId);
        return Ok();
    }
}
