using System;

namespace Literature
{
    public class Logger
    {
        // событие, которое сообщает о вызове метода Log
        public event Action<string> LogEvent;

        // обобщённый метод логирования
        public void Log<T>(T data, Func<T, string> messageFactory)
        {
            string message = messageFactory(data);
            // если к событию привязаны методы, то выполнить
            LogEvent?.Invoke(message);
        }
    }
}
