using System;
using System.Collections.Generic;
namespace IndependentWork22;

// 1. Спільний інтерфейс 
public interface IComponent
{
    void Render();
}

// 2. Лист: Кнопка 
public class Button : IComponent
{
    private string _text;
    public Button(string text) => _text = text;
    public void Render() => Console.Write($"[Кнопка: {_text}]");
}

// 3. Лист: Текстове поле 
public class TextBox : IComponent
{
    private string _placeholder;
    public TextBox(string placeholder) => _placeholder = placeholder;
    public void Render() => Console.Write($"[Поле вводу: {_placeholder}]");
}

// 4. Композит: Панель 
public class Panel : IComponent
{
    private List<IComponent> _children = new List<IComponent>();
    private string _name;

    public Panel(string name) => _name = name;

    public void Add(IComponent component) => _children.Add(component);
    public void Remove(IComponent component) => _children.Remove(component);

    public void Render()
    {
        Console.WriteLine($"\nПанель: {_name} (початок)");
        foreach (var component in _children)
        {
            Console.Write("  "); 
            component.Render();
            Console.WriteLine();
        }
        Console.WriteLine($"Панель: {_name} (кінець)");
    }
}
// 5. Абстрактний декоратор
public abstract class Decorator : IComponent
{
    protected IComponent _component;
    public Decorator(IComponent component) => _component = component;
    public virtual void Render() => _component.Render();
}

// 6. Конкретний декоратор: Рамка 
public class BorderDecorator : Decorator
{
    public BorderDecorator(IComponent component) : base(component) { }

    public override void Render()
    {
        Console.Write("BORDER(");
        base.Render();
        Console.Write(")");
    }
}

// 7. Конкретний декоратор: Тінь
public class ShadowDecorator : Decorator
{
    public ShadowDecorator(IComponent component) : base(component) { }

    public override void Render()
    {
        base.Render();
        Console.Write(" + SHADOW");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Елементи інтерфейсу: Composite + Decorator\n");

        // Створення окремих елементів (Leaf)
        IComponent btnSubmit = new Button("Надіслати");
        IComponent txtLogin = new TextBox("Введіть логін...");

        // Створення композитної панелі
        Panel mainPanel = new Panel("Головне вікно");
        Panel authPanel = new Panel("Авторизація");

        // Додавання елементів у вкладену панель
        authPanel.Add(txtLogin);
        authPanel.Add(btnSubmit);

        // Застосування декораторів
        
        // 1. Декоруємо окрему кнопку рамкою
        IComponent decoratedBtn = new BorderDecorator(btnSubmit);
        
        // 2. Декоруємо цілу панель тінню та рамкою одночасно
        IComponent styledPanel = new ShadowDecorator(new BorderDecorator(authPanel));

        // Збираємо все в головну панель
        mainPanel.Add(new Button("Довідка"));
        mainPanel.Add(styledPanel);           

        // Візуалізація всієї ієрархії
        Console.WriteLine("Рендеринг інтерфейсу:");
        mainPanel.Render();

        Console.WriteLine("\nРоботу завершено");
    }
}