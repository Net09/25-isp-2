//Person tom=new Person();
//tom.name = "Vasya";
//tom.age = 18;
//Console.WriteLine(tom.name);
//Console.WriteLine(tom.age);
//struct Person
//{
//    public string name;
//    public int age;
//}
//Comp[] comps = new Comp[5];
//for (int i = 0; i < comps.Length; i++)
//{
//    Console.Write("Введите название компьютера: ");
//    comps[i].name = Console.ReadLine()!;
//    Console.Write("Введите частоту: ");
//    comps[i].frequency = int.Parse(Console.ReadLine()!);
//    Console.Write("Введите память: ");
//    comps[i].memory = int.Parse(Console.ReadLine()!);
//    Console.Write("Введите наличие DVD: Да/Нет?");
//    string dvd = Console.ReadLine()!;
//    if(dvd == "Да")



}
struct Comp
{
    public string name;
    public int frequency;
    public int memory;
    public bool DVD;
    public decimal price;
    public void Print()
    {
        Console.WriteLine($"Название:{name},частота:{frequency}, память:{memory}, {DVD")
    }
}

