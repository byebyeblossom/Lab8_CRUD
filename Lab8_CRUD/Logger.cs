using System;
using System.IO;

namespace Lab8_CRUD
{
    public static class Logger
    {
        private static readonly string logFilePath = "errors.log";
        private static readonly string archiveLogFilePath = "errors_old.log";

        // Метод для проверки размера лога и архивации (Шаг 9.2)
        private static void CheckLogSize()
        {
            try
            {
                FileInfo fi = new FileInfo(logFilePath);
                if (fi.Exists && fi.Length > 1024 * 1024) // Если больше 1 МБ
                {
                    if (File.Exists(archiveLogFilePath))
                        File.Delete(archiveLogFilePath);
                    File.Move(logFilePath, archiveLogFilePath);
                }
            }
            catch { /* Игнорируем ошибки ротации логов */ }
        }

        public static void LogError(string message, Exception ex = null)
        {
            try
            {
                CheckLogSize();
                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | ERROR | {message}";
                if (ex != null)
                {
                    logEntry += $" | {ex.GetType().Name}: {ex.Message}";
                }
                logEntry += Environment.NewLine;
                File.AppendAllText(logFilePath, logEntry);
            }
            catch { }
        }

        public static void LogInfo(string message)
        {
            try
            {
                CheckLogSize();
                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | INFO | {message}{Environment.NewLine}";
                File.AppendAllText(logFilePath, logEntry);
            }
            catch { }
        }
    }
}