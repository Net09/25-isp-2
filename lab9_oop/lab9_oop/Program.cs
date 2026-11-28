class Program
{
    static void Main()
    {
        double calories;
        double weight;
        double result;
        Console.WriteLine("Введите калорийность на 100 г:");
        calories=Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Введите вес продукта в граммах:");
        weight=Convert.ToDouble(Console.ReadLine());
        result = calories * weight / 100;
        Console.WriteLine("Общая калорийность: " + result + "Ккал");
        Console.ReadKey();
    }
}