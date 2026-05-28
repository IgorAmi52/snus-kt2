using Cupid.Contracts.Models;
using Cupid.Server.Domain.Models;

namespace Cupid.Server.Application;

public interface IPersonRepository
{
    RegisteredPerson Register(PersonRegistration registration, string connectionId);

    RegisteredPerson GetByConnectionId(string connectionId);

    IReadOnlyList<RegisteredPerson> GetPeopleSnapshot();

    bool TryMarkLetterPending(string username, string connectionId);

    void ConfirmLastLetter(string username);

    void BlockUser(string username, string usernameToBlock);

    void Disconnect(string connectionId);

    void CancelPendingLetter(string username);
}
