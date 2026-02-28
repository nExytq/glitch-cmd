using System;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("Ты любишь C#?");
        Console.WriteLine("1 - Да");
        Console.WriteLine("2 - Нет");
        Console.Write("Выберите ответ: ");
        
        string input = Console.ReadLine();
        
        if (input == "2")
        {
            try
            {
                await ProgressBar.Bar(); 
                GetBSOD.bsod();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
        else if (input == "1")
        {
            Console.WriteLine("Отлично! Продолжаем работу!");
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
        else
        {
            System.Console.WriteLine("Тебя это не спасёт.");
            GetBSOD.bsod();
        }
    }
}

public class GetBSOD
{
    [DllImport("ntdll.dll")]
    public static extern uint RtlAdjustPrivilege(int Privilege, bool bEnablePrivilege, bool IsThreadPrivilege, out bool PreviousValue);
    
    [DllImport("ntdll.dll")]
    public static extern uint NtRaiseHardError(uint ErrorStatus, uint NumberOfParameters, uint UnicodeStringParameterMask, IntPtr Parameters, uint ValidResponseOption, out uint Response);

    public static void bsod()
    {
        bool t1;
        uint t2;
        
        //Включаем привилегии для краша
        RtlAdjustPrivilege(19, true, false, out t1);
        
        //вызываем синий экран
        NtRaiseHardError(0xC0000420, 0, 0, IntPtr.Zero, 6, out t2);
    }
}

public class ProgressBar
{
    public static async Task Bar()
    {
        Console.WriteLine("      Загрузка...");
        for (int i = 0; i <= 20; i++)
        {
            Console.Write($"\r[{new string('■', i)}{new string(' ', 20 - i)}] {i * 5}%");
            await Task.Delay(200);
        }
    }
}