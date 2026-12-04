using Obsługiwania_plików;
using System.Text.Json;

try
{
    Console.WriteLine("Podaj Imie");
    string imie = Console.ReadLine()!;

    Console.WriteLine("Podaj nazwisko");
    string nazwisko = Console.ReadLine()!;

    if (!imie.All(char.IsLetter) || !nazwisko.All(char.IsLetter)
        || imie == "" || nazwisko == "")
    {
        throw new FormatException("Dozwolone są tylko litery!");
    }

    if (File.Exists("./text.txt"))
    {
        File.WriteAllText("./text.txt", $"{imie} {nazwisko}");
    }
    else
    {
        File.AppendAllText("./text.txt", $"{imie} {nazwisko}");
    }

    string czytanie = File.ReadAllText("./text.txt");
    Console.WriteLine(czytanie);
}
catch (FormatException e)
{
    Console.WriteLine($"Zły format. {e.Message}");
}

/* File.Delete("./text.txt");*/
Pracownik prac1 = new("Zbigniew", "Kowalski", true, 9);
string json = JsonSerializer.Serialize(prac1);
File.WriteAllText("./text.json", json);
string czytanieJson = File.ReadAllText("./text.json");
Console.WriteLine(czytanieJson);
Pracownik prac2 = JsonSerializer.Deserialize<Pracownik>(czytanieJson)!;

Console.WriteLine(prac2.Imie);
Console.WriteLine(prac2.Nazwisko);
Console.WriteLine(prac2.Czydoswiadczony);
Console.WriteLine(prac2.Ocena);
