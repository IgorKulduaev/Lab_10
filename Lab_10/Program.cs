using System.Collections.Generic;
//Базовый уровень Вариант 11
//Задание 1
//class Program
//{
//    static void Main()
//    {
//        List<int> numbers = new List<int> { 1, 2, 3, 2, 1, 5, 6, 3, 7, 4, 4, 4, 5, 6, 7, 8, 6, 6, 6, 6, 6, 6, 6, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 3, 7, 4, 4, 4, 5, 6, 7, 8, 6, 6, 6, 6, 6, 3, 7, 4, 4, 4, 5, 6, 7, 8, 6, 6, 6, 6, 6, 3, 7, 4, 4, 4, 5, 6, 7, 8, 6, 6, 6, 6, 6, 3, 7, 4, 4, 4, 5, 6, 7, 8, 6, 6, 6, 6, 6, 3, 7, 4, 4, 4, 5, 6, 7, 8, 6, 6, 6, 6, 6, 3, 7, 4, 4, 4, 5, 6, 7, 8, 6, 6, 6, 6, 6, 3, 7, 4, 4, 4, 5, 6, 7, 8, 6, 6, 6, 6, 6, 3, 7, 4, 4, 4, 5, 6, 7, 8, 6, 6, 6, 6, 6, };

//        HashSet<int> uniNumbers = new HashSet<int>(numbers); //hashset удаляет повторяющиеся числа

//        Console.WriteLine($"Количество различных чисел: {uniNumbers.Count}");
//    }
//}

//Задание 2
//class Program1
//{
//    static void Main1()
//    {
//        List<int> numbers = new List<int> { 1, 2, 3, 2, 4, 5, 1, 6 };

//        HashSet<int> uniqueNumbers = new HashSet<int>(numbers);

//        Console.WriteLine($"Количество различных чисел: {uniqueNumbers.Count}");
//    }
//}
class Program
{
    static void Main()
    {
        List<string> keys = new List<string> { "Яблоко", "Банан", "Груша" };
        List<int> values = new List<int> { 50, 20, 35 };

        Dictionary<string, int> resultDictionary = new Dictionary<string, int>();
        for (int i = 0; i < keys.Count; i++)
        {
            resultDictionary[keys[i]] = values[i];
            Console.WriteLine("словарь:");
            foreach (KeyValuePair<string, int> kvp in resultDictionary)
            {
                Console.WriteLine($"{kvp.Key}: {kvp.Value}");
            }
        }
    }
}

