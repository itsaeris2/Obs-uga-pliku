try
{
    Console.WriteLine("Podaj Imie");
    string imie = Console.ReadLine()!;
    Console.WriteLine("Podaj nazwisko");
    string nazwisko = Console.ReadLine()!;
    if (File.Exists("./text.txt"))
    {
        File.WriteAllText("./text.txt", $"{imie} {nazwisko}");
    }
    else 
    {
        File.AppendAllText("./text.txt", $"{imie} {nazwisko}");
    }
    string czytanie = File.ReadAllText("./text.txt");
    Console.WriteLine("./text.txt", $"{int.Parse(czytanie)}");

}
catch (FormatException e)
{
    Console.WriteLine($"Zły format. {e.Message} ");
}

File.Delete("./text.txt");