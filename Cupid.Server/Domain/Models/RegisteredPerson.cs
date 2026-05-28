namespace Cupid.Server.Domain.Models;

public sealed class RegisteredPerson
{
    public RegisteredPerson(
        string username,
        string city,
        int age,
        string phone,
        string? connectionId,
        bool hasUnconfirmedLetter = false,
        IEnumerable<string>? blockedUsers = null)
    {
        Username = username;
        City = city;
        Age = age;
        Phone = phone;
        ConnectionId = connectionId;
        HasUnconfirmedLetter = hasUnconfirmedLetter;

        if (blockedUsers is not null)
        {
            foreach (var blockedUser in blockedUsers)
            {
                BlockedUsers.Add(blockedUser);
            }
        }
    }

    public string Username { get; }

    public string City { get; }

    public int Age { get; }

    public string Phone { get; }

    public string? ConnectionId { get; set; }

    public bool HasUnconfirmedLetter { get; set; }

    public HashSet<string> BlockedUsers { get; } = new(StringComparer.OrdinalIgnoreCase);

    public RegisteredPerson Copy()
    {
        return new RegisteredPerson(
            Username,
            City,
            Age,
            Phone,
            ConnectionId,
            HasUnconfirmedLetter,
            BlockedUsers);
    }
}
