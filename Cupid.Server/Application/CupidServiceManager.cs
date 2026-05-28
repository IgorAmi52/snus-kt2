using Cupid.Contracts.Models;
using Cupid.Server.Domain.Models;
using Cupid.Server.Domain.Services;

namespace Cupid.Server.Application;

public sealed class CupidServiceManager : ICupidServiceManager
{
    private readonly IPersonRepository _people;
    private readonly MatchmakingService _matchmaking;
    private readonly LoveLetterFactory _letterFactory;

    public CupidServiceManager(
        IPersonRepository people,
        MatchmakingService matchmaking,
        LoveLetterFactory letterFactory)
    {
        _people = people;
        _matchmaking = matchmaking;
        _letterFactory = letterFactory;
    }

    public RegisteredPerson Register(PersonRegistration registration, string connectionId)
    {
        return _people.Register(registration, connectionId);
    }

    public string ConfirmLastLetter(string connectionId)
    {
        var person = _people.GetByConnectionId(connectionId);
        _people.ConfirmLastLetter(person.Username);

        return person.Username;
    }

    public string BlockUser(string connectionId, string usernameToBlock)
    {
        var person = _people.GetByConnectionId(connectionId);
        var blockedUsername = usernameToBlock.Trim();

        if (person.Username.Equals(blockedUsername, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Ne mozete blokirati sami sebe.");
        }

        _people.BlockUser(person.Username, blockedUsername);
        return person.Username;
    }

    public void Disconnect(string connectionId)
    {
        _people.Disconnect(connectionId);
    }

    public IReadOnlyList<PendingLetter> CreatePendingLetters()
    {
        var people = _people.GetPeopleSnapshot();
        var pendingLetters = new List<PendingLetter>();

        foreach (var recipient in people.Where(person => person.ConnectionId is not null && !person.HasUnconfirmedLetter))
        {
            var sender = _matchmaking.FindBestSender(recipient, people);

            if (sender is null || recipient.ConnectionId is null)
            {
                continue;
            }

            if (!_people.TryMarkLetterPending(recipient.Username, recipient.ConnectionId))
            {
                continue;
            }

            pendingLetters.Add(new PendingLetter(
                recipient.Username,
                recipient.ConnectionId,
                _letterFactory.CreateFrom(sender)));
        }

        return pendingLetters;
    }

    public void CancelPendingLetter(string recipientUsername)
    {
        _people.CancelPendingLetter(recipientUsername);
    }
}
