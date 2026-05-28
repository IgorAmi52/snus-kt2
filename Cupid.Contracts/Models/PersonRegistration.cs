namespace Cupid.Contracts.Models;

public sealed record PersonRegistration(
    string Username,
    string City,
    int Age,
    string Phone);
