using System;
using System.Collections.Generic;
using System.IO;

namespace BahiaTurismo.Services
{
    public static class LogService
    {
        private static readonly string LogFilePath = Path.Combine(Directory.GetCurrentDirectory(), "logs.txt");
        public static List<string> MemoryLogs { get; } = new List<string>();

        public static void LogToConsole(string message)
        {
            Console.WriteLine($"[CONSOLE] {DateTime.Now:dd/MM/yyyy HH:mm:ss} - {message}");
        }

        public static void LogToFile(string message)
        {
            string entry = $"[FILE] {DateTime.Now:dd/MM/yyyy HH:mm:ss} - {message}{Environment.NewLine}";
            File.AppendAllText(LogFilePath, entry);
        }

        public static void LogToMemory(string message)
        {
            MemoryLogs.Add($"[MEMORY] {DateTime.Now:dd/MM/yyyy HH:mm:ss} - {message}");
        }

        public static Action<string> CreateMulticastLogger()
        {
            Action<string> logger = LogToConsole;
            logger += LogToFile;
            logger += LogToMemory;
            return logger;
        }
    }
}