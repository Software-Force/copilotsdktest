# Copilot Instructions

## Project Overview

This is a .NET 10 console application (`copilotsdktest`) that demonstrates usage of the [GitHub.Copilot.SDK](https://www.nuget.org/packages/GitHub.Copilot.SDK) NuGet package. It connects to the GitHub Copilot service, creates a chat session, and sends prompts programmatically.

## Build & Run Commands

```bash
# Build
dotnet build

# Run
dotnet run --project copilotsdktest/copilotsdktest.csproj

# Build in release mode
dotnet build -c Release
```

## Architecture

Single-project solution (`copilotsdktest.slnx`) with one entry point (`Program.cs`):

- **`CopilotClient`** — top-level client from `GitHub.Copilot.SDK`; must be started via `StartAsync()` before use
- **`SessionConfig`** — configures the model (`gpt-4o`), streaming mode, and permission handler
- **`PermissionHandler.ApproveAll`** — auto-approves all permission requests from the SDK
- **`session.SendAndWaitAsync(MessageOptions)`** — sends a prompt and blocks until a full response is received; response content is at `response.Data.Content`

## Key Conventions

- Targets **net10.0** with `Nullable` and `ImplicitUsings` enabled — use nullable-aware code and avoid explicit `using` directives for BCL types
- Streaming is currently disabled (`Streaming = false`); use `SendAndWaitAsync` for non-streaming and the streaming equivalent when enabled
- Top-level statements pattern (no `Main` method class wrapper)
- Errors are caught at the top level and written to `Console`
