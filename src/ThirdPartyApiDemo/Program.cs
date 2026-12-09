using System.Net;
using System.Net.Mime;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using ThirdPartyApiDemo.Clients;
using ThirdPartyApiDemo.Configuration;
using ThirdPartyApiDemo.Middleware;
using ThirdPartyApiDemo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<JsonPlaceholderOptions>(
    builder.Configuration.GetSection(JsonPlaceholderOptions.SectionName));

builder.Services
    .AddHttpClient<IJsonPlaceholderClient, JsonPlaceholderClient>((serviceProvider, client) =>
    {
        var options = serviceProvider
            .GetRequiredService<IOptions<JsonPlaceholderOptions>>().Value;

        client.BaseAddress = new Uri(options.BaseUrl);
        client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        client.DefaultRequestHeaders.Accept.ParseAdd(MediaTypeNames.Application.Json);
        client.DefaultRequestHeaders.UserAgent.ParseAdd("ThirdPartyApiDemo/1.0");
    })
    .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
    {
        PooledConnectionLifetime = TimeSpan.FromMinutes(5),
        AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
    });

builder.Services.AddScoped<PostService>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

public partial class Program;
