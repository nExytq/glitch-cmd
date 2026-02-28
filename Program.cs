using System;
using System.Text;
using System.Threading;

class Program
{
    static Random rnd = new Random();

    static int width;
    static int height;
    static string[] buffer;

    static readonly char[] chaosChars =
        "ԱԲԳԴԵԶԷԸԹԺԻԼԽԾԿՀՁ█ՂՃՄՅՆՇՈՉՊՋ█ՌՎՐ█ՑՒՓՔՖբ█դեէը█թժիլխծկձղճմյնշչպջվտրւփ█ֆABCDEFGHIJKLMNOPQRSTUVWXYZ▒░▓█abcdefghijklmnopqrstuvwxyz0123456789/-_:\\|#▒░▓█".ToCharArray();

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.CursorVisible = false;

        width = Console.WindowWidth;
        height = Console.WindowHeight;

        buffer = new string[height];

        for (int i = 0; i < height; i++)
            buffer[i] = RandomLine();

        while (true)
        {
            Tick();
            Render();
            Thread.Sleep(20);
        }
    }


    static void Tick()
    {
        for (int i = 0; i < height; i++)
        {
            int roll = rnd.Next(100);

            if (roll < 30)
            {
                // Полная перегенерация строки
                buffer[i] = RandomLine();
            }
            else if (roll < 70)
            {
                // Мутация строки
                buffer[i] = MutateLine(buffer[i]);
            }
            else if (roll < 90)
            {
                // Наложение другой строки
                int other = rnd.Next(height);
                buffer[i] = Overlay(buffer[i], buffer[other]);
            }
            else
            {
                // Пустота
                buffer[i] = new string(' ', width);
            }
        }
    }

    static void Render()
    {
        Console.SetCursorPosition(0, 0);

        for (int i = 0; i < height; i++)
        {
            Console.Write(buffer[i]);
        }
    }

    static string RandomLine()
    {
        int len = rnd.Next(width / 2, width);
        var sb = new StringBuilder(width);

        for (int i = 0; i < len; i++)
            sb.Append(chaosChars[rnd.Next(chaosChars.Length)]);

        while (sb.Length < width)
            sb.Append(' ');

        return sb.ToString();
    }

    static string MutateLine(string line)
    {
        char[] chars = line.ToCharArray();

        int mutations = rnd.Next(1, width / 10);

        for (int i = 0; i < mutations; i++)
        {
            int pos = rnd.Next(width);
            chars[pos] = chaosChars[rnd.Next(chaosChars.Length)];
        }

        return new string(chars);
    }

    static string Overlay(string a, string b)
    {
        char[] result = a.ToCharArray();

        for (int i = 0; i < width; i++)
        {
            if (rnd.NextDouble() < 0.3 && i < b.Length)
                result[i] = b[i];
        }

        return new string(result);
    }
}