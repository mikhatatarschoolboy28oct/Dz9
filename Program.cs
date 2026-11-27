using System;

interface IFigure
{
    void MoveHorizontal(double dx);
    void MoveVertical(double dy);
    void ChangeColor(string newColor);
    bool IsVisible();
    void Show();
}

abstract class Figure : IFigure
{
    protected string color;
    protected bool visible;

    public Figure(string color, bool visible)
    {
        this.color = color;
        this.visible = visible;
    }

    public abstract void MoveHorizontal(double dx);
    public abstract void MoveVertical(double dy);

    public void ChangeColor(string newColor)
    {
        color = newColor;
    }

    public bool IsVisible()
    {
        return visible;
    }

    public virtual void Show()
    {
        Console.WriteLine("Цвет: " + color);
        if (visible)
            Console.WriteLine("Состояние: видимая");
        else
            Console.WriteLine("Состояние: невидимая");
    }
}

class Point : Figure
{
    protected double x;
    protected double y;

    public Point() : base("чёрный", true)
    {
        x = 0;
        y = 0;
    }

    public Point(double x, double y, string color, bool visible) : base(color, visible)
    {
        this.x = x;
        this.y = y;
    }

    public override void MoveHorizontal(double dx)
    {
        x = x + dx;
    }

    public override void MoveVertical(double dy)
    {
        y = y + dy;
    }

    public void Move(double dx, double dy)
    {
        x = x + dx;
        y = y + dy;
    }

    public virtual double Area()
    {
        return 0;
    }

    public override void Show()
    {
        base.Show();
        Console.WriteLine("Координаты: (" + x + "; " + y + ")");
    }
}

class Circle : Point
{
    private double radius;

    public Circle(double x, double y, double radius, string color, bool visible)
        : base(x, y, color, visible)
    {
        this.radius = radius;
    }

    public override double Area()
    {
        return Math.PI * radius * radius;
    }

    public override void Show()
    {
        Console.WriteLine("Фигура: окружность");
        base.Show();
        Console.WriteLine("Радиус: " + radius);
        Console.WriteLine("Площадь: " + Area());
    }
}

class Rectangle : Point
{
    private double width;
    private double height;

    public Rectangle(double x, double y, double width, double height, string color, bool visible)
        : base(x, y, color, visible)
    {
        this.width = width;
        this.height = height;
    }

    public override double Area()
    {
        return width * height;
    }

    public override void Show()
    {
        Console.WriteLine("Фигура: прямоугольник");
        base.Show();
        Console.WriteLine("Ширина: " + width);
        Console.WriteLine("Высота: " + height);
        Console.WriteLine("Площадь: " + Area());
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Point p = new Point(1, 2, "красный", true);
        Circle c = new Circle(0, 0, 5, "синий", true);
        Rectangle r = new Rectangle(2, 3, 4, 6, "зелёный", false);

        Console.WriteLine("--- Точка ---");
        p.Show();
        p.MoveHorizontal(5);
        p.MoveVertical(-2);
        p.ChangeColor("жёлтый");
        Console.WriteLine("После изменений:");
        p.Show();

        Console.WriteLine();
        Console.WriteLine("--- Окружность ---");
        c.Show();
        c.Move(3, 4);
        c.ChangeColor("чёрный");
        Console.WriteLine("После изменений:");
        c.Show();

        Console.WriteLine();
        Console.WriteLine("--- Прямоугольник ---");
        r.Show();
        r.MoveHorizontal(10);
        r.MoveVertical(1);
        r.ChangeColor("белый");
        Console.WriteLine("После изменений:");
        r.Show();
        Console.WriteLine("Видимый ли прямоугольник: " + r.IsVisible());

    }
}