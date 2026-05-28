using System.Security.Cryptography;
using Cupid.Contracts.Models;
using Cupid.Server.Domain.Models;

namespace Cupid.Server.Domain.Services;

public sealed class LoveLetterFactory
{
    private static readonly string[] Messages =
    [
        "Radujem se našem susretu!",
        "Želim da se upoznamo.",
        "Nisam zainteresovan/a za upoznavanje."
    ];

    private const string NotInterestedMessage = "Nisam zainteresovan/a za upoznavanje.";

    public LoveLetter CreateFrom(RegisteredPerson sender)
    {
        var message = Messages[RandomNumberGenerator.GetInt32(Messages.Length)];
        var senderPhone = message == NotInterestedMessage ? null : sender.Phone;

        return new LoveLetter(sender.Username, sender.City, sender.Age, senderPhone, message);
    }
}
