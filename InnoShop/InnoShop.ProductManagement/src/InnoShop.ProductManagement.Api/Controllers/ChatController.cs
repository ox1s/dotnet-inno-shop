using InnoShop.ProductManagement.Contracts.Chat;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using OpenAI.Chat;
using ChatMessage = Microsoft.Extensions.AI.ChatMessage;

namespace InnoShop.ProductManagement.Api.Controllers;

[Microsoft.AspNetCore.Components.Route("api/v1/chat")]
[AllowAnonymous]
public class ChatController : ApiController
{
    private const string SupportAiChatSystemPrompt =
        "lalla" +
        "lalala" +
        "lalala";

    [HttpPost]
    public async Task<Ok<ChatReplyDto>> Chat(ChatRequest request, IChatClient chatClient,
        CancellationToken cancellationToken)
    {
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, SupportAiChatSystemPrompt),
            new(ChatRole.User, request.Prompt)
        };
        var result = await chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);
        return TypedResults.Ok(new ChatReplyDto(result.Text));
    }
}