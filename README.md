# copilotsdktest

A .NET 10 console application demonstrating programmatic usage of the [GitHub.Copilot.SDK](https://www.nuget.org/packages/GitHub.Copilot.SDK) NuGet package. It connects to the GitHub Copilot service, authenticates, creates a streaming chat session, and runs an interactive REPL in the terminal.

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A GitHub account with an active [GitHub Copilot](https://github.com/features/copilot) subscription
- Authenticated GitHub CLI: run `gh auth login`, or use the Copilot CLI `/login` command

---

## Build & Run

```bash
# Restore and build
dotnet build

# Run the application
dotnet run --project copilotsdktest/copilotsdktest.csproj

# Build in release mode
dotnet build -c Release
```

---

## Solution Structure

```
copilotsdktest.slnx
└── copilotsdktest/
    ├── copilotsdktest.csproj   # Project file (net10.0, NuGet reference)
    └── Program.cs              # Entry point (top-level statements)
```

Single-project solution. All logic lives in `Program.cs`.

---

## Key Dependencies

| Package | Version | Purpose |
|---|---|---|
| `GitHub.Copilot.SDK` | 0.2.1 | Connects to the GitHub Copilot service |

---

## Architecture

### Core SDK Types

| Type | Role |
|---|---|
| `CopilotClient` | Top-level SDK client. Must call `StartAsync()` before use. |
| `SessionConfig` | Configures the session: model, streaming mode, and permission handler. |
| `PermissionHandler.ApproveAll` | Auto-approves all permission requests from the SDK. |
| `session.SendAsync(MessageOptions)` | Sends a prompt; responses arrive via streamed events. |
| `AssistantMessageDeltaEvent` | Fired for each chunk of streamed text; content is at `delta.Data.DeltaContent`. |
| `SessionIdleEvent` | Fired when the assistant has finished responding. |

### Runtime Flow

1. **Start client** — instantiate `CopilotClient` and call `StartAsync()`
2. **Check auth** — call `GetAuthStatusAsync()`; exit with instructions if not authenticated
3. **Create session** — call `CreateSessionAsync(SessionConfig)` with:
   - Model: `gpt-5`
   - Streaming: `true`
   - Permission handler: `PermissionHandler.ApproveAll`
4. **Subscribe to events** — handle `AssistantMessageDeltaEvent` (print streamed text) and `SessionIdleEvent` (signal completion via `TaskCompletionSource`)
5. **Interactive loop** — repeatedly:
   - Read user input from `Console`
   - Send with `session.SendAsync(new MessageOptions { Prompt = input })`
   - Await the `SessionIdleEvent` via the `TaskCompletionSource`
   - Type `Q` to exit

---

## Project Settings

| Setting | Value |
|---|---|
| `TargetFramework` | `net10.0` |
| `OutputType` | `Exe` |
| `Nullable` | `enable` |
| `ImplicitUsings` | `enable` |

---

## Notes

- Uses **top-level statements** — there is no explicit `Program` class or `Main` method.
- All unhandled exceptions are caught at the top level and written to `Console`.
- Streaming is enabled; the interactive loop uses a `TaskCompletionSource<bool>` to await `SessionIdleEvent` before accepting the next prompt.
