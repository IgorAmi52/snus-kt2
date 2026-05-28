using Cupid.Contracts.Interfaces;
using Cupid.Server.Application;
using Cupid.Server.Hubs;
using Cupid.Server.Options;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;

namespace Cupid.Server.Workers;

public sealed class CupidWorker : BackgroundService
{
    private readonly ICupidServiceManager _cupid;
    private readonly IHubContext<CupidHub, IPersonClient> _hubContext;
    private readonly CupidOptions _options;
    private readonly ILogger<CupidWorker> _logger;

    public CupidWorker(
        ICupidServiceManager cupid,
        IHubContext<CupidHub, IPersonClient> hubContext,
        IOptions<CupidOptions> options,
        ILogger<CupidWorker> logger)
    {
        _cupid = cupid;
        _hubContext = hubContext;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var intervalSeconds = Math.Max(1, _options.IntervalSeconds);
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(intervalSeconds));

        _logger.LogInformation("Cupid worker started. Interval: {IntervalSeconds}s", intervalSeconds);

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await SendLetters(stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Cupid worker stopped.");
        }
    }

    private async Task SendLetters(CancellationToken stoppingToken)
    {
        var pendingLetters = _cupid.CreatePendingLetters();

        foreach (var pendingLetter in pendingLetters)
        {
            try
            {
                await _hubContext.Clients
                    .Client(pendingLetter.RecipientConnectionId)
                    .ReceiveLoveLetter(pendingLetter.Letter);

                _logger.LogInformation(
                    "Sent love letter from {Sender} to {Recipient}",
                    pendingLetter.Letter.SenderUsername,
                    pendingLetter.RecipientUsername);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                _cupid.CancelPendingLetter(pendingLetter.RecipientUsername);
                _logger.LogWarning(
                    exception,
                    "Failed to send love letter to {Recipient}",
                    pendingLetter.RecipientUsername);
            }
        }
    }
}
