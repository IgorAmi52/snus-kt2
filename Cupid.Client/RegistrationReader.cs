using Cupid.Contracts.Models;

namespace Cupid.Client;

public static class RegistrationReader
{
    public static PersonRegistration Read()
    {
        var username = ReadRequiredText("Username: ", "Username ne sme biti prazan.");
        var city = ReadRequiredText("Grad: ", "Grad ne sme biti prazan.");
        var age = ReadPositiveInt("Godine: ", "Godine moraju biti pozitivan broj bez karaktera.");
        var phone = ReadPhoneNumber("Telefon: ");

        return new PersonRegistration(username, city, age, phone);
    }

    private static string ReadRequiredText(string prompt, string errorMessage)
    {
        while (true)
        {
            Console.Write(prompt);
            var value = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine(errorMessage);
        }
    }

    private static int ReadPositiveInt(string prompt, string errorMessage)
    {
        while (true)
        {
            Console.Write(prompt);
            var value = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Polje ne sme biti prazno.");
                continue;
            }

            if (!int.TryParse(value, out var number))
            {
                Console.WriteLine(errorMessage);
                continue;
            }

            if (number <= 0)
            {
                Console.WriteLine("Broj mora biti pozitivan.");
                continue;
            }

            return number;
        }
    }

    private static string ReadPhoneNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var value = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Telefon ne sme biti prazan.");
                continue;
            }

            value = value.Trim();

            if (value.StartsWith('-'))
            {
                Console.WriteLine("Telefon ne moze biti negativan broj.");
                continue;
            }

            if (!value.All(char.IsDigit))
            {
                Console.WriteLine("Telefon mora biti broj bez karaktera.");
                continue;
            }

            return value;
        }
    }
}
