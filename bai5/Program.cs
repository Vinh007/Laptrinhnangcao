using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
// bai 5
class Student
{
    public string Name { get; set; }
    public int Semester { get; set; }
    public string CourseName { get; set; }

    public override string ToString()
    {
        return $"{Name} | Semester: {Semester} | Course: {CourseName}";
    }
}

class StudentManager
{
    private List<Student> students = new List<Student>();
    private string filePath = "student.txt"; 

    // 1. Đọc danh sách sinh viên từ tệp
    public void LoadFromFile()
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine("File students.txt không tồn tại!");
            return;
        }

        students.Clear();
        string[] lines = File.ReadAllLines(filePath);
        foreach (string line in lines)
        {
            string[] parts = line.Split(',');
            if (parts.Length == 3)
            {
                Student s = new Student
                {
                    Name = parts[0].Trim(),
                    Semester = int.Parse(parts[1].Trim()),
                    CourseName = parts[2].Trim()
                };
                if (IsValidCourse(s.CourseName))
                    students.Add(s);
            }
        }
        Console.WriteLine("Đã nạp dữ liệu từ file students.txt.");
    }

    private bool IsValidCourse(string course)
    {
        string[] validCourses = { "Java", ".Net", "C/C++" };
        return validCourses.Contains(course);
    }

    // Hiển thị toàn bộ sinh viên
    public void DisplayAll()
    {
        if (students.Count == 0)
        {
            Console.WriteLine("Danh sách sinh viên rỗng.");
            return;
        }

        Console.WriteLine("\n=== Danh sách sinh viên ===");
        foreach (var s in students)
        {
            Console.WriteLine(s);
        }
    }

    // 2. Tìm kiếm sinh viên theo tên
    public void SearchByName(string name)
    {
        var result = students
            .Where(s => s.Name != null &&
                        s.Name.ToLower().Contains(name.ToLower()))
            .ToList();

        if (result.Count == 0)
        {
            Console.WriteLine("Không tìm thấy sinh viên nào.");
        }
        else
        {
            Console.WriteLine("Kết quả tìm kiếm:");
            foreach (var s in result) Console.WriteLine(s);
        }
    }

    // 3. Sửa thông tin sinh viên
    public void EditStudent(string name)
    {
        var student = students.FirstOrDefault(s =>
            s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (student == null)
        {
            Console.WriteLine("Không tìm thấy sinh viên.");
            return;
        }

        Console.WriteLine("Nhập tên mới (Enter để bỏ qua):");
        string newName = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newName)) student.Name = newName;

        Console.WriteLine("Nhập học kỳ mới (Enter để bỏ qua):");
        string newSemester = Console.ReadLine();
        if (int.TryParse(newSemester, out int sem)) student.Semester = sem;

        Console.WriteLine("Nhập khóa học mới (Java/.Net/C/C++), Enter để bỏ qua:");
        string newCourse = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newCourse) && IsValidCourse(newCourse))
            student.CourseName = newCourse;

        SaveToFile();
        Console.WriteLine("Đã cập nhật thông tin sinh viên.");
    }

    // 3. Xóa thông tin sinh viên
    public void DeleteStudent(string name)
    {
        var student = students.FirstOrDefault(s =>
            s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (student == null)
        {
            Console.WriteLine("Không tìm thấy sinh viên.");
            return;
        }

        students.Remove(student);
        SaveToFile();
        Console.WriteLine("Đã xóa sinh viên.");
    }

    // 4. Thống kê số lần đăng ký
    public void Statistic()
    {
        var stats = students
            .GroupBy(s => new { s.Name, s.CourseName })
            .Select(g => new
            {
                StudentName = g.Key.Name,
                Course = g.Key.CourseName,
                Total = g.Count()
            });

        Console.WriteLine("\nStudent Name | Course | Total of Course");
        foreach (var item in stats)
        {
            Console.WriteLine($"{item.StudentName} | {item.Course} | {item.Total}");
        }
    }

    // Ghi danh sách sinh viên ra file
    private void SaveToFile()
    {
        List<string> lines = new List<string>();
        foreach (var s in students)
        {
            lines.Add($"{s.Name},{s.Semester},{s.CourseName}");
        }
        File.WriteAllLines(filePath, lines);
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        StudentManager sm = new StudentManager();

        while (true)
        {
            Console.WriteLine("\n=== MENU ===");
            Console.WriteLine("1. Đọc danh sách sinh viên từ students.txt");
            Console.WriteLine("2. Hiển thị toàn bộ sinh viên");
            Console.WriteLine("3. Tìm kiếm sinh viên theo tên");
            Console.WriteLine("4. Sửa thông tin sinh viên");
            Console.WriteLine("5. Xóa thông tin sinh viên");
            Console.WriteLine("6. Thống kê số lần đăng ký");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn chức năng: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    sm.LoadFromFile();
                    break;
                case "2":
                    sm.DisplayAll();
                    break;
                case "3":
                    Console.Write("Nhập tên cần tìm: ");
                    string nameSearch = Console.ReadLine();
                    sm.SearchByName(nameSearch);
                    break;
                case "4":
                    Console.Write("Nhập tên sinh viên cần sửa: ");
                    string nameEdit = Console.ReadLine();
                    sm.EditStudent(nameEdit);
                    break;
                case "5":
                    Console.Write("Nhập tên sinh viên cần xóa: ");
                    string nameDel = Console.ReadLine();
                    sm.DeleteStudent(nameDel);
                    break;
                case "6":
                    sm.Statistic();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Lựa chọn không hợp lệ.");
                    break;
            }
        }
    }
}
