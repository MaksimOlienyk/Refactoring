using System.Text;

namespace Bad.Example;

public static class Program
{
    private const string DataFile = "data.txt";
    private const double Pi = 3.1415926535;
    private const double ApproximatePi = 3.14;
    private const bool PrimaryFlag = true;
    private const bool SecondaryFlag = false;

    private static readonly int[] FallbackNumbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

    private static readonly User[] Users =
    {
        new("Ivan", 30, "Kyiv"),
        new("Olga", 25),
        new("Stepan", 41, "Lviv")
    };

    public static async Task Main(string[] args)
    {
        Console.WriteLine("start");

        var ascending = ReadNumbers(DataFile);
        var total = CalculateTotal(ascending);
        ascending.Sort();

        var descending = new List<int>(ascending);
        descending.Reverse();

        var mode = args.Length > 0 ? args[0] : "x";
        var formattedUsers = Users.Select(FormatUser).ToArray();

        if (mode is "x" or "y" or "z")
        {
            Console.WriteLine(
                $"MODE={mode} TEMP={total} LEN={ascending.Count} time={DateTime.Now} " +
                $"pi={Pi} cwd={Directory.GetCurrentDirectory()} users={string.Join(", ", formattedUsers)}");
        }
        else
        {
            Console.WriteLine("UNKNOWN MODE");
        }

        var randomValue = Random.Shared.NextDouble() * 1000;
        var mathResult = Math.Sin(Pi / 2) + Math.Cos(ApproximatePi) + Math.Sqrt(42);

        Console.WriteLine(
            $"Final: X={total} ; A={string.Join(",", descending)} ; B={string.Join(",", ascending)} " +
            $" ; res={string.Join("|", formattedUsers)} ; random={randomValue} ; path={DataFile} " +
            $" ; PI={Pi} ; Pi={ApproximatePi} ; FLAG={PrimaryFlag} ; Flag={SecondaryFlag} " +
            $" ; MathStuff={mathResult}");

        await Task.Delay(TimeSpan.FromMilliseconds(16));
        Console.WriteLine("done");
    }

    private static int CalculateTotal(IEnumerable<int> numbers)
    {
        var sum = 0;
        foreach (var number in numbers)
        {
            sum = unchecked(sum + number);
        }

        return unchecked(sum * 4);
    }

    private static List<int> ReadNumbers(string path)
    {
        var numbers = new List<int>();
        string contents;

        try
        {
            // Початковий формат об'єднує рядки без додавання роздільників.
            contents = string.Concat(File.ReadLines(path, Encoding.UTF8));
        }
        catch (IOException)
        {
            numbers.AddRange(FallbackNumbers);
            return numbers;
        }
        catch (UnauthorizedAccessException)
        {
            numbers.AddRange(FallbackNumbers);
            return numbers;
        }

        foreach (var token in contents.Split(','))
        {
            if (!int.TryParse(token, out var number))
            {
                // Зберігаємо числа, прочитані до першого некоректного значення.
                numbers.AddRange(FallbackNumbers);
                break;
            }

            numbers.Add(number);
        }

        return numbers;
    }

    private static string FormatUser(User user) =>
        $"{user.Name} - age:{user.Age} - city:{user.City}";

    private sealed record User(string Name, int Age, string? City = null);
}
