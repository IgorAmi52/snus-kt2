using Cupid.Contracts.Models;
using Cupid.Server.Application;
using Cupid.Server.Domain.Models;

namespace Cupid.Server.Infrastructure;

public sealed class InMemoryPersonRepository : IPersonRepository
{
    private readonly object _sync = new();
    private readonly Dictionary<string, RegisteredPerson> _people = new(StringComparer.OrdinalIgnoreCase);

    public RegisteredPerson Register(PersonRegistration registration, string connectionId)
    {
        var username = registration.Username.Trim();

        lock (_sync)
        {
            var person = new RegisteredPerson(
                username,
                registration.City.Trim(),
                registration.Age,
                registration.Phone.Trim(),
                connectionId);

            if (_people.TryGetValue(username, out var existing))
            {
                foreach (var blockedUser in existing.BlockedUsers)
                {
                    person.BlockedUsers.Add(blockedUser);
                }
            }

            _people[username] = person;
            return person.Copy();
        }
    }

    public RegisteredPerson GetByConnectionId(string connectionId)
    {
        lock (_sync)
        {
            return _people.Values.FirstOrDefault(person => person.ConnectionId == connectionId)?.Copy()
                   ?? throw new InvalidOperationException("Prvo se morate prijaviti preko InitSinglePerson.");
        }
    }

    public IReadOnlyList<RegisteredPerson> GetPeopleSnapshot()
    {
        lock (_sync)
        {
            return _people.Values
                .Select(person => person.Copy())
                .ToArray();
        }
    }

    public bool TryMarkLetterPending(string username, string connectionId)
    {
        lock (_sync)
        {
            if (!_people.TryGetValue(username, out var person))
            {
                return false;
            }

            if (person.ConnectionId != connectionId || person.HasUnconfirmedLetter)
            {
                return false;
            }

            person.HasUnconfirmedLetter = true;
            return true;
        }
    }

    public void ConfirmLastLetter(string username)
    {
        lock (_sync)
        {
            if (_people.TryGetValue(username, out var person))
            {
                person.HasUnconfirmedLetter = false;
            }
        }
    }

    public void BlockUser(string username, string usernameToBlock)
    {
        lock (_sync)
        {
            if (_people.TryGetValue(username, out var person))
            {
                person.BlockedUsers.Add(usernameToBlock);
            }
        }
    }

    public void Disconnect(string connectionId)
    {
        lock (_sync)
        {
            var person = _people.Values.FirstOrDefault(p => p.ConnectionId == connectionId);

            if (person is null)
            {
                return;
            }

            person.ConnectionId = null;
            person.HasUnconfirmedLetter = false;
        }
    }

    public void CancelPendingLetter(string username)
    {
        lock (_sync)
        {
            if (_people.TryGetValue(username, out var person))
            {
                person.HasUnconfirmedLetter = false;
            }
        }
    }
}
