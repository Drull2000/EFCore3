using System;
using System.Linq;
using EFCore3.Entities;

class Program
{
    static void Main()
    {
        using var db = new AppDbContext();

        while (true)
        {
            Console.WriteLine("1 - Create Student");
            Console.WriteLine("2 - Create Teacher");
            Console.WriteLine("3 - Show Students");
            Console.WriteLine("4 - Show Teachers");
            Console.WriteLine("0 - Exit");

            var choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Name: ");
                var name = Console.ReadLine();

                Console.Write("Age: ");
                var age = int.Parse(Console.ReadLine());

                var student = new Student { Name = name, Age = age };
                db.Students.Add(student);
                db.SaveChanges();
            }

            if (choice == "2")
            {
                Console.Write("Full name: ");
                var name = Console.ReadLine();

                Console.Write("Age: ");
                var age = int.Parse(Console.ReadLine());

                Console.Write("Salary: ");
                var salary = decimal.Parse(Console.ReadLine());

                var teacher = new Teacher { FullName = name, Age = age, Salary = salary };
                db.Teachers.Add(teacher);
                db.SaveChanges();
            }

            if (choice == "3")
            {
                var students = db.Students.ToList();
                foreach (var s in students)
                    Console.WriteLine($"{s.Id} {s.Name} {s.Age}");
            }

            if (choice == "4")
            {
                var teachers = db.Teachers.ToList();
                foreach (var t in teachers)
                    Console.WriteLine($"{t.Id} {t.FullName} {t.Age} {t.Salary}");
            }

            if (choice == "0")
                break;
        }
    }
}