using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

class Program
{
    // Токен бота
    private static readonly string BotToken = "8254945234:AAFNJljfqK6J_sWZeIckhopVVyPNPho5iA4";

    // ПУТЬ ДЛЯ СОХРАНЕНИЯ 
    private static readonly string SavePath = @"E:\veseluha";

    private static TelegramBotClient? _botClient;

    static async Task Main(string[] args)
    {
        // Создаем папку для сохранения, если её нет
        if (!Directory.Exists(SavePath))
        {
            Directory.CreateDirectory(SavePath);
        }

        _botClient = new TelegramBotClient(BotToken);

        // Начинаем получать обновления
        using var cts = new CancellationTokenSource();

        // Подписываемся на получение сообщений
        _botClient.OnMessage += OnMessageHandler;

        // Запускаем бота
        var me = await _botClient.GetMe();
        Console.WriteLine($"Бот {me.Username} запущен!");
        Console.WriteLine($"Файлы сохраняются в: {SavePath}");
        Console.WriteLine("Нажмите Ctrl+C для остановки...");

        // Ждем завершения
        Console.CancelKeyPress += (sender, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };

        try
        {
            await Task.Delay(-1, cts.Token);
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine("Бот остановлен");
        }
    }

    private static async Task OnMessageHandler(Message msg, UpdateType type)
    {
        try
        {
            if (msg.Text == "/start")
            {
                var replyKeyboard = new ReplyKeyboardMarkup(new[]
                {
                new KeyboardButton[] { "послать нахуй арсения" } // текст кнопки
            })
                {
                    ResizeKeyboard = true,
                    OneTimeKeyboard = false
                };

                await _botClient.SendMessage(
                    chatId: msg.Chat.Id,
                    text: "салам",
                    replyMarkup: replyKeyboard
                );
                return;
            }

            // кнопка жать
            if (msg.Text == "послать нахуй арсения") 
            {
                string username = msg.From?.Username ?? "без username";
                string firstName = msg.From?.FirstName ?? "";
                string lastName = msg.From?.LastName ?? "";
                string fullName = $"{firstName} {lastName}".Trim();
                long userId = msg.From?.Id ?? 0;

                Console.WriteLine($"{username} ({fullName}) вас послал");
                return;
            }
            // фото есть? сохранить
            if (msg.Photo != null && msg.Photo.Length > 0)
            {
                // 4к ультра хд фото
                var photo = msg.Photo.Last();
                var fileId = photo.FileId;

                Console.WriteLine($"Получено фото от {msg.From?.Username ?? msg.From?.FirstName}: {fileId}");

                // Скачиваем файл
                var file = await _botClient.GetFile(fileId);

                // Создаем имя файла
                var fileName = $"photo_{DateTime.Now:yyyyMMdd_HHmmss}_{fileId}.jpg";
                var filePath = Path.Combine(SavePath, fileName);

                // Скачиваем и сохраняем
                await DownloadFile(file.FilePath, filePath);

                Console.WriteLine($"Фото сохранено: {filePath}");
            }

            // Проверяем, есть ли в сообщении видео
            if (msg.Video != null)
            {
                var video = msg.Video;
                var fileId = video.FileId;

                Console.WriteLine($"Получено видео от {msg.From?.Username ?? msg.From?.FirstName}: {fileId}");

                // Скачиваем файл
                var file = await _botClient.GetFile(fileId);

                // Создаем имя файла
                var extension = Path.GetExtension(video.FileName) ?? ".mp4";
                var fileName = $"video_{DateTime.Now:yyyyMMdd_HHmmss}_{fileId}{extension}";
                var filePath = Path.Combine(SavePath, fileName);

                // Скачиваем и сохраняем
                await DownloadFile(file.FilePath, filePath);

                Console.WriteLine($"Видео сохранено: {filePath}");
            }

            // Проверяем, есть ли документы (могут быть фото/видео как файлы)
            if (msg.Document != null)
            {
                var doc = msg.Document;
                var fileId = doc.FileId;
                var mimeType = doc.MimeType ?? "";

                // Проверяем, является ли документ изображением или видео
                if (mimeType.StartsWith("image/") || mimeType.StartsWith("video/"))
                {
                    Console.WriteLine($"Получен файл ({mimeType}) от {msg.From?.Username ?? msg.From?.FirstName}: {doc.FileName}");

                    // Скачиваем файл
                    var file = await _botClient.GetFile(fileId);

                    // Создаем имя файла
                    var fileName = $"{DateTime.Now:yyyyMMdd_HHmmss}_{doc.FileName ?? fileId}";
                    var filePath = Path.Combine(SavePath, fileName);

                    // Скачиваем и сохраняем
                    await DownloadFile(file.FilePath, filePath);

                    Console.WriteLine($"Файл сохранен: {filePath}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при обработке сообщения: {ex.Message}");
        }
    }

    private static async Task DownloadFile(string filePath, string destinationFilePath)
    {
        try
        {
            await using FileStream fileStream = System.IO.File.OpenWrite(destinationFilePath);
            await _botClient.DownloadFile(filePath, fileStream);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при скачивании файла: {ex.Message}");
            throw;
        }
    }
}