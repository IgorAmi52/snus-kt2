using Cupid.Contracts.Models;

namespace Cupid.Contracts.Interfaces;

public interface IPersonClient
{
    Task ReceiveLoveLetter(LoveLetter letter);
}
