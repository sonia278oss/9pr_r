using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
public class User
{
    public string Name; public int Age; public string Email;
    public User(string n, int a, string e) { Name = n; Age = a; Email = e; }
}
public class UserFileWriter
{
    public void WriteUsers(List<User> users) =>
        File.WriteAllLines("file.data", users.Select(u => $"{u.Name},{u.Age},{u.Email}"));
}
public class UserFileReader
{
    public List<User> ReadUsers() => File.ReadAllLines("file.data")
        .Select(line => line.Split(',')).Select(p => new User(p[0], int.Parse(p[1]), p[2])).ToList();
}
public class UserProcessor
{
    private List<User> _u;
    public UserProcessor(List<User> u) => _u = u;
    public User FindUserByEmail(string e) => _u.FirstOrDefault(u => u.Email == e);
}
class Program
{
    static void Main()
    {
        var users = new List<User> { new User("Иван", 25, "ivan@mail.ru"), new User("Ольга", 30, "olga@mail.ru") };
        new UserFileWriter().WriteUsers(users);
        Console.WriteLine("Файл записан.");
        var loaded = new UserFileReader().ReadUsers();
        var found = new UserProcessor(loaded).FindUserByEmail("ivan@mail.ru");

        if (found != null) Console.WriteLine($"Найдено: {found.Name}, {found.Age} лет");

        Console.ReadKey();
    }
}
