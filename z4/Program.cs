using System;
using System.IO;

namespace WatcherApp
{
    public class FileWatcher
    {
        private FileSystemWatcher _watcher;
        public void StartWatch(string path)
        {
            _watcher = new FileSystemWatcher(path);
            _watcher.Created += OnCreated;
            _watcher.Deleted += OnDeleted;
            _watcher.EnableRaisingEvents = true;
            Console.WriteLine($"--- Наблюдение за папкой: {path} запущено ---");
            Console.WriteLine("--- Создайте или удалите файл в этой папке, чтобы увидеть лог ---");
        }
        private void OnCreated(object sender, FileSystemEventArgs e)
        {
            Console.WriteLine($"Файл {e.Name} создан");
        }
        private void OnDeleted(object sender, FileSystemEventArgs e)
        {
            Console.WriteLine($"Файл {e.Name} удален");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            FileWatcher fw = new FileWatcher();
            string folderPath = Directory.GetCurrentDirectory();
            fw.StartWatch(folderPath);
            Console.WriteLine("Нажмите 'Enter', чтобы остановить наблюдение...");
            Console.ReadLine();
        }
    }
}
