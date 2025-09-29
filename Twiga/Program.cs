// See https://aka.ms/new-console-template for more information
using System.Diagnostics;
using Humanizer;
using System.IO;

Console.WriteLine("Hello, World!");

static void HumanizeQuanties()
{
    Console.WriteLine("case".ToQuantity(0));
    Console.WriteLine("case".ToQuantity(1));
    Console.WriteLine("case".ToQuantity(5));
}

static void HumanizeDates()
{
    Console.WriteLine(DateTime.UtcNow.AddHours(-24).Humanize());
    Console.WriteLine(DateTime.UtcNow.AddHours(-2).Humanize());
    Console.WriteLine(TimeSpan.FromDays(1).Humanize());
    Console.WriteLine(TimeSpan.FromDays(16).Humanize());
}

Console.WriteLine("Quantities");
HumanizeQuanties();

Console.WriteLine("\nDate/Time Manupulation");
HumanizeDates();

int result = Fibonacci(5);
Console.WriteLine(result);

Debug.WriteLine($"Entering {nameof(Fibonacci)} medthod");
static int Fibonacci(int n)
{
    Debug.WriteLine($"We are looking for the {n}th number");

    int n1 = 0;
    int n2 = 1;
    int sum;

    for (int i = 2; i <= n; i++)
    {
        sum = n1 + n2;
        n1 = n2;
        n2 = sum;
    }
    Debug.Assert(n2 == 5, "The return value is not 5 and it should be");
    return n == 0 ? n1 : n2;
}


static int IntergerDivide(int dividend, int divisor)
{
    Debug.Assert(divisor != 0, $"{nameof(divisor)} is 0 and will cause an exception.");
    return dividend / divisor;
}

IntergerDivide(10, 1);

IEnumerable<string> listOfDirectories = Directory.EnumerateDirectories("C:\\Users\\emkay\\OneDrive\\Documents");

foreach (var dir in listOfDirectories)
{
    Console.WriteLine(dir);
}

IEnumerable<string> files = Directory.EnumerateFiles("C:\\Users\\emkay\\OneDrive\\Documents");
foreach (var file in files)
{
    Console.WriteLine(file);
}

// Search all files with a .txt extension 

IEnumerable<String> allFilesInAllFolders = Directory.EnumerateFiles("C:\\Users\\emkay\\OneDrive\\Documents", "*.txt", SearchOption.AllDirectories);

foreach (var file in allFilesInAllFolders)
{
    Console.WriteLine(file);
}

