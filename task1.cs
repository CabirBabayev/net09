class Device
{
    protected string name;
    protected string description;
    public Device(string name, string description)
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
}
class Caynik : Device
{
    public Caynik(string name, string description) : base(name, description) { }
    public override void Sound()
    {
        Console.WriteLine("Fssssss");
    }
}
class Microwave : Device
{
    public Microwave(string name, string description) : base(name, description) { }
    public override void Sound()
    {
        Console.WriteLine("Pyu pyu");
    }
}
class Car : Device
{
    public Car(string name, string description) : base(name, description) { }
    public override void Sound()
    {
        Console.WriteLine("Bip bip");
    }
}
class Steamboat : Device
{
    public Steamboat(string name, string description) : base(name, description) { }
    public override void Sound()
    {
        Console.WriteLine("Cuf cuf");
    }
}
class Program
{
    static void Main()
    {
        Device[] devices =
        {
            new Caynik("Чайник", "Электрический чайник, объем 1.7 л"),
            new Microwave("Микроволновка", "Мощность 800 Вт"),
            new Car("Автомобиль", "Audi, двигатель 2.0 л"),
            new Steamboat("Пароход", "Пассажирский пароход")
        };
        foreach (Device device in devices)
        {
            device.Show();
            device.Desc();
            device.Sound();
            Console.WriteLine(new string('-', 30));
        }
    }
}