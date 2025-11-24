using ConsoleApp15.Models;
using EfSqlDemo.Data;

namespace ConsoleApp15
{
    internal class Program
    {
        static void Main(string[] args)
        {

            using var db = new AppDbContext();

            // Yeni məhsul əlavə et
            var teachers = new Teachers { Name = "Keyboard", Surname = "TEmplate" };
            db.Teachers.Add(teachers);
            db.SaveChanges();

            Console.WriteLine("Teacher saved!");


            var products = db.Teachers.ToList();

            foreach (var t in products)
            {
                Console.WriteLine($"{t.Id} - {t.Name} - {t.Surname}");
            }
        }
    }
}








