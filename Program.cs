using System;
using System.Collections.Generic;
using System.Linq;

public class Firm
{
    public string Name { get; set; }
    public DateTime FoundationDate { get; set; }
    public string BusinessProfile { get; set; }
    public string DirectorFullName { get; set; }
    public int EmployeeCount { get; set; }
    public string Address { get; set; }

    public override string ToString()
    {
        return $"Назва: {Name} | Профіль: {BusinessProfile} | Директор: {DirectorFullName} | Співробітники: {EmployeeCount} | Адреса: {Address} | Засновано: {FoundationDate.ToShortDateString()}";
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<Firm> firms = new List<Firm>
        {
            new Firm { Name = "Good Food", FoundationDate = new DateTime(2020, 5, 10), BusinessProfile = "Кейтеринг", DirectorFullName = "John Smith", EmployeeCount = 50, Address = "Kyiv" },
            new Firm { Name = "Tech Global", FoundationDate = new DateTime(2023, 1, 15), BusinessProfile = "IT", DirectorFullName = "Jane White", EmployeeCount = 150, Address = "London" },
            new Firm { Name = "Marketing Pro", FoundationDate = new DateTime(2025, 10, 10), BusinessProfile = "Маркетинг", DirectorFullName = "Alex Green", EmployeeCount = 80, Address = "Lviv" },
            new Firm { Name = "White Solutions", FoundationDate = new DateTime(2021, 8, 22), BusinessProfile = "IT", DirectorFullName = "Robert Black", EmployeeCount = 350, Address = "New York" },
            new Firm { Name = "Fresh Food Factory", FoundationDate = DateTime.Now.AddDays(-123), BusinessProfile = "Виробництво", DirectorFullName = "Anna White", EmployeeCount = 200, Address = "London" },
            new Firm { Name = "Ad Agency", FoundationDate = new DateTime(2018, 3, 5), BusinessProfile = "Маркетинг", DirectorFullName = "Michael Brown", EmployeeCount = 120, Address = "London" }
        };

        PrintFirms("1. Всі фірми:", firms);

        PrintFirms("2. Фірми, у яких в назві є слово 'Food':", firms.Where(f => f.Name.Contains("Food")));

        PrintFirms("3. Фірми, які працюють у галузі 'Маркетинг':", firms.Where(f => f.BusinessProfile == "Маркетинг"));

        PrintFirms("4. Фірми, які працюють у галузі 'Маркетинг' або 'IT':", firms.Where(f => f.BusinessProfile == "Маркетинг" || f.BusinessProfile == "IT"));

        PrintFirms("5. Фірми з кількістю співробітників, більшою за 100:", firms.Where(f => f.EmployeeCount > 100));

        PrintFirms("6. Фірми з кількістю співробітників у діапазоні від 100 до 300:", firms.Where(f => f.EmployeeCount >= 100 && f.EmployeeCount <= 300));

        PrintFirms("7. Фірми, які знаходяться в Лондоні:", firms.Where(f => f.Address.Contains("London")));

        PrintFirms("8. Фірми, у яких прізвище директора 'White':", firms.Where(f => f.DirectorFullName.EndsWith("White")));

        PrintFirms("9. Фірми, які засновані більше двох років тому:", firms.Where(f => f.FoundationDate <= DateTime.Now.AddYears(-2)));

        PrintFirms("10. Фірми з дня заснування яких минуло 123 дні:", firms.Where(f => (DateTime.Now.Date - f.FoundationDate.Date).TotalDays == 123));

        PrintFirms("11. Фірми, у яких прізвище директора 'Black' і назва містить 'White':", firms.Where(f => f.DirectorFullName.EndsWith("Black") && f.Name.Contains("White")));
    }

    static void PrintFirms(string title, IEnumerable<Firm> firmsCollection)
    {
        Console.WriteLine($"\n=== {title} ===");
        var list = firmsCollection.ToList();

        if (list.Count == 0)
        {
            Console.WriteLine("  [Не знайдено жодної фірми за цим критерієм]");
            return;
        }

        foreach (var firm in list)
        {
            Console.WriteLine(firm);
        }
    }
}