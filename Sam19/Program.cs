using System;
using IndependentWork19;

// Налаштування для виводу тексту
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Самостійна робота №19: Factory + Singleton\n");

// 1. Отримання Singleton екземпляра 
ImageService service = ImageService.Instance;
string photo = "landscape.jpg";

// 2. Динамічна зміна фабрик та виклик методів 
Console.WriteLine("Тест 1: Зміна розміру");
service.SetFactory(new ResizeFactory());
service.ProcessImage(photo);

Console.WriteLine("\nТест 2: Обрізання");
service.SetFactory(new CropFactory());
service.ProcessImage(photo);

Console.WriteLine("\n ест 3: Фільтрація ");
service.SetFactory(new FilterFactory());
service.ProcessImage(photo);

Console.WriteLine("\nРоботу завершено успішно");