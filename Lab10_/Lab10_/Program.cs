using System;
class Product
{
    public string name;
    public double weight;
    public Product(string n, double w)
    {
        name = n;
        weight = w; 
    }
}
class VitaminProduct : Product
{
    public double vinaminC;
    public VitaminProduct(string n, double w, double v) : base(n, w)
    {
        vinaminC = v;
    }
    public double CalculateVitaminC()
    {
        return vinaminC * weight;
    }
}
class Program
{
    static void Main()
    {
        Console.WriteLine("Введите название продукта: ");
        string name = Console.ReadLine();
        Console.WriteLine("Введите вес продукта в граммах: ");
        double weight = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine(" Введите количество витамина C в 1 грамме:");
        double vitaminC = Convert.ToDouble(Console.ReadLine());
        VitaminProduct product = new VitaminProduct(name, weight, vitaminC);
        Console.WriteLine("название продукта: " + product.name);
        Console.WriteLine("Количесвто витамина C в продукте: " + product.CalculateVitaminC());
    }
}