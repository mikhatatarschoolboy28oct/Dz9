using System;
using System.Text;

public interface ICipher
{
    string Encode(string text);
    string Decode(string text);
}

public class ACipher : ICipher
{
    private const string Upper = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
    private const string Lower = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
    private const int N = 33;

    private static string Shift(string text, int step)
    {
        var sb = new StringBuilder();
        foreach (char c in text)
        {
            int i = Upper.IndexOf(c);
            if (i >= 0)
            {
                sb.Append(Upper[(i + step + N) % N]);
                continue;
            }

            i = Lower.IndexOf(c);
            if (i >= 0)
                sb.Append(Lower[(i + step + N) % N]);
            else
                sb.Append(c);
        }
        return sb.ToString();
    }

    public string Encode(string text) => Shift(text, 1);
    public string Decode(string text) => Shift(text, -1);
}

public class BCipher : ICipher
{
    private const string Upper = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
    private const string Lower = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
    private const int N = 33;

    private static string Mirror(string text)
    {
        var sb = new StringBuilder();
        foreach (char c in text)
        {
            int i = Upper.IndexOf(c);
            if (i >= 0)
            {
                sb.Append(Upper[N - 1 - i]);
                continue;
            }

            i = Lower.IndexOf(c);
            if (i >= 0)
                sb.Append(Lower[N - 1 - i]);
            else
                sb.Append(c);
        }
        return sb.ToString();
    }

    public string Encode(string text) => Mirror(text);
    public string Decode(string text) => Mirror(text);
}

public class Program
{
    private static void Demo(string name, ICipher cipher, string source)
    {
        string encoded = cipher.Encode(source);
        string decoded = cipher.Decode(encoded);

        Console.WriteLine($"=== {name} ===");
        Console.WriteLine($"Исходная строка:  {source}");
        Console.WriteLine($"Зашифрованная:    {encoded}");
        Console.WriteLine($"Расшифрованная:   {decoded}");
        Console.WriteLine($"Совпадает с исходной: {source == decoded}");
        Console.WriteLine();
    }

    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string text = "Привет, Мир! Съешь ещё этих мягких булок, Ёж.";

        ICipher a = new ACipher();
        ICipher b = new BCipher();

        Demo("ACipher (сдвиг на 1)", a, text);
        Demo("BCipher (зеркальная замена)", b, text);

        Console.WriteLine("А -> " + a.Encode("А"));
        Console.WriteLine("В -> " + b.Encode("В"));
    }
}