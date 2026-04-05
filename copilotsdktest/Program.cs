using GitHub.Copilot.SDK;

try
{
    Console.WriteLine("Starting Copilot client...");
    var copilot = new CopilotClient();

    await copilot.StartAsync();
    Console.WriteLine("Copilot client started.");

    var authStatus = await copilot.GetAuthStatusAsync();
    if (!authStatus.IsAuthenticated)
    {
        Console.WriteLine("Not authenticated with GitHub Copilot.");
        Console.WriteLine(authStatus.StatusMessage);
        Console.WriteLine("Please authenticate by running: gh auth login");
        Console.WriteLine("Or launch the Copilot CLI and use /login to sign in.");
        return;
    }
    Console.WriteLine($"Logged in as {authStatus.Login}.");

    Console.WriteLine("Creating session...");
    var session = await copilot.CreateSessionAsync(
        new SessionConfig
        {
            Model = "gpt-5",
            Streaming = true,
            OnPermissionRequest = PermissionHandler.ApproveAll
        });
    

    TaskCompletionSource<bool>? idleTcs = null;

    using var subscription = session.On((SessionEvent evt) =>
    {
        if (evt is AssistantMessageDeltaEvent delta)
        {
            Console.Write(delta.Data.DeltaContent);
        }
        else if (evt is SessionIdleEvent)
        {
            idleTcs?.TrySetResult(true);
        }
    });

    Console.WriteLine("Session created.");

    while (true)
    {
        Console.WriteLine("Type your prompt and press Enter. Type 'Q' to quit.");
        var input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
            continue;

        if (input.Equals("q", StringComparison.OrdinalIgnoreCase))
            break;

        Console.WriteLine($"You: {input}");

        idleTcs = new TaskCompletionSource<bool>();

        Console.Write("Copilot: ...");
        await session.SendAsync(new MessageOptions { Prompt = input });
        await idleTcs.Task;
        Console.WriteLine();
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex);
}
