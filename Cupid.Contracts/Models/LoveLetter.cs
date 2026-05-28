namespace Cupid.Contracts.Models;

public sealed record LoveLetter(
    string SenderUsername,
    string SenderCity,
    int SenderAge,
    string? SenderPhone,
    string Message);
