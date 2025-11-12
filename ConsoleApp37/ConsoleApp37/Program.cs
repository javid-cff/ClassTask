using System.Collections.Immutable;
using System.Text;

/*int[] arr = { 3, 28, 15, 140, 87,94 };

Array.Sort(arr);

for (int i = 0;i < arr.Length; i++) 
{
    Console.Write(arr[i] + " ");
}

int min = arr[0];
int max = arr[arr.Length - 1];

Console.WriteLine($"\nEn kicik eded: {min}");
Console.WriteLine($"En boyuk eded: {max}");*/

/*int[] arr = { 3, 28, 15, 140, 87, 94 };

int[] reversedArr = new int[arr.Length];

for (int i = 0; i < arr.Length; i++) 
{
    reversedArr[i] = arr[arr.Length - 1 - i];
}

Console.Write("Tersine cevrilmis array: ");
foreach (int nums in reversedArr) 
{
    Console.Write(nums + " ");
}*/

/*List<int> numbers = new List<int> { 3, 28, 15, 140, 87, 94 };

List<int> evenNumbers = numbers.Where(x => x % 2 == 0).ToList();

Console.Write("Cut ededler: ");
foreach (int number in evenNumbers) 
{
    Console.Write(number + " ");
}*/

/*Console.Write("Gun sec: ");
int dayInput = Convert.ToInt32(Console.ReadLine());

WeekDay day = (WeekDay)dayInput;

bool IsWorkday = IsWorkDay(day);

Console.WriteLine($"{day} is gunudur? {IsWorkday}");

static bool IsWorkDay(WeekDay day)
{
    return day >= WeekDay.Monday && day <= WeekDay.Friday;
}

enum WeekDay 
{
    Monday = 1,
    Tuesday = 2,
    Wednesday = 3,
    Thursday = 4,
    Friday = 5,
    Saturday = 6,
    Sunday = 7,
}*/

/*Point point = new Point(3, 4);

double pifaqor = point.Length();
Console.WriteLine(pifaqor);
public struct Point 
{
    public static double X;
    public static double Y;
    public Point(double x, double y)
    {
        X = x; 
        Y = y;
    }
    public double Length()
    {
        return Math.Sqrt((X * X) + (Y * Y));
    }
}*/

/*IGreeter greeter = new ConsoleGreeter();

string name = Console.ReadLine();
string message = greeter.Greet(name);

Console.WriteLine(message);
public interface IGreeter
{
    string Greet(string name);
}

public class ConsoleGreeter : IGreeter 
{
    public string Greet(string name) 
    {
        return $" Xos gelmisiz, {name}";
    }
}*/

/*string[] arr = { "A", "B" };

bool empty = ContainsNullOrEmpty(arr);

Console.WriteLine(empty);

static bool ContainsNullOrEmpty(string[] array)
{
    foreach (var item in array)
    {
        if (string.IsNullOrEmpty(item))
        {
            return true;
        }
    }
    return false;
}*/

/*List<int> numbers = new List<int> { 2, 2, 4, 6, 7, 6, 8, 4 };

HashSet<int> uniques = new HashSet<int>(numbers);

foreach  (var number in uniques) 
{
    Console.Write(number + " ");
}*/

/*int[] numbers = { 1, 3, 1, 1, 5 };
int targetValue = 1;

List<int> indices = FindIndices(numbers, targetValue);

Console.WriteLine("Hedef deyeri saxliyan indeksler:");
foreach (var index in indices)
{
    Console.Write(index + " ");
}
static List<int> FindIndices(int[] array, int target)
{
    List<int> indices = new List<int>();

    for (int i = 0; i < array.Length; i++)
    {
        if (array[i] == target)
        {
            indices.Add(i);
        }
    }

        return indices;
}*/

/*string sentence = "saLam DUNYa";

string result = CapitalizeWords(sentence);

Console.WriteLine(result);

static string CapitalizeWords(string sentence)
{
    string[] words = sentence.Split(' ');

    StringBuilder sb = new StringBuilder();

    for (int i = 0; i < words.Length; i++)
    {
        words[i] = words[i].ToLower();
        words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1);

        sb.Append(words[i]);

        if (i < words.Length - 1)
        {
            sb.Append(" ");
        }
    }
    return sb.ToString();
}*/

/*public enum OrderStatus
{
    Created,
    Paid,
    Shipped,
    Delivered,
    Cancelled
}

public enum OrderAction
{
    Pay,
    Ship,
    Deliver,
    Cancel
}

public class Program
{
    static void Main()
    {
        Console.WriteLine(Advance(OrderStatus.Created, OrderAction.Pay));
        Console.WriteLine(Advance(OrderStatus.Created, OrderAction.Ship));
        Console.WriteLine(Advance(OrderStatus.Paid, OrderAction.Ship));
        Console.WriteLine(Advance(OrderStatus.Shipped, OrderAction.Deliver));
        Console.WriteLine(Advance(OrderStatus.Paid, OrderAction.Cancel));
    }
    static OrderStatus? Advance(OrderStatus current, OrderAction action)
    {
        switch (current)
        {
            case OrderStatus.Created:
                if (action == OrderAction.Pay)
                    return OrderStatus.Paid;
                break;

            case OrderStatus.Paid:
                if (action == OrderAction.Ship)
                    return OrderStatus.Shipped;
                break;

            case OrderStatus.Shipped:
                if (action == OrderAction.Deliver)
                    return OrderStatus.Delivered;
                break;

            case OrderStatus.Delivered:
                break;

            case OrderStatus.Cancelled:
                break;
        }

        return null;
    }
}*/
