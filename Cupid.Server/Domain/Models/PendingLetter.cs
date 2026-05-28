using Cupid.Contracts.Models;

namespace Cupid.Server.Domain.Models;

public sealed record PendingLetter(
    string RecipientUsername,
    string RecipientConnectionId,
    LoveLetter Letter);
