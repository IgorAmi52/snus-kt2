using Cupid.Contracts.Interfaces;
using Cupid.Contracts.Models;
using Cupid.Client;
using Microsoft.AspNetCore.SignalR.Client;

const string DefaultHubUrl = "http://localhost:5000/cupid";

Console.Clear();

var hubUrl = args.Length > 0 ? args[0] : DefaultHubUrl;
var console = new ConsoleWriter();
var hasUnconfirmedLetter = false;

console.ShowHeader(hubUrl);

var registration = RegistrationReader.Read();

var connection = new HubConnectionBuilder()
    .WithUrl(hubUrl)
    .WithAutomaticReconnect()
    .Build();

connection.On<LoveLetter>(nameof(IPersonClient.ReceiveLoveLetter), letter =>
{
    hasUnconfirmedLetter = true;
    console.ShowLoveLetter(letter);
});

connection.Reconnected += async _ =>
{
    await connection.InvokeAsync(nameof(ICupidService.InitSinglePerson), registration);
    console.ShowReconnected();
};

await connection.StartAsync();
await connection.InvokeAsync(nameof(ICupidService.InitSinglePerson), registration);

console.ShowRegistrationSuccess();

while (true)
{
    var input = Console.ReadLine();

    if (input is null)
    {
        continue;
    }

    input = input.Trim();

    if (input.Equals("/exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    if (input.StartsWith("/block ", StringComparison.OrdinalIgnoreCase))
    {
        await BlockUser(input["/block ".Length..].Trim());
        console.ShowPrompt();
        continue;
    }

    if (hasUnconfirmedLetter)
    {
        await connection.InvokeAsync(nameof(ICupidService.ConfirmLastLetter));
        hasUnconfirmedLetter = false;
        console.ShowLine("Pismo je potvrdjeno.");
        console.ShowPrompt();
        continue;
    }

    if (!string.IsNullOrWhiteSpace(input))
    {
        console.ShowLine("Nepoznata komanda. Dostupno: /block username, /exit");
    }

    console.ShowPrompt();
}

await connection.DisposeAsync();

async Task BlockUser(string username)
{
    if (string.IsNullOrWhiteSpace(username))
    {
        console.ShowLine("Unesite username koji zelite da blokirate.");
        return;
    }

    try
    {
        await connection.InvokeAsync(nameof(ICupidService.BlockUser), username);
        console.ShowLine($"Blokiran korisnik: {username}");
    }
    catch (Exception exception)
    {
        console.ShowLine($"Blokiranje nije uspelo: {exception.Message}");
    }
}
