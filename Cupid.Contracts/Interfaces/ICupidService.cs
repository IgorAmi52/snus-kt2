using Cupid.Contracts.Models;

namespace Cupid.Contracts.Interfaces;

public interface ICupidService
{
    Task InitSinglePerson(PersonRegistration registration);

    Task ConfirmLastLetter();

    Task BlockUser(string username);
}
