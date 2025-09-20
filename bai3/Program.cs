using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
// bai 3
class TextProcessor
{
    private string text;

    public void Input()
    {
        Console.WriteLine("Nhap đoan van ban:");
        text = Console.ReadLine();
    }

    // Hàm chuẩn hóa văn bản
    public void Normalize()
    {
        if (string.IsNullOrEmpty(text)) return;

        // 1. Xóa khoảng trắng thừa
        text = Regex.Replace(text, @"\s+", " ").Trim();

        // 2. Viết hoa ký tự đầu mỗi câu
        string[] sentences = Regex.Split(text, @"([.!?])"); // tách theo dấu chấm, chấm hỏi, chấm than
        for (int i = 0; i < sentences.Length; i++)
        {
            string s = sentences[i].Trim();
            if (s.Length > 0 && char.IsLetter(s[0]))
            {
                sentences[i] = char.ToUpper(s[0]) + s.Substring(1);
            }
        }
        text = string.Join("", sentences).Trim();
    }

    // Đếm tổng số từ
    public int CountWords()
    {
        if (string.IsNullOrWhiteSpace(text)) return 0;
        string[] words = text.Split(new char[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        return words.Length;
    }

    // Đếm số từ khác nhau
    public int CountDistinctWords()
    {
        if (string.IsNullOrWhiteSpace(text)) return 0;
        string[] words = text.ToLower().Split(new char[] { ' ', '\t', '\n', '\r', '.', ',', ';', ':', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
        return words.Distinct().Count();
    }

    // Thống kê tần suất từ
    public Dictionary<string, int> WordFrequency()
    {
        Dictionary<string, int> freq = new Dictionary<string, int>();

        if (string.IsNullOrWhiteSpace(text)) return freq;

        string[] words = text.ToLower().Split(new char[] { ' ', '\t', '\n', '\r', '.', ',', ';', ':', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (string w in words)
        {
            if (freq.ContainsKey(w))
                freq[w]++;
            else
                freq[w] = 1;
        }
        return freq;
    }

    public void DisplayResult()
    {
        Console.WriteLine("\n=== Van ban sau khi chuan hoa ===");
        Console.WriteLine(text);

        Console.WriteLine($"\nTong so tu: {CountWords()}");
        Console.WriteLine($"So luong tu khac nhau: {CountDistinctWords()}");

        Console.WriteLine("\n=== Thong ke tan suat tu ===");
        var freq = WordFrequency();
        foreach (var kv in freq.OrderByDescending(x => x.Value))
        {
            Console.WriteLine($"{kv.Key} : {kv.Value}");
        }
    }
}

class Program
{
    static void Main()
    {
        TextProcessor tp = new TextProcessor();
        tp.Input();

        tp.Normalize(); 
        tp.DisplayResult(); 
    }
}
