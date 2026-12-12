//step8
using System.Diagnostics;

Console.Write("Введите строку: ");
string text = Console.ReadLine() ?? "";

string a = text.Trim();
string b = text.ToUpper();
string c = text.Replace(' ', '_');

Console.WriteLine();
Console.WriteLine(">>> Анализ строки <<<");
Console.WriteLine();
Console.WriteLine($"Исходная строка: [{text}]");
Console.WriteLine($"Длина: {text.Length}");
Console.WriteLine($"Букв: {CountLetters(text)}");
Console.WriteLine($"Цифр: {CountDigits(text)}");
Console.WriteLine($"Пробелов: {CountCharacter(text, ' ')}");
Console.WriteLine($"Слов: {CountWords(text)}");
Console.WriteLine($"Без пробелов по краям: [{a}]");
Console.WriteLine($"Верхний регистр: [{b}]");
Console.WriteLine($"Замена пробелов: [{c}]");
Console.WriteLine();

Console.Write("Введите один символ для поиска: ");
char target = Convert.ToChar(Console.ReadLine());

int foundIndex = FindCharacterIndex(text, target);
if (foundIndex == -1)
{
    Console.WriteLine("Символ не найден");
}
else
{
    Console.WriteLine($"Первый индекс: {foundIndex}");
}

int CountCharacter(string text, char target)
{
    int count = 0;

    for (int i = 0; i < text.Length; i++)
    {
        if (text[i] == target)
        {
            count++;
        }
    }

    return count;
}

int CountLetters(string text)
{
    int f = 0;
    foreach (char symbol in text)
    {
        if (char.IsLetter(symbol))
        {
            f++;
        }
    }
    return f;
}

//Найдите ошибку: граница цикла
// int CountCharacter(string text, char target)
// {
//     int count = 0;

//     for (int i = 0; i < text.Length; i++) // ошибка в <=
//     {
//         if (text[i] == target)
//         {
//             count++;
//         }
//     }

//     return count;
// }
// Console.WriteLine(CountCharacter("мама", 'м'));
// Console.WriteLine(CountCharacter("", 'а'));

// //Буквы и цифры
int CountDigits(string text)
{
    int count = 0;

    foreach (char symbol in text)
    {
        if (char.IsDigit(symbol))
        {
            count++;
        }
    }

    return count;
}

// int CountCharacter(string text, char target)
// {
//     int count = 0;

//     for (int i = 0; i < text.Length; i++) // ошибка в <=
//     {
//         if (text[i] == target)
//         {
//             count++;
//         }
//     }

//     return count;
// }

// int CountLetters(string text)
// {
//     int f = 0;
//     foreach (char symbol in text)
//     {
//         if (char.IsLetter(symbol))
//         {
//             f++;
//         }
//     }
//     return f;
// }
// Console.WriteLine(CountDigits("Код 2026!"));
// Console.WriteLine(CountLetters("Код 2026!"));

//Найдите ошибку: количество цифр
// int CountDigits(string text)
// {
//     int count = 0;

//     foreach (char symbol in text)
//     {
//         if (char.IsDigit(symbol))
//         {
//             count ++;
//         }
//     }

//     return count;
// }
// Console.WriteLine(CountDigits("A2B3"));
int CountWords(string text)
{
    string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    return words.Length;
}

//Найдите ошибку: первое совпадение
int FindCharacterIndex(string text, char target)
{
    for (int i = 0; i < text.Length; i++)
    {
        if (text[i] == target)
        {
            return i;
        }

    }

    return -1;
}
// Console.WriteLine(FindCharacterIndex("banana", 'a'));

//Найдите ошибку: результат преобразования
// string sample = "  кот  ";
// sample = sample.Trim();
// Console.WriteLine($"[{sample}]");

//Найдите ошибку: лишние слова
// int CountWords(string text)
// {
//     string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
//     return words.Length;
// }
// Console.WriteLine(CountWords("Я изучаю C#"));
// Console.WriteLine(CountWords("  кот  дом  "));
// Console.WriteLine(CountWords(""));
// Console.WriteLine(CountWords("   "));
