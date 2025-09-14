using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentLINQ
{
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();

            Console.Write("Nhập số lượng học sinh: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nNhập thông tin học sinh thứ {i + 1}:");

                Console.Write("Mã số: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Tên: ");
                string name = Console.ReadLine();

                Console.Write("Tuổi: ");
                int age = int.Parse(Console.ReadLine());

                students.Add(new Student { Id = id, Name = name, Age = age });
            }

            int choice;
            do
            {
                Console.WriteLine("\n=========== MENU ===========");
                Console.WriteLine("1. In toàn bộ danh sách học sinh");
                Console.WriteLine("2. Học sinh có tuổi từ 15 đến 18");
                Console.WriteLine("3. Học sinh có tên bắt đầu bằng chữ A");
                Console.WriteLine("4. Tính tổng tuổi của tất cả học sinh");
                Console.WriteLine("5. Tìm học sinh có tuổi lớn nhất");
                Console.WriteLine("6. Sắp xếp theo tuổi tăng dần");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn chức năng: ");

                choice = int.Parse(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("--- Danh sách học sinh ---");
                        foreach (var s in students)
                            Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
                        break;

                    case 2:
                        Console.WriteLine("--- Học sinh có tuổi từ 15 đến 18 ---");
                        var age15to18 = students.Where(s => s.Age >= 15 && s.Age <= 18);
                        foreach (var s in age15to18)
                            Console.WriteLine($"{s.Name} - {s.Age}");
                        break;

                    case 3:
                        Console.WriteLine("--- Học sinh có tên bắt đầu bằng chữ A ---");
                        var nameStartWithA = students.Where(s => s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase));
                        foreach (var s in nameStartWithA)
                            Console.WriteLine($"{s.Name}");
                        break;

                    case 4:
                        int totalAge = students.Sum(s => s.Age);
                        Console.WriteLine($"Tổng tuổi của tất cả học sinh: {totalAge}");
                        break;

                    case 5:
                        int maxAge = students.Max(s => s.Age);
                        var oldest = students.Where(s => s.Age == maxAge);
                        Console.WriteLine("--- Học sinh có tuổi lớn nhất ---");
                        foreach (var s in oldest)
                            Console.WriteLine($"{s.Name} - {s.Age}");
                        break;

                    case 6:
                        Console.WriteLine("--- Danh sách sắp xếp theo tuổi tăng dần ---");
                        var sorted = students.OrderBy(s => s.Age);
                        foreach (var s in sorted)
                            Console.WriteLine($"{s.Name} - {s.Age}");
                        break;

                    case 0:
                        Console.WriteLine("Thoát chương trình!");
                        break;

                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }
            } while (choice != 0);
        }
    }
}
