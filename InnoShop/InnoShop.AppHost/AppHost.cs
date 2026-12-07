using Microsoft.Extensions.DependencyInjection;

var builder = DistributedApplication.CreateBuilder(args);

var rabbit = builder.AddRabbitMQ("messaging");

var cache = builder.AddRedis("cache")
                   .WithDataVolume()
                   .WithRedisCommander();

var sql = builder.AddSqlServer("sql")
    .WithHostPort(1433)
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var usersDatabase = sql.AddDatabase("innoshop-users");
var productsDatabase = sql.AddDatabase("innoshop-products");

var blobStorage = builder.AddRustFs("blob-storage")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var mailpit = builder.AddMailPit("mailpit");

var productsApi = builder.AddDotnetProject("products-api", "../InnoShop.ProductManagement/src/InnoShop.ProductManagement.Api/InnoShop.ProductManagement.Api.csproj")
    .WithReference(rabbit)
    .WithReference(productsDatabase)
    .WaitFor(productsDatabase);

builder.AddDotnetProject("users-api", "../InnoShop.UserManagement/src/InnoShop.UserManagement.Api/InnoShop.UserManagement.Api.csproj")
    .WithExternalHttpEndpoints()

    .WithReference(rabbit)
    .WithReference(blobStorage)
    .WithReference(cache)
    .WithReference(mailpit)

    .WithReference(usersDatabase)
    .WaitFor(usersDatabase)

    .WithReference(productsApi)
     .WaitFor(productsDatabase)

    .WithEnvironment("AppUrl", "https://localhost:7152")
    .WithEnvironment("WebAppUrl", "http://localhost:5173");


builder.Build().Run();
