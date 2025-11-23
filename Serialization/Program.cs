using Serialization;
using System;

Magazine? currentMagazine = null;

while (true)
{
    Console.WriteLine("1. Input magazine");
    Console.WriteLine("2. Show magazine");
    Console.WriteLine("3. Serialize magazine");
    Console.WriteLine("4. Deserialize magazine");
    Console.WriteLine("5. Exit");

    string choice = Console.ReadLine() ?? "";
    Console.Clear();

    if (choice == "1")
    {
        currentMagazine = new Magazine();
        Console.Write("Magazine title: ");
        currentMagazine.Title = Console.ReadLine() ?? "";
        Console.Write("Publisher: ");
        currentMagazine.Publisher = Console.ReadLine() ?? "";
        Console.Write("Release date (yyyy-mm-dd): ");
        currentMagazine.ReleaseDate = DateTime.Parse(Console.ReadLine() ?? "");
        Console.Write("Pages: ");
        currentMagazine.Pages = int.Parse(Console.ReadLine() ?? "0");
    }
    else if (choice == "2" && currentMagazine != null)
    {
        currentMagazine.Show();
    }
    else if (choice == "3" && currentMagazine != null)
    {
        Console.Write("Enter file name to save: ");
        string file = Console.ReadLine() ?? "";
        currentMagazine.Serialize(file);
        Console.WriteLine("Magazine serialized successfully.");
    }
    else if (choice == "4")
    {
        Console.Write("Enter file name to load: ");
        string file = Console.ReadLine() ?? "";
        currentMagazine = Magazine.Deserialize(file);
        Console.WriteLine("Magazine deserialized successfully.");
    }
    else if (choice == "5")
    {
        break;
    }

    Console.WriteLine();
}
