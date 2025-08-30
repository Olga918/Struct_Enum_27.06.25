using System;
using System.Linq;
using System.Collections.Generic;

namespace Struct_Enum_27._06._25
{
    // Task 2: Перечисление для дней недели
    public enum DayOfWeek
    {
        Monday = 1,
        Tuesday = 2,
        Wednesday = 3,
        Thursday = 4,
        Friday = 5,
        Saturday = 6,
        Sunday = 7
    }

    // Task 1: Extension method to count words in a string
    public static class StringExtensions
    {
        public static int GetWordCount(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return 0;

            // Split by whitespace and count non-empty words
            var words = str.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            return words.Length;
        }

        public static int GetLastWordLength(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return 0;

            // Split by whitespace and get the last non-empty word
            var words = str.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            
            if (words.Length == 0)
                return 0;

            return words[words.Length - 1].Length;
        }

        // Task 4: Extension method to check the validity of bracket placement
        public static bool IsValidBrackets(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return true;

            var stack = new Stack<char>();
            var bracketPairs = new Dictionary<char, char>
            {
                { '(', ')' },
                { '{', '}' },
                { '[', ']' }
            };

            foreach (char c in str)
            {
                if (bracketPairs.ContainsKey(c))
                {
                    // Opening bracket
                    stack.Push(c);
                }
                else if (bracketPairs.ContainsValue(c))
                {
                    // Closing bracket
                    if (stack.Count == 0)
                        return false;

                    var openingBracket = stack.Pop();
                    if (bracketPairs[openingBracket] != c)
                        return false;
                }
            }

            return stack.Count == 0;
        }
    }

    // Task 5: Extension method for filtering integer array elements
    public static class ArrayExtensions
    {
        public static int[] Filter(this int[] array, Func<int, bool> predicate)
        {
            if (array == null || predicate == null)
                return new int[0];

            return array.Where(predicate).ToArray();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== ДЕМОНСТРАЦИЯ 5 ЗАДАНИЙ ===\n");

            // Task 1: Word count extension method
            Console.WriteLine("Задание 1: Метод расширения GetWordCount");
            Console.WriteLine("=======================================");
            
            string[] wordCountTests = {
                "Hello World",
                "Programming is fun and interesting",
                "SingleWord",
                "Multiple   spaces   test",
                "",
                "   ",
                "One two three four five"
            };

            foreach (var testStr in wordCountTests)
            {
                int count = testStr.GetWordCount();
                Console.WriteLine($"Строка: \"{testStr}\" -> Количество слов: {count}");
            }

            Console.WriteLine("\n" + new string('=', 60) + "\n");

            // Task 2: Работа с перечислением
            Console.WriteLine("Задание 2: Работа с перечислением DayOfWeek");
            Console.WriteLine("==========================================");
            
            DayOfWeek today = DayOfWeek.Monday;
            Console.WriteLine($"Сегодня: {today} (значение: {(int)today})");
            
            DayOfWeek weekend = DayOfWeek.Saturday;
            Console.WriteLine($"Выходной: {weekend} (значение: {(int)weekend})");
            
            // Перебор всех дней недели
            Console.WriteLine("Все дни недели:");
            foreach (DayOfWeek day in Enum.GetValues(typeof(DayOfWeek)))
            {
                Console.WriteLine($"  {day} = {(int)day}");
            }

            Console.WriteLine("\n" + new string('=', 60) + "\n");

            // Task 3: Last word length
            Console.WriteLine("Задание 3: Метод расширения GetLastWordLength");
            Console.WriteLine("============================================");
            
            string[] testStrings = {
                "Hello World",
                "Programming is fun",
                "SingleWord",
                "Multiple   spaces   test",
                "",
                "   "
            };

            foreach (var testStr in testStrings)
            {
                int length = testStr.GetLastWordLength();
                Console.WriteLine($"Строка: \"{testStr}\" -> Длина последнего слова: {length}");
            }

            Console.WriteLine("\n" + new string('=', 60) + "\n");

            // Task 4: Bracket validation
            Console.WriteLine("Задание 4: Метод расширения IsValidBrackets");
            Console.WriteLine("===========================================");
            
            string[] bracketTests = {
                "{}[]",
                "(())",
                "[{}]",
                "[}",
                "[[{]}]",
                "({[]})",
                "(((",
                ")))",
                "abc(def)ghi",
                ""
            };

            foreach (var test in bracketTests)
            {
                bool isValid = test.IsValidBrackets();
                Console.WriteLine($"Строка: \"{test}\" -> Валидна: {isValid}");
            }

            Console.WriteLine("\n" + new string('=', 60) + "\n");

            // Task 5: Array filtering
            Console.WriteLine("Задание 5: Метод расширения Filter для массивов");
            Console.WriteLine("==============================================");
            
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            // Test even numbers
            var evenNumbers = numbers.Filter(x => x % 2 == 0);
            Console.WriteLine($"Исходный массив: [{string.Join(", ", numbers)}]");
            Console.WriteLine($"Чётные числа: [{string.Join(", ", evenNumbers)}]");

            // Test odd numbers
            var oddNumbers = numbers.Filter(x => x % 2 != 0);
            Console.WriteLine($"Нечётные числа: [{string.Join(", ", oddNumbers)}]");

            // Test numbers greater than 5
            var greaterThanFive = numbers.Filter(x => x > 5);
            Console.WriteLine($"Числа больше 5: [{string.Join(", ", greaterThanFive)}]");

            // Test numbers divisible by 3
            var divisibleByThree = numbers.Filter(x => x % 3 == 0);
            Console.WriteLine($"Числа, делящиеся на 3: [{string.Join(", ", divisibleByThree)}]");

            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("Все 5 заданий выполнены успешно!");
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
