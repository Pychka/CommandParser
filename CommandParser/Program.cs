using System.Net.WebSockets;
using System.Text;
using AdditionalHelpers;
using AdditionalHelpers.Results;
using TestClient;
#region CommandParser
CommandHandler commandHandler = new()
{
    Commands = new()
    {
        ["multi"] = new Command()
        {
            Name = "multi",
            Handler = MultiHandler,
            Parameters = new()
            {
                ["x"] = new Parameter<int>() { Name = "x", IsRequired = true },
                ["y"] = new Parameter<int>() { Name = "y", IsRequired = true },
            }
        },
        ["plus"] = new Command()
        {
            Name = "plus",
            Handler = PlusHandler,
            Parameters = new()
            {
                ["x"] = new Parameter<int>() { Name = "x", IsRequired = true },
                ["y"] = new Parameter<int>() { Name = "y", IsRequired = true },
            }
        }
    }
};
while (true)
{

    string command2 = Console.ReadLine();
    await commandHandler.Parse(command2);
}
string? Print(string? text)
{
    if (text is not null)
        Console.Write(text);
    return Console.ReadLine();
}
Task PlusHandler(List<IParameter> parameters)
{
    IParameter? x = parameters.FirstOrDefault(x => x.Name == "x");
    IParameter? y = parameters.FirstOrDefault(x => x.Name == "y");
    if (x is null || y is null)
        return Task.CompletedTask;

    Console.WriteLine(x.GetValue<int>() + y.GetValue<int>());
    return Task.CompletedTask;
}
Task MultiHandler(List<IParameter> parameters)
{
    IParameter? x = parameters.FirstOrDefault(x => x.Name == "x");
    IParameter? y = parameters.FirstOrDefault(x => x.Name == "y");
    if (x is null || y is null)
        return Task.CompletedTask;

    Console.WriteLine(x.GetValue<int>() * y.GetValue<int>());
    return Task.CompletedTask;
}
#endregion

LogServiceConsole logService = new();
CancellationTokenSource token = new();
ClientWebSocket client = new();
bool isConnected = false;
string? address = Print("Введите ip адрес и порт сервер: ");
Func<string, string, Task> handler = HandleHall;
bool connected = false;

try
{
    await client.ConnectAsync(new(address), token.Token);
    isConnected = true;
    _ = Task.Run(ReceiveLoopAsync);
    while (isConnected)
    {
        string command = Print(">>")!;
        string[] commands = command.Split('&');
        var message = new Message();

        if (commands.Length >= 2)
            await handler(commands[0], commands[1]);
        else
            Console.WriteLine("Invalid command");
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

async Task SendMessage(string command, string value)
{
    await SendAsync(JsonService.Serialize(new Message() { EndPoint = command, Body = JsonService.Serialize(new SimpleMessage() { Message = value, ClientId = 0, Id = 0 }) }));
}

async Task HandleHall(string command, string value)
{
    await SendAsync(JsonService.Serialize(new Message() { Body = value, EndPoint = command }));
}

async Task SendAsync(string message)
{
    if (!isConnected) return;

    try
    {
        var buffer = Encoding.UTF8.GetBytes(message);
        await client.SendAsync(
            new ArraySegment<byte>(buffer),
            WebSocketMessageType.Text,
            true,
            token.Token);
    }
    catch (Exception ex)
    {
        //Console.WriteLine(ex.Message);
    }
}

async Task ReceiveLoopAsync()
{
    var buffer = new byte[4096];

    try
    {
        while (isConnected && client.State == WebSocketState.Open)
        {
            var result = await client.ReceiveAsync(
                new ArraySegment<byte>(buffer),
                token.Token);

            if (result.MessageType == WebSocketMessageType.Close)
            {
                await DisconnectAsync();
                break;
            }

            var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
            IResult? iResult = null;
            try
            {
                if (connected)
                    iResult = JsonService.Deserialize<Result>(message);
                else
                    iResult = JsonService.Deserialize<EmptyResult>(message);
            }
            catch (Exception ex)
            {
                logService.LogInfo(LogType.Error, ex.Message);
            }
            if (iResult is EmptyResult emptyResult)
            {
                connected = emptyResult.RequestCode == RequestCode.Connected;
                Console.WriteLine($"[Server]: {emptyResult.RequestCode}");
            }
            else if (iResult is Result result1)
            {
                SimpleMessage? message1 = JsonService.Deserialize<SimpleMessage>(result1.Body!);
                Console.WriteLine($"[{message1.ClientId}-{message1.TimeSend}]: {message1.Message}");
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
    finally
    {
        isConnected = false;
    }
}

async Task DisconnectAsync()
{
    try
    {
        await client.CloseAsync(
            WebSocketCloseStatus.NormalClosure,
            "Client disconnect",
            CancellationToken.None);
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
    finally
    {
        token.Cancel();
        isConnected = false;
    }
}
public class Message
{
    public string? Body { get; set; }
    public string EndPoint { get; set; } = null!;
}
