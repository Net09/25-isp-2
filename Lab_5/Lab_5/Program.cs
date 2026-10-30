using System.Text.RegularExpressions;

//string s = "456-435-2318";
//string pattern = "[0-9]{3}-[0-9]{3}-[0-9]{4}$";

//if (Regex.IsMatch(s, pattern, RegexOptions.IgnoreCase))
//    Console.WriteLine("OK");
//else Console.WriteLine("No");


//string s = "daria@mail.ru";
//string pattern = 

//if (Regex.IsMatch(s, pattern, RegexOptions.IgnoreCase))
//    Console.WriteLine("OK");
//else Console.WriteLine("No");

//Вариант 16 средний

Console.WriteLine("Введите строку:");
string text = Console.ReadLine();
char[] chars = text.ToCharArray();
Array.Sort(chars);
string result  = new string(chars);
Console.WriteLine(result);