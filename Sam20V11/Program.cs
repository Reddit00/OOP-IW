using System;
namespace IndependentWork20;

// Інтерфейс стратегії
public interface IDataProcessorStrategy
{
    void Process(string data);
}

// Конкретні стратегії для користувача
public class UpdateProfileStrategy : IDataProcessorStrategy
{
    public void Process(string data) => 
        Console.WriteLine($"[STRATEGY] Оновлення профілю користувача: {data}");
}

public class ChangePasswordStrategy : IDataProcessorStrategy
{
    public void Process(string data) => 
        Console.WriteLine($"[STRATEGY] Зміна пароля для користувача: {data}");
}

public class DeleteAccountStrategy : IDataProcessorStrategy
{
    public void Process(string data) => 
        Console.WriteLine($"[STRATEGY] Видалення облікового запису користувача: {data}");
}

// Контекст, що використовує стратегію
public class DataContext
{
    private IDataProcessorStrategy _strategy;

    public DataContext(IDataProcessorStrategy strategy)
    {
        _strategy = strategy;
    }

    public void SetStrategy(IDataProcessorStrategy strategy)
    {
        _strategy = strategy;
    }

    public void ExecuteProcessing(string data)
    {
        _strategy.Process(data);
    }
}

public class DataPublisher
{
    public event Action<string>? DataProcessed;

    public void PublishDataProcessed(string data)
    {
        Console.WriteLine($"[PUBLISHER] Подія: Дані '{data}' було оброблено. Надсилаю сповіщення...");
        DataProcessed?.Invoke(data);
    }
}

// Спостерігач 1: Аудит
public class AuditLogObserver
{
    public void OnDataProcessed(string data) => 
        Console.WriteLine($"[OBSERVER: AuditLog] ЗАПИС: Дія над користувачем {data} збережена в системний журнал.");
}

// Спостерігач 2: Email сповіщення
public class EmailNotificationObserver
{
    public void OnDataProcessed(string data) => 
        Console.WriteLine($"[OBSERVER: Email] ПОВІДОМЛЕННЯ: Лист про зміни надіслано на пошту користувача {data}.");
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Система обробки даних користувача (IW20)\n");

        // 1. Створення Context та Publisher
        var publisher = new DataPublisher();
        var context = new DataContext(new UpdateProfileStrategy());

        // 2. Створення та підписка спостерігачів
        var audit = new AuditLogObserver();
        var email = new EmailNotificationObserver();

        publisher.DataProcessed += audit.OnDataProcessed;
        publisher.DataProcessed += email.OnDataProcessed;

        string targetUser = "Admin_Nefodov";

        // 3. Демонстрація роботи
        
        // Оновлення профілю
        Console.WriteLine("Дія 1: Оновлення");
        context.ExecuteProcessing(targetUser);
        publisher.PublishDataProcessed("UpdateProfile");

        // Зміна стратегії на зміну пароля
        Console.WriteLine("\nДія 2: Зміна пароля");
        context.SetStrategy(new ChangePasswordStrategy());
        context.ExecuteProcessing(targetUser);
        publisher.PublishDataProcessed("ChangePassword");

        // Видалення
        Console.WriteLine("\nДія 3: Видалення");
        context.SetStrategy(new DeleteAccountStrategy());
        context.ExecuteProcessing(targetUser);
        publisher.PublishDataProcessed("DeleteAccount");

        Console.WriteLine("\nРоботу завершено");
    }
}