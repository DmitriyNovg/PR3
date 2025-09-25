using System;
using System.Collections.Generic;
using System.Text;

class TextAnalyzer
{
    class TextStatistics
    {
        public string Text { get; set; }
        public int WordCount { get; set; }
        public string ShortestWord { get; set; }
        public int SentenceCount { get; set; }
        public int VowelCount { get; set; }
        public int ConsonantCount { get; set; }
        public string LongestWord { get; set; }
        public Dictionary<char, int> LetterFrequency { get; set; }
        public int FilteredWordCount { get; set; }
    }

    static List<TextStatistics> allStatistics = new List<TextStatistics>();

    static string[] conjunctions = {
        "и", "а", "но", "да", "или", "либо", "то", "не", "ни",
        "чем", "как", "что", "чтобы", "потому", "поэтому", "если"
    };

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine("\n=== Анализатор текста ===");
            Console.WriteLine("1. Анализ нового текста");
            Console.WriteLine("2. Просмотр статистики по прошлым текстам");
            Console.WriteLine("3. Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AnalyzeNewText();
                    break;
                case "2":
                    ShowPreviousStatistics();
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
    }

    static void AnalyzeNewText()
    {
        string text = GetTextFromUser();
        if (string.IsNullOrEmpty(text)) return;

        TextStatistics stats = new TextStatistics { Text = text };

        AnalyzeText(stats);

        ProcessAdvancedFeatures(stats);

        allStatistics.Add(stats);

        DisplayStatistics(stats);
    }

    static string GetTextFromUser()
    {
        string text;
        while (true)
        {
            Console.WriteLine("\nВведите текст (минимум 100 символов):");
            text = Console.ReadLine();

            if (text != null && text.Length >= 100)
                break;
            else
                Console.WriteLine("Текст должен содержать минимум 100 символов!");
        }
        return text;
    }

    static void AnalyzeText(TextStatistics stats)
    {
        string text = stats.Text;

        string[] words = SplitIntoWords(text);
        stats.WordCount = words.Length;

        if (words.Length > 0)
        {
            stats.ShortestWord = words[0];
            stats.LongestWord = words[0];

            foreach (string word in words)
            {
                if (word.Length < stats.ShortestWord.Length)
                    stats.ShortestWord = word;
                if (word.Length > stats.LongestWord.Length)
                    stats.LongestWord = word;
            }
        }

        stats.SentenceCount = CountSentences(text);

        CountVowelsAndConsonants(text, stats);

        stats.LetterFrequency = GetLetterFrequency(text);

        stats.FilteredWordCount = CountWordsWithoutConjunctionsAndNumbers(words);
    }

    static string[] SplitIntoWords(string text)
    {
        List<string> words = new List<string>();
        StringBuilder currentWord = new StringBuilder();

        foreach (char c in text)
        {
            if (char.IsLetter(c) || c == '-' || c == '\'')
            {
                currentWord.Append(c);
            }
            else if (currentWord.Length > 0)
            {
                words.Add(currentWord.ToString());
                currentWord.Clear();
            }
        }

        if (currentWord.Length > 0)
            words.Add(currentWord.ToString());

        return words.ToArray();
    }

    static int CountSentences(string text)
    {
        int count = 0;
        bool inSentence = false;

        foreach (char c in text)
        {
            if (char.IsLetter(c) && !inSentence)
            {
                inSentence = true;
            }
            else if (c == '.' || c == '!' || c == '?' || c == ';')
            {
                if (inSentence)
                {
                    count++;
                    inSentence = false;
                }
            }
        }

        if (inSentence) count++;

        return count;
    }

    static void CountVowelsAndConsonants(string text, TextStatistics stats)
    {
        string vowels = "аеёиоуыэюяaeiou";
        string consonants = "бвгджзйклмнпрстфхцчшщbcdfghjklmnpqrstvwxyz";

        foreach (char c in text.ToLower())
        {
            if (vowels.Contains(char.ToLower(c).ToString()))
                stats.VowelCount++;
            else if (consonants.Contains(char.ToLower(c).ToString()))
                stats.ConsonantCount++;
        }
    }

    static Dictionary<char, int> GetLetterFrequency(string text)
    {
        Dictionary<char, int> frequency = new Dictionary<char, int>();

        foreach (char c in text.ToLower())
        {
            if (char.IsLetter(c))
            {
                char lowerChar = char.ToLower(c);
                if (frequency.ContainsKey(lowerChar))
                    frequency[lowerChar]++;
                else
                    frequency[lowerChar] = 1;
            }
        }

        return frequency;
    }

    static int CountWordsWithoutConjunctionsAndNumbers(string[] words)
    {
        int count = 0;

        foreach (string word in words)
        {
            if (IsNumber(word))
                continue;

            if (IsConjunction(word.ToLower()))
                continue;

            count++;
        }

        return count;
    }

    static bool IsNumber(string word)
    {
        foreach (char c in word)
        {
            if (!char.IsDigit(c))
                return false;
        }
        return word.Length > 0;
    }

    static bool IsConjunction(string word)
    {
        foreach (string conjunction in conjunctions)
        {
            if (word == conjunction)
                return true;
        }
        return false;
    }

    static void ProcessAdvancedFeatures(TextStatistics stats)
    {
        Console.Write("\nХотите удалить определенные буквы из текста? (y/n): ");
        string response = Console.ReadLine()?.ToLower();

        if (response == "y" || response == "да")
        {
            Console.Write("Введите буквы для удаления (без пробелов): ");
            string lettersToRemove = Console.ReadLine();

            if (!string.IsNullOrEmpty(lettersToRemove))
            {
                string modifiedText = RemoveLetters(stats.Text, lettersToRemove);
                Console.WriteLine($"\nТекст после удаления букв '{lettersToRemove}':");
                Console.WriteLine(modifiedText.Length > 100 ? modifiedText.Substring(0, 100) + "..." : modifiedText);

                TextStatistics modifiedStats = new TextStatistics { Text = modifiedText };
                AnalyzeText(modifiedStats);

                Console.WriteLine("\n=== Статистика после удаления букв ===");
                DisplayStatistics(modifiedStats);

                allStatistics.Add(modifiedStats);
            }
        }
    }

    static string RemoveLetters(string text, string lettersToRemove)
    {
        StringBuilder result = new StringBuilder();

        foreach (char c in text)
        {
            bool shouldRemove = false;
            foreach (char letterToRemove in lettersToRemove)
            {
                if (char.ToLower(c) == char.ToLower(letterToRemove))
                {
                    shouldRemove = true;
                    break;
                }
            }

            if (!shouldRemove)
            {
                result.Append(c);
            }
        }

        return result.ToString();
    }

    static void DisplayStatistics(TextStatistics stats)
    {
        Console.WriteLine("\n=== Результаты анализа ===");
        Console.WriteLine($"Количество слов: {stats.WordCount}");
        Console.WriteLine($"Самое короткое слово: '{stats.ShortestWord}'");
        Console.WriteLine($"Самое длинное слово: '{stats.LongestWord}'");
        Console.WriteLine($"Количество предложений: {stats.SentenceCount}");
        Console.WriteLine($"Гласных букв: {stats.VowelCount}");
        Console.WriteLine($"Согласных букв: {stats.ConsonantCount}");
        Console.WriteLine($"Слов (без союзов и чисел): {stats.FilteredWordCount}");

        Console.WriteLine("\nЧастота букв:");
        List<char> sortedLetters = new List<char>(stats.LetterFrequency.Keys);
        sortedLetters.Sort();

        foreach (char letter in sortedLetters)
        {
            Console.WriteLine($"{letter}: {stats.LetterFrequency[letter]}");
        }
    }

    static void ShowPreviousStatistics()
    {
        if (allStatistics.Count == 0)
        {
            Console.WriteLine("\nСтатистика по предыдущим текстам отсутствует.");
            return;
        }

        Console.WriteLine($"\n=== Статистика по {allStatistics.Count} текстам ===");

        for (int i = 0; i < allStatistics.Count; i++)
        {
            Console.WriteLine($"\nТекст #{i + 1}:");
            string preview = allStatistics[i].Text.Length > 50 ?
                allStatistics[i].Text.Substring(0, 50) + "..." : allStatistics[i].Text;
            Console.WriteLine($"Первые 50 символов: {preview}");
            Console.WriteLine($"Слов: {allStatistics[i].WordCount}, " +
                            $"Предложений: {allStatistics[i].SentenceCount}, " +
                            $"Букв: {allStatistics[i].VowelCount + allStatistics[i].ConsonantCount}");
        }

        Console.WriteLine("\n=== Сводная статистика ===");
        int totalWords = 0, totalSentences = 0, totalLetters = 0;
        foreach (var stats in allStatistics)
        {
            totalWords += stats.WordCount;
            totalSentences += stats.SentenceCount;
            totalLetters += stats.VowelCount + stats.ConsonantCount;
        }
        Console.WriteLine($"Всего слов: {totalWords}");
        Console.WriteLine($"Всего предложений: {totalSentences}");
        Console.WriteLine($"Всего букв: {totalLetters}");
    }
}﻿
