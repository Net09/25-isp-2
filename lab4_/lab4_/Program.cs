////for (int i = 35; i < 100; i++)
////    Console.WriteLine((char)i + "");
//Console.WriteLine();
//Console.WriteLine(char.IsDigit('5'));
//30 base
//char[,] matrix = new char[5, 7];
//Random random= new Random();
//for (int i = 0; i< matrix.GetLength(0); i++)
//{
//    for (int j = 0; j < matrix.GetLength(1); j++)
//    {
//        matrix[i, j] = (char)random.Next(40, 70);
//        Console.WriteLine(matrix[i, j] + "");
//    }
//    Console.WriteLine();
//}
//int sum = 0;
//for (int i = 0;i< matrix.GetLength(0); i++)
//{
//    for (int j = 0;j < matrix.GetLength(1); j++)
//    {
//        if (char.IsDigit(matrix[i, j])) sum += int.Parse(matrix[i, j].ToString());
//    }
//}
//Console.WriteLine("Sum="+sum);
//30 med
char[] mas = new char[15];
Console.Write("Введите строку:");
string stroka = Console.ReadLine();
mas=stroka.ToArray();
Console.Write("Введите строку поиска:");
string word=Console.ReadLine()!;
int count =0;
int wordLenght = word.Length;
for (int i = 0; i< mas.Length; i++)
{
    bool match = true;
    for(int j = 0; j< wordLenght; j++)
    {
        if (mas[i+j] != word[j])
        {
            match= false;
            break;
        }
    }
    if (match) count++;
}