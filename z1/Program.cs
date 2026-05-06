namespace FileApp
{
    public class FileManager
    {
        public void CreateAndWrite(string path, string text)
        {
            File.WriteAllText(path, text);
            Console.WriteLine($"--- Файл {path} создан и записан.");
        }
        public void ReadToConsole(string path)
        {
            if (File.Exists(path))
            {
                string content = File.ReadAllText(path);
                Console.WriteLine($"--- Содержимое файла: {content}");
            }
        }
        public void Copy(string source, string dest)
        {
            File.Copy(source, dest, true);
            Console.WriteLine($"--- Файл скопирован в {dest}. Существует: {File.Exists(dest)}");
        }
        public void Rename(string oldPath, string newName)
        {
            if (File.Exists(oldPath))
            {
                if (File.Exists(newName)) File.Delete(newName);
                File.Move(oldPath, newName);
                Console.WriteLine($"--- Файл переименован в {newName}");
            }
        }
        public void SafeDelete(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                    Console.WriteLine($"--- Файл {path} удален.");
                }
                else throw new FileNotFoundException();
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("--- ОШИБКА: Попытка удаления несуществующего файла (Пункт 7).");
            }
        }
    }
    public class FileInfoProvider
    {
        public void ShowInfo(string path)
        {
            FileInfo fi = new FileInfo(path);
            if (fi.Exists)
            {
                Console.WriteLine($"--- ИНФО: Размер: {fi.Length} байт, Создан: {fi.CreationTime}");
            }
        }
        public void ListFiles(string dir)
        {
            Console.WriteLine($"--- Список файлов в {dir}:");
            string[] files = Directory.GetFiles(dir);
            foreach (var f in files) Console.WriteLine("    " + Path.GetFileName(f));
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            string myFile = "andala.sa";
            string renamedFile = "andala.io";
            FileManager fm = new FileManager();
            FileInfoProvider ip = new FileInfoProvider();
            Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА");
            fm.CreateAndWrite(myFile, "Тестовая запись для лабы.");
            fm.ReadToConsole(myFile);
            ip.ShowInfo(myFile);
            fm.Copy(myFile, "copy_andala.sa");
            fm.Rename(myFile, renamedFile);
            ip.ListFiles(".");
            FileInfo fi = new FileInfo(renamedFile);
            fi.Attributes = FileAttributes.ReadOnly;
            Console.WriteLine("--- Установлен атрибут 'Только чтение'. Пробую записать...");
            try { File.WriteAllText(renamedFile, "Новый текст"); }
            catch { Console.WriteLine("--- Успех: Запись запрещена ошибкой доступа."); }
            fi.Attributes = FileAttributes.Normal;
            fm.SafeDelete("ghost_file.txt");
            Console.WriteLine("--- Удаление файлов по шаблону *.sa");
            string[] saFiles = Directory.GetFiles(".", "*.sa");
            foreach (var f in saFiles) File.Delete(f);
            Console.WriteLine("\n РАБОТА ЗАВЕРШЕНА ");
            Console.ReadKey();
        }
    }
}
