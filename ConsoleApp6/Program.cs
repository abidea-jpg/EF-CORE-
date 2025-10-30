using ConsoleApp6.Data;
using ConsoleApp6.Models;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            DataDbContext db = new DataDbContext();
            db.Students.Add(new Student { Name = "Teymurleng", Description = "Fizika" });
            db.SaveChanges();
            db.Students.Add(new Student { Name = "Yusuf", Description = "IT" });
            db.SaveChanges();
            db.Students.Add(new Student { Name = "Samir", Description = "Full Stack" });
            db.SaveChanges();
        }
    }
}
