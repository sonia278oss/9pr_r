using System;
using System.Collections.Generic; 
using System.IO;   
namespace FileApp
{
    public class User
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public User(string name, int age, string email)
        {
            Name = name;
            Age = age;
            Email = email;
        }
    }
    public class UserFileWriter
    {
        public void WriteUsers(List<User> users)
        {
            using (StreamWriter writer = new StreamWriter("file.data"))
            {
                foreach (var user in users)
                {
                    writer.WriteLine($"{user.Name},{user.Age},{user.Email}");
                }
            }
            Console.WriteLine("Файл file.data успешно создан!");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            List<User> userList = new List<User>
            {
                new User("Иван", 25, "ivan@example.com"),
                new User("Ольга", 30, "olga@example.com")
            };
            UserFileWriter writer = new UserFileWriter();
            writer.WriteUsers(userList);
            Console.WriteLine("Нажмите любую клавишу, чтобы выйти...");
            Console.ReadKey();
        }
    }
}
