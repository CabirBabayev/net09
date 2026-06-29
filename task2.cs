class MusicalInstrument
{
    protected string name;
    protected string description;
    public MusicalInstrument(string name, string description)
    {
        this.name = name;
        this.description = description;
    }
    public virtual void Sound()
    {
        Console.WriteLine("Какой-то звук");
    }
    public virtual void Show()
    {
        Console.WriteLine("Название: " + name);
    }
    public virtual void Desc()
    {
        Console.WriteLine("Описание: " + description);
    }
    public virtual void History()
    {
        Console.WriteLine("История создания нету");
    }
}
class Violin : MusicalInstrument
{
    public Violin(string name, string description) : base(name, description) { }
    public override void Sound()
    {
        Console.WriteLine("Skrip skrip");
    }
    public override void History()
    {
        Console.WriteLine("Скрипка появилась в Италии в XVI веке.");
    }
}
class Trombone : MusicalInstrument
{
    public Trombone(string name, string description) : base(name, description) { }
    public override void Sound()
    {
        Console.WriteLine("Tum tum");
    }
    public override void History()
    {
        Console.WriteLine("Тромбон известен с XV века.");
    }
}
class Ukulele : MusicalInstrument
{
    public Ukulele(string name, string description) : base(name, description) { }
    public override void Sound()
    {
        Console.WriteLine("Dzin dzin");
    }
    public override void History()
    {
        Console.WriteLine("Укулеле появилась на Гавайях в XIX веке.");
    }
}
class Cello : MusicalInstrument
{
    public Cello(string name, string description) : base(name, description) { }
    public override void Sound()
    {
        Console.WriteLine("BUm bum");
    }
    public override void History()
    {
        Console.WriteLine("Виолончель появилась в XVI веке.");
    }
}
class Program
{
    static void Main()
    {
        MusicalInstrument[] instruments =
        {
            new Violin("Скрипка", "Струнный смычковый инструмент."),
            new Trombone("Тромбон", "Медный духовой инструмент."),
            new Ukulele("Укулеле", "Небольшой четырехструнный инструмент."),
            new Cello("Виолончель", "Струнный смычковый инструмент большого размера.")
        };

        foreach (MusicalInstrument instrument in instruments)
        {
            instrument.Show();
            instrument.Desc();
            instrument.Sound();
            instrument.History();
            Console.WriteLine(new string('-', 30));
        }
    }
}