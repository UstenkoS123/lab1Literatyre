using System;
using System.IO;

namespace Literature
{
    public class LogPrinter
    {
        // флаги вывода в консоль и файл, путь до файла
        private bool writeToConsole;
        private bool writeToFile;
        private string filePath = "library_log.txt";

        public LogPrinter(
            Logger logger,
            bool console,
            bool file)
        {
            writeToConsole = console;
            writeToFile = file;

            // метод printlog теперь будет срабатывать при вызове logger.log()
            logger.LogEvent += PrintLog;
        }

        // формат вывода лога
        private void PrintLog(string message)
        {
            string logMessage =
                DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss")
                + " | "
                + message;

            if (writeToConsole)
            {
                Console.WriteLine(logMessage);
            }

            if (writeToFile)
            {
                File.AppendAllText(
                    filePath,
                    logMessage + Environment.NewLine
                );
            }
        }
    }
}
