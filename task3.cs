abstract class Worker
{
    protected string name;
    public Worker(string name)
    {
        this.name = name;
    }
    public abstract void Print();
}
class President : Worker
{
    public President(string name) : base(name) { }

    public override void Print()
    {
        Console.WriteLine($"Президент: {name}, Руководит компанией");
    }
}
class Security : Worker
{
    public Security(string name) : base(name) { }
    public override void Print()
    {
        Console.WriteLine($"Охранник: {name}, Обеспечивает безопасность");
    }
}
class Manager : Worker
{
    public Manager(string name) : base(name) { }

    public override void Print()
    {
        Console.WriteLine($"Менеджер: {name}, Управляет проектами и сотрудниками");
    }
}
class Engineer : Worker
{
    public Engineer(string name) : base(name) { }

    public override void Print()
    {
        Console.WriteLine($"Инженер: {name}, Oбслуживает оборудование");
    }
}
class Program
{
    static void Main()
    {
        Worker[] workers =
        {
            new President("Cabir Babayev"),
            new Security("Ded Maksim"),
            new Manager("Simran Ahadov"),
            new Engineer("YUliy Caesar")
        };
        foreach (Worker worker in workers)
        {
            worker.Print();
        }
    }
}