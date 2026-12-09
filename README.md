# ThirdPartyApiDemo

A beginner-friendly, production-minded example showing how to consume a third-party REST API from **ASP.NET Core 8 Web API**.

The sample integrates with [JSONPlaceholder](https://jsonplaceholder.typicode.com/), a public fake REST API. No API key is required.

## What you will learn

- Configure a typed `HttpClient` with dependency injection.
- Keep the external base URL and timeout in `appsettings.json`.
- Deserialize external JSON into strongly typed DTOs.
- Use `async/await` and pass `CancellationToken` through every layer.
- Handle HTTP errors, not-found responses, and timeouts.
- Separate Controller, Service, Client, DTO, Configuration, and Middleware responsibilities.
- Test endpoints using Swagger or Postman.

## Architecture

```text
Client (Swagger / Postman)
        |
        v
PostsController
        |
        v
PostService
        |
        v
IJsonPlaceholderClient
        |
        v
JsonPlaceholderClient -- typed HttpClient --> JSONPlaceholder API
        |
        v
External JSON response --> ExternalPostDto
```

## Requirements

- .NET 8 SDK
- Visual Studio 2022, VS Code, or Rider
- Internet connection

Check the SDK:

```bash
dotnet --version
```

## Run the project

From the repository root:

```bash
dotnet restore ThirdPartyApiDemo.sln
dotnet run --project src/ThirdPartyApiDemo/ThirdPartyApiDemo.csproj
```

Open the Swagger URL printed in the terminal. With the default launch profile absent, the application uses the URLs printed by ASP.NET Core. Swagger is enabled in the Development environment.

To explicitly run in Development:

**PowerShell**
```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project src/ThirdPartyApiDemo/ThirdPartyApiDemo.csproj
```

**Bash**
```bash
ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/ThirdPartyApiDemo/ThirdPartyApiDemo.csproj
```

## Endpoints

Assuming the API is listening at `https://localhost:7001` (replace with your actual URL):

| Method | Endpoint | What it does |
|---|---|---|
| GET | `/api/posts` | Fetch all posts from JSONPlaceholder |
| GET | `/api/posts/1` | Fetch one post |
| POST | `/api/posts` | Send a create request to JSONPlaceholder |

### Example: get all posts

```http
GET https://localhost:7001/api/posts
```

### Example: get one post

```http
GET https://localhost:7001/api/posts/1
```

### Example: create a post

```http
POST https://localhost:7001/api/posts
Content-Type: application/json

{
  "userId": 1,
  "title": "Learning third-party API integration",
  "body": "This request is sent from my ASP.NET Core Web API."
}
```

JSONPlaceholder simulates create/update/delete operations. A successful POST returns a simulated created object; it does **not** persist data.

## How the integration works

### 1. Register HttpClient

In `Program.cs`, `AddHttpClient<IJsonPlaceholderClient, JsonPlaceholderClient>()` registers a typed client. .NET manages the underlying HTTP handler lifecycle and the client receives a configured base URL and timeout.

### 2. Keep settings outside code

`appsettings.json` contains:

```json
{
  "JsonPlaceholder": {
    "BaseUrl": "https://jsonplaceholder.typicode.com/",
    "TimeoutSeconds": 10
  }
}
```

For another provider, update this configuration. For authenticated providers, store API keys in user secrets or a secure secret manager—not in source control.

### 3. Call the provider

The client uses `GetAsync`, `PostAsJsonAsync`, and `ReadFromJsonAsync`. The DTO describes the fields expected from the provider.

### 4. Handle failure paths

- Provider 404 on a requested post becomes your API's 404.
- Other provider HTTP failures are logged and surfaced to your caller as 502 Bad Gateway.
- Provider timeout becomes 504 Gateway Timeout.
- Cancellation from the incoming caller is propagated rather than deliberately swallowed.

## Try another third-party API

To integrate a real provider (payment, weather, CRM, shipping, etc.), typically change:

1. Base URL and authentication configuration.
2. Request and response DTOs to match that provider's contract.
3. The client methods and endpoint paths.
4. Error mapping according to that provider's documented status codes.

Never expose a provider secret or raw sensitive provider response to your API caller.

## Suggested exercises

1. Add pagination: `GET /api/posts?page=1&pageSize=10`.
2. Add Polly or the .NET resilience handler for bounded retries on transient failures (do not blindly retry non-idempotent POSTs).
3. Add structured logging with correlation IDs.
4. Add unit tests using a fake `HttpMessageHandler`.
5. Integrate a second provider and compare the authentication and DTO contracts.

## Project structure

```text
Thirdpartyapi/
├── ThirdPartyApiDemo.sln
├── README.md
└── src/
    └── ThirdPartyApiDemo/
        ├── Clients/
        │   ├── IJsonPlaceholderClient.cs
        │   └── JsonPlaceholderClient.cs
        ├── Configuration/
        │   └── JsonPlaceholderOptions.cs
        ├── Controllers/
        │   └── PostsController.cs
        ├── Middleware/
        │   └── ExceptionHandlingMiddleware.cs
        ├── Models/
        │   ├── CreatePostRequest.cs
        │   └── ExternalPostDto.cs
        ├── Services/
        │   └── PostService.cs
        ├── Program.cs
        └── appsettings.json
```

## Notes

This is an educational starter, not a complete security-hardened production template. Add authentication/authorization, rate limiting, health checks, provider-specific resilience, metrics, and automated tests before deploying a real integration.
