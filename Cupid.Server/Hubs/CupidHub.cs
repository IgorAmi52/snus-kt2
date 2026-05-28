using Cupid.Contracts.Interfaces;
using Cupid.Contracts.Models;
using Cupid.Server.Application;
using Microsoft.AspNetCore.SignalR;

namespace Cupid.Server.Hubs;

public sealed class CupidHub : Hub<IPersonClient>, ICupidService
{
    private readonly ICupidServiceManager _cupid;
    private readonly ILogger<CupidHub> _logger;

    public CupidHub(ICupidServiceManager cupid, ILogger<CupidHub> logger)
    {
        _cupid = cupid;
        _logger = logger;
    }

    public Task InitSinglePerson(PersonRegistration registration)
    {
        ValidateRegistration(registration);

        var registered = _cupid.Register(registration, Context.ConnectionId);
        _logger.LogInformation("{Username} registered from {City}", registered.Username, registered.City);

        return Task.CompletedTask;
    }

    public Task ConfirmLastLetter()
    {
        var username = _cupid.ConfirmLastLetter(Context.ConnectionId);
        _logger.LogInformation("{Username} confirmed the last letter", username);

        return Task.CompletedTask;
    }

    public Task BlockUser(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new HubException("Username za blokiranje ne sme biti prazan.");
        }

        var currentUsername = _cupid.BlockUser(Context.ConnectionId, username);
        _logger.LogInformation("{Username} blocked {BlockedUsername}", currentUsername, username.Trim());

        return Task.CompletedTask;
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        _cupid.Disconnect(Context.ConnectionId);
        return base.OnDisconnectedAsync(exception);
    }

    private static void ValidateRegistration(PersonRegistration registration)
    {
        if (string.IsNullOrWhiteSpace(registration.Username))
        {
            throw new HubException("Username ne sme biti prazan.");
        }

        if (string.IsNullOrWhiteSpace(registration.City))
        {
            throw new HubException("Grad ne sme biti prazan.");
        }

        if (registration.Age <= 0)
        {
            throw new HubException("Godine moraju biti pozitivan broj.");
        }

        if (string.IsNullOrWhiteSpace(registration.Phone))
        {
            throw new HubException("Broj telefona ne sme biti prazan.");
        }
    }
}
