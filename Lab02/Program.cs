using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        List<Student> studentList = new List<Student>();
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n=== MENU ===");
            Console.WriteLine("1. Thêm sinh viên");
            Console.WriteLine("2. Hiển thị danh sách sinh viên");
            Console.WriteLine("3. SV thuộc khoa CNTT");
            Console.WriteLine("4. SV có điểm TB >= 5");
            Console.WriteLine("5. Sắp xếp theo điểm TB tăng dần");
            Console.WriteLine("6. SV có điểm TB >= 5 và thuộc CNTT");
            Console.WriteLine("7. SV có điểm TB cao nhất và thuộc CNTT");
            Console.WriteLine("8. Thống kê số lượng theo xếp loại");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn chức năng (0-8): ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddStudent(studentList);
                    break;

                case "2":
                    DisplayStudentList(studentList);
                    break;

                case "3":
                    DisplayStudentsByFaculty(studentList, "CNTT");
                    break;

                case "4":
                    DisplayStudentsWithHighAverageScore(studentList, 5);
                    break;

                case "5":
                    SortStudentsByAverageScore(studentList);
                    break;

                case "6":
                    DisplayStudentsByFacultyAndScore(studentList, "CNTT", 5);
                    break;

                case "7":
                    DisplayTopStudentsByFaculty(studentList, "CNTT");
                    break;

                case "8":
                    CountStudentRank(studentList);
                    break;

                case "0":
                    exit = true;
                    Console.WriteLine("Kết thúc chương trình.");
                    break;

                default:
                    Console.WriteLine("Tùy chọn không hợp lệ. Vui lòng chọn lại.");
                    break;
            }
        }
    }

    static void AddStudent(List<Student> studentList)
    {
        Console.WriteLine("\n=== Nhập thông tin sinh viên ===");
        Student student = new Student();
        student.Input();
        studentList.Add(student);
        Console.WriteLine("Thêm sinh viên thành công!");
    }

    static void DisplayStudentList(List<Student> studentList)
    {
        if (studentList.Count == 0)
        {
            Console.WriteLine("Danh sách trống!");
            return;
        }

        foreach (Student student in studentList)
        {
            student.Show();
        }
    }

    static void DisplayStudentsByFaculty(List<Student> studentList, string faculty)
    {
        Console.WriteLine("\n=== Danh sách sinh viên thuộc khoa {0} ===", faculty);
        var students = studentList
            .Where(s => s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase))
            .ToList();

        DisplayStudentList(students);
    }

    static void DisplayStudentsWithHighAverageScore(List<Student> studentList, float minDTB)
    {
        Console.WriteLine("\n=== Danh sách sinh viên có điểm TB >= {0} ===", minDTB);
        var students = studentList.Where(s => s.AverageScore >= minDTB).ToList();
        DisplayStudentList(students);
    }

    static void SortStudentsByAverageScore(List<Student> studentList)
    {
        Console.WriteLine("\n=== Danh sách sinh viên được sắp xếp theo điểm TB tăng dần ===");
        var sortedStudents = studentList.OrderBy(s => s.AverageScore).ToList();
        DisplayStudentList(sortedStudents);
    }

    static void DisplayStudentsByFacultyAndScore(List<Student> studentList,
        string faculty, float minDTB)
    {
        Console.WriteLine("\n=== Danh sách sinh viên có điểm TB >= {0} và thuộc khoa {1} ===",
            minDTB, faculty);

        var students = studentList
            .Where(s => s.AverageScore >= minDTB &&
                        s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase))
            .ToList();

        DisplayStudentList(students);
    }

    static void DisplayTopStudentsByFaculty(List<Student> studentList, string faculty)
    {
        Console.WriteLine("\n=== SV có điểm TB cao nhất và thuộc khoa {0} ===", faculty);

        var studentsInFaculty = studentList
            .Where(s => s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase));

        if (!studentsInFaculty.Any())
        {
            Console.WriteLine("Không có sinh viên nào thuộc khoa {0}.", faculty);
            return;
        }

        float maxScore = studentsInFaculty.Max(s => s.AverageScore);

        var topStudents = studentsInFaculty
            .Where(s => s.AverageScore == maxScore)
            .ToList();

        DisplayStudentList(topStudents);
    }

    static void CountStudentRank(List<Student> studentList)
    {
        Console.WriteLine("\n=== Thống kê số lượng sinh viên theo xếp loại ===");

        var rankCounts = studentList
            .GroupBy(s =>
            {
                if (s.AverageScore >= 9) return "Xuất sắc";
                else if (s.AverageScore >= 8) return "Giỏi";
                else if (s.AverageScore >= 7) return "Khá";
                else if (s.AverageScore >= 5) return "Trung bình";
                else if (s.AverageScore >= 4) return "Yếu";
                else return "Kém";
            })
            .Select(g => new { Rank = g.Key, Count = g.Count() });

        foreach (var item in rankCounts)
        {
            Console.WriteLine("{0}: {1} sinh viên", item.Rank, item.Count);
        }
    }
}
