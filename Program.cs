// using System.Collections.Generic;

// class Program
// {
//     static void Main()
//     {
//         Dictionary<string, int> scores = new Dictionary<string, int>
//         {
//             { "Мария", 90 },
//             { "Иван", 75 },
//             { "Олег", 82 },
//             { "Петя", 51},
//             { "Анна", 78}
//         };
//         Console.WriteLine($"Оценка Мария {scores["Петя"]}");
//         Console.WriteLine($"Оценка Мария {scores["Мария"]}");
//         Console.WriteLine($"Оценка Петя {scores["Олег"]}");
//         Console.WriteLine($"Оценка Анны: {scores["Анна"]}");
//         Console.WriteLine($"Оценка Ивана: {scores["Иван"]}");
//         Console.WriteLine($"Количество записей: {scores.Count}");
//     }
// }

// using System.Collections.Generic;

// class Program
// {
//     static void Main()
//     {
//         Dictionary<string, int> scores = new Dictionary<string, int>
//         {
//             { "Анна", 90 },
//             { "Иван", 75 },
//             { "Олег", 82 }
//         };

//         string name = "Пётр";

//         if (scores.ContainsKey(name))
//         {
//             Console.WriteLine($"Оценка: {scores[name]}");
//         }
//         else
//         {
//             Console.WriteLine("Студент не найден");
//         }
//     }
// }

using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<string, int> scores = new Dictionary<string, int>
        {
            { "Анна", 90 },
            { "Иван", 75 },
            { "Олег", 82 },
            { "Мария", 95 }
        };

        foreach (KeyValuePair<string, int> pair in scores)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }
    }
}