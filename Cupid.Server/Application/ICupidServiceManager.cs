using Cupid.Contracts.Models;
using Cupid.Server.Domain.Models;

namespace Cupid.Server.Application;

public interface ICupidServiceManager
{
    RegisteredPerson Register(PersonRegistration registration, string connectionId);

    string ConfirmLastLetter(string connectionId);

    string BlockUser(string connectionId, string usernameToBlock);

    void Disconnect(string connectionId);

    IReadOnlyList<PendingLetter> CreatePendingLetters();

    void CancelPendingLetter(string recipientUsername);
}
