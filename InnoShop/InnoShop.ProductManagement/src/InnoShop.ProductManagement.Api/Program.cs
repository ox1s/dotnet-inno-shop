using InnoShop.ProductManagement.Api.Services;
using InnoShop.ProductManagement.Application;
using InnoShop.ProductManagement.Application.Common.Interfaces;
using InnoShop.ProductManagement.Infrastructure;
using InnoShop.ProductManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using OpenAI;

var builder = WebApplication.CreateBuilder(args);
{
    builder.Services.AddControllers();
    builder.Services.AddHttpContextAccessor();

    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    builder.Services.AddProblemDetails();
    builder.Services.AddScoped<ICurrentUserProvider, CurrentUserProvider>();

    builder.AddSqlServerClient("innoshop-products");
    builder.AddRabbitMQClient("messaging");

    builder.Services
        .AddApplication()
        .AddInfrastructure(builder.Configuration);

    var chatProviderEndpoint = GetRequiredAbsoluteUri(builder.Configuration, "ChatProvider:Endpoint");
    var chatProviderModel = GetRequiredConfigurationValue(builder.Configuration, "ChatProvider:Model");
    var chatProviderApiKey = GetRequiredConfigurationValue(
        builder.Configuration,
        "ChatProvider:ApiKey",
        "Set it via user-secrets.");
    
    builder.Services.AddChatClient(_ =>
    {
        var openAiOptions = new OpenAIClientOptions { Endpoint = chatProviderEndpoint };
        return new OpenAI.Chat.ChatClient(
                chatProviderModel,
                new System.ClientModel.ApiKeyCredential(chatProviderApiKey),
                openAiOptions)
            .AsIChatClient();
    });
}

var app = builder.Build();
{
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ProductManagementDbContext>();
        var provider = dbContext.Database.ProviderName;
        if (provider?.Contains("SqlServer", StringComparison.OrdinalIgnoreCase) == true)
        {
            dbContext.Database.Migrate();
        }
        else if (provider?.Contains("Sqlite", StringComparison.OrdinalIgnoreCase) == true)
        {
            dbContext.Database.EnsureCreated();
        }
    }

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.MapControllers();

    app.Run();
}

static string GetRequiredConfigurationValue(
    IConfiguration config,
    string key,
    string? guidance = null)
{
    var value = config[key];
    if (!string.IsNullOrWhiteSpace(value))
    {
        return value;
    }

    var message = $"{key} is not configured.";
    if (!string.IsNullOrWhiteSpace(guidance))
    {
        message += $" {guidance}";
    }

    throw new InvalidOperationException(message);
}

static Uri GetRequiredAbsoluteUri(IConfiguration config, string key)
{
    var value = GetRequiredConfigurationValue(config, key);
    return Uri.TryCreate(value, UriKind.Absolute, out var uri)
        ? uri
        : throw new InvalidOperationException($"{key} must be an absolute URI.");
}