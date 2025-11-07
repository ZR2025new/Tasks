using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace TextFileProcessor
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string file1Path = @"C:\Users\Ann\Desktop\file1.txt";
                string file2Path = @"C:\Users\Ann\Desktop\file2.txt";
                string result1Path = @"C:\Users\Ann\Desktop\result1.txt";
                string result2Path = @"C:\Users\Ann\Desktop\result2.txt";
                string problemsPath = @"C:\Users\Ann\Desktop\problems.txt";

                ProcessFile(file1Path, result1Path, problemsPath, ' ');
                ProcessFile(file2Path, result2Path, problemsPath, '|');
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void ProcessFile(string inputFilePath, string outputFilePath, string problemsFilePath, char delimiter)
        {
            if (!File.Exists(inputFilePath))
                return;

            string[] lines = File.ReadAllLines(inputFilePath);
            var validResults = new List<string>();

            if (inputFilePath.EndsWith("file2.txt"))
            {
                lines = CombineFile2Lines(lines);
            }

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string transformedData = TransformData(line, inputFilePath);
                if (transformedData != null)
                    validResults.Add(transformedData);
                else
                    LogProblem(line, inputFilePath, problemsFilePath);
            }

            File.WriteAllLines(outputFilePath, validResults);
        }
        static string[] CombineFile2Lines(string[] lines)
        {
            var combinedLines = new List<string>();
            string currentLine = "";

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                if (Regex.IsMatch(line.Trim(), @"^\d{4}-\d{2}-\d{2}"))
                {
                    if (!string.IsNullOrEmpty(currentLine))
                        combinedLines.Add(currentLine.Trim());
                    currentLine = line;
                }
                else
                {
                    currentLine += " " + line;
                }
            }
            if (!string.IsNullOrEmpty(currentLine))
                combinedLines.Add(currentLine.Trim());
            return combinedLines.ToArray();
        }
        static string TransformData(string input, string sourceFile)
        {
            if (sourceFile.EndsWith("file1.txt"))
                return TransformFile1Format(input);
            else if (sourceFile.EndsWith("file2.txt"))
                return TransformFile2Format(input);
            return null;
        }
        static string TransformFile1Format(string input)
        {
            string pattern = @"^\s*(\d{2}\.\d{2}\.\d{4})\s+(\d{2}:\d{2}:\d{2}(?:\.\d+)?)\s+(\w+)\s+(.+)\s*$";
            Match match = Regex.Match(input, pattern);
            if (match.Success)
            {
                string date = TransformDate(match.Groups[1].Value);
                string time = TransformTime(match.Groups[2].Value);
                string logLevel = TransformLogLevel(match.Groups[3].Value);
                string message = match.Groups[4].Value.Trim();

                return $"{date} {time} {logLevel} default {message}";
            }
            return null;
        }
        static string TransformFile2Format(string input)
        {
            string pattern = @"^\s*([^|]+)\|\s*([^|]+)\|\s*([^|]*)\|\s*([^|]*)\|\s*(.+)\s*$";
            Match match = Regex.Match(input, pattern);
            if (match.Success)
            {
                var datetimeParts = match.Groups[1].Value.Trim().Split(' ');
                string date = datetimeParts.Length > 0 ? TransformDate(datetimeParts[0]) : "unknown";
                string time = datetimeParts.Length > 1 ? TransformTime(datetimeParts[1]) : "unknown";

                string logLevel = TransformLogLevel(match.Groups[2].Value);
                string method = TransformMethod(match.Groups[4].Value);
                string message = match.Groups[5].Value.Trim();

                return $"{date} {time} {logLevel} {method} {message}";
            }
            return null;
        }
        static string TransformDate(string date)
        {
            date = date.Trim();
            Match matchDot = Regex.Match(date, @"^(\d{2})\.(\d{2})\.(\d{4})$");
            if (matchDot.Success)
                return $"{matchDot.Groups[3].Value}-{matchDot.Groups[2].Value}-{matchDot.Groups[1].Value}";
            return date;
        }
        static string TransformTime(string time)
        {
            return time.Trim();
        }
        static string TransformLogLevel(string logLevel)
        {
            string level = logLevel.Trim().ToLower();

            if (Regex.IsMatch(level, @"^warn(ing)?$")) return "warn";
            else if (Regex.IsMatch(level, @"^info(rmation)?$")) return "info";
            else return level;
        }
        static string TransformMethod(string method)
        {
            string cleanedMethod = method.Trim();
            return string.IsNullOrEmpty(cleanedMethod) ? "default" : cleanedMethod;
        }
        static void LogProblem(string problemData, string sourceFile, string problemsFilePath)
        {
            try
            {
                string safeProblemData = Regex.Replace(problemData, @"[\r\n]", " ");
                string problemEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Файл: {sourceFile} | Данные: {safeProblemData}";
                File.AppendAllText(problemsFilePath, problemEntry + Environment.NewLine);
            }
            catch
            {
                // Игнорирование ошибок записи
            }
        }
    }
}