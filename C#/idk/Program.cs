using System;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace SimplePortChecker
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("ПРОСТАЯ ПРОВЕРКА ПОРТА");
            Console.WriteLine("======================");
            
            // Ввод IP адреса
            Console.Write("Введите IP адрес или домен: ");
            string host = Console.ReadLine();
            
            // Ввод порта
            Console.Write("Введите номер порта: ");
            int port = int.Parse(Console.ReadLine());
            
            // Проверяем
            Console.Write($"\nПроверка порта {port} на {host}... ");
            
            bool isOpen = await IsPortOpen(host, port, 3000); // 3 секунды таймаут
            
            if (isOpen)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("ОТКРЫТ");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ЗАКРЫТ");
                Console.ResetColor();
            }
            
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
        
        static async Task<bool> IsPortOpen(string host, int port, int timeoutMs)
        {
            try
            {
                using (var client = new TcpClient())
                {
                    var connectTask = client.ConnectAsync(host, port);
                    var timeoutTask = Task.Delay(timeoutMs);
                    
                    var completedTask = await Task.WhenAny(connectTask, timeoutTask);
                    
                    if (completedTask == timeoutTask)
                        return false;
                    
                    await connectTask;
                    return client.Connected;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}