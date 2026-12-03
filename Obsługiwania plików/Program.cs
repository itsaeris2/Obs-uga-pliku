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

File.Delete("./text.txt");