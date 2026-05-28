using Cupid.Contracts.Models;

namespace Cupid.Client;

public sealed class ConsoleWriter
{
    private readonly object _sync = new();

    public void ShowHeader(string hubUrl)
    {
        lock (_sync)
        {
            Console.WriteLine("Haoticni Kupidon - osoba");
            Console.WriteLine($"Server: {hubUrl}");
            Console.WriteLine();
        }
    }

    public void ShowRegistrationSuccess()
    {
        lock (_sync)
        {
            Console.WriteLine();
            Console.WriteLine("Prijava uspesna. Komande: /block username, /exit");
            ShowPromptUnsafe();
        }
    }

    public void ShowReconnected()
    {
        lock (_sync)
        {
            Console.WriteLine();
            Console.WriteLine("Ponovo ste povezani i prijavljeni.");
            ShowPromptUnsafe();
        }
    }

    public void ShowLoveLetter(LoveLetter letter)
    {
        lock (_sync)
        {
            Console.WriteLine();
            Console.WriteLine("Stiglo je ljubavno pismo!");
            Console.WriteLine($"Od: {letter.SenderUsername}");
            Console.WriteLine($"Grad: {letter.SenderCity}");
            Console.WriteLine($"Godine: {letter.SenderAge}");

            if (!string.IsNullOrWhiteSpace(letter.SenderPhone))
            {
                Console.WriteLine($"Telefon: {letter.SenderPhone}");
            }

            Console.WriteLine($"Poruka: {letter.Message}");
            Console.WriteLine("Pritisnite Enter za potvrdu prijema ili unesite /block username.");
            ShowPromptUnsafe();
        }
    }

    public void ShowLine(string message)
    {
        lock (_sync)
        {
            Console.WriteLine(message);
        }
    }

    public void ShowPrompt()
    {
        lock (_sync)
        {
            ShowPromptUnsafe();
        }
    }

    private static void ShowPromptUnsafe()
    {
        Console.Write("> ");
    }
}
