//вариант 4 базовый
using OurLibrary;
Random random = new Random();
double[,] mas = new double[3, 6];

for (int i = 0; i < mas.GetLength(0); i++)
{
    for (int j = 0; j < mas.GetLength(1); j++)
    {
        mas[i, j] = Math.Round(random.NextDouble() * 40 + 10, 2);
        Console.Write(mas[i, j] + "\t");
    }
    Console.WriteLine();
}
Console.WriteLine();
Console.WriteLine($"Сумма максимального и минимального элементов матрицы: {OurClassLibrary.SumMaxMinMatrix(mas)}");