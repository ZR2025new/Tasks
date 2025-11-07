using System;
using System.Threading;
using System.Threading.Tasks;
public static class Server
{
    private static int _count = 0;
    private static readonly ReaderWriterLockSlim _rwLock = new ReaderWriterLockSlim();

    // Метод для чтения (множество читателей могут читать параллельно)
    public static int GetCount()
    {
        _rwLock.EnterReadLock();
        try
        {
            // Имитация времени чтения
            Thread.Sleep(50);
            return _count;
        }
        finally
        {
            _rwLock.ExitReadLock();
        }
    }
    // Метод для записи (писатели работают последовательно)
    public static void AddToCount(int value)
    {
        _rwLock.EnterWriteLock();
        try
        {
            // Имитация времени записи
            Thread.Sleep(100);
            _count += value;
            Console.WriteLine($"Писатель записал: {value}, текущее значение count: {_count}");
        }
        finally
        {
            _rwLock.ExitWriteLock();
        }
    }
}
// Класс для тестирования
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Запуск теста читателей и писателей...");
        // Запуск нескольких задач-читателей
        var readerTasks = new Task[5];
        for (int i = 0; i < readerTasks.Length; i++)
        {
            int readerId = i + 1;
            readerTasks[i] = Task.Run(() => ReaderWorker(readerId));
        }
        // Запуск нескольких задач-писателей
        var writerTasks = new Task[3];
        for (int i = 0; i < writerTasks.Length; i++)
        {
            int writerId = i + 1;
            writerTasks[i] = Task.Run(() => WriterWorker(writerId));
        }
        // Ожидание завершения всех задач
        Task.WaitAll(readerTasks);
        Task.WaitAll(writerTasks);

        Console.WriteLine($"Финальное значение count: {Server.GetCount()}");
        Console.WriteLine("Тест завершён!");
    }
    // Работа читателя
    static void ReaderWorker(int readerId)
    {
        var random = new Random();
        for (int i = 0; i < 3; i++)
        {
            int count = Server.GetCount();
            Console.WriteLine($"Читатель {readerId} прочитал: {count}");
            Thread.Sleep(random.Next(100, 300));
        }
    }
    // Работа писателя
    static void WriterWorker(int writerId)
    {
        var random = new Random();
        for (int i = 0; i < 2; i++)
        {
            int valueToAdd = random.Next(1, 10);
            Server.AddToCount(valueToAdd);
            Thread.Sleep(random.Next(200, 500));
        }
    }
}