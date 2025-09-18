using System.Text;

namespace PatikaDiziler;

public static class InputHelper
{
    // Türkçe karakterler düzgün çıksın:
    public static void Hazirla()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
    }

    public static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine()?.Trim() ?? "";
            if (!string.IsNullOrEmpty(s)) return s;
            Console.WriteLine("Boş bırakılamaz. Lütfen tekrar girin.");
        }
    }

    public static int ReadInt(string prompt, int? min = null, int? max = null)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();
            if (int.TryParse(s, out int val))
            {
                if (min.HasValue && val < min.Value)
                {
                    Console.WriteLine($"En az {min.Value} olmalı.");
                    continue;
                }
                if (max.HasValue && val > max.Value)
                {
                    Console.WriteLine($"En çok {max.Value} olabilir.");
                    continue;
                }
                return val;
            }
            Console.WriteLine("Sayısal değer girin.");
        }
    }

    public static bool ReadEvetHayir(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (E/H): ");
            var s = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
            if (s is "E" or "EVET") return true;
            if (s is "H" or "HAYIR") return false;
            Console.WriteLine("Lütfen E veya H girin.");
        }
    }
}
