using System.Security.Cryptography;
using Cupid.Server.Domain.Models;

namespace Cupid.Server.Domain.Services;

public sealed class MatchmakingService
{
    public RegisteredPerson? FindBestSender(
        RegisteredPerson recipient,
        IEnumerable<RegisteredPerson> people)
    {
        return people
            .Where(candidate => CanSendLetter(candidate, recipient))
            .Select(candidate => new
            {
                Person = candidate,
                Score = CalculateScore(candidate, recipient)
            })
            .OrderByDescending(candidate => candidate.Score)
            .FirstOrDefault()
            ?.Person;
    }

    private static int CalculateScore(RegisteredPerson sender, RegisteredPerson recipient)
    {
        var score = RandomNumberGenerator.GetInt32(0, 101);

        if (sender.City.Equals(recipient.City, StringComparison.OrdinalIgnoreCase))
        {
            score += 30;
        }

        if (Math.Abs(sender.Age - recipient.Age) <= 2)
        {
            score += 20;
        }

        return score;
    }

    private static bool CanSendLetter(RegisteredPerson sender, RegisteredPerson recipient)
    {
        return sender.ConnectionId is not null
               && !sender.Username.Equals(recipient.Username, StringComparison.OrdinalIgnoreCase)
               && !recipient.BlockedUsers.Contains(sender.Username);
    }
}
