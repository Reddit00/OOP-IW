using System;
namespace IndependentWork19;

// 1. Інтерфейс продукту 
public interface IImageProcessor
{
    void Process(string imageName);
}

// 2. Реалізації IImageProcessor 
public class ResizeProcessor : IImageProcessor
{
    public void Process(string imageName) => 
        Console.WriteLine($"[RESIZE] Зміна розміру зображення: {imageName}");
}

public class CropProcessor : IImageProcessor
{
    public void Process(string imageName) => 
        Console.WriteLine($"[CROP] Обрізання країв зображення: {imageName}");
}

public class FilterProcessor : IImageProcessor
{
    public void Process(string imageName) => 
        Console.WriteLine($"[FILTER] Накладання художнього фільтру на: {imageName}");
}

// 3. Абстрактна фабрика
public abstract class ImageProcessorFactory
{
    protected abstract IImageProcessor CreateProcessor();

    public void ExecuteProcessing(string imageName)
    {
        var processor = CreateProcessor();
        processor.Process(imageName);
    }
}

// 4. Конкретні фабрики
public class ResizeFactory : ImageProcessorFactory
{
    protected override IImageProcessor CreateProcessor() => new ResizeProcessor();
}

public class CropFactory : ImageProcessorFactory
{
    protected override IImageProcessor CreateProcessor() => new CropProcessor();
}

public class FilterFactory : ImageProcessorFactory
{
    protected override IImageProcessor CreateProcessor() => new FilterProcessor();
}

// 5. Клас Singleton 
public class ImageService
{
    private static ImageService? _instance;
    private ImageProcessorFactory? _currentFactory;

    // Приватний конструктор
    private ImageService() { }

    // Глобальна точка доступу Singleton
    public static ImageService Instance => _instance ??= new ImageService();

    // Метод зміни фабрики 
    public void SetFactory(ImageProcessorFactory factory) => _currentFactory = factory;

    public void ProcessImage(string imageName)
    {
        if (_currentFactory == null)
        {
            Console.WriteLine("Помилка: Фабрика не встановлена!");
            return;
        }
        _currentFactory.ExecuteProcessing(imageName);
    }
}