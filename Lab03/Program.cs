using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        List<Student> students = new List<Student>();
        List<Teacher> teachers = new List<Teacher>();

        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("\n=== MENU ===");
            Console.WriteLine("1. Thêm sinh viên");
            Console.WriteLine("2. Thêm giáo viên");
            Console.WriteLine("3. Xuất danh sách sinh viên");
            Console.WriteLine("4. Xuất danh sách giáo viên");
            Console.WriteLine("5. Số lượng từng danh sách");
            Console.WriteLine("6. Sinh viên thuộc khoa CNTT");
            Console.WriteLine("7. Giáo viên có địa chỉ chứa 'Quận 9'");
            Console.WriteLine("8. Sinh viên có điểm TB cao nhất thuộc khoa CNTT");
            Console.WriteLine("9. Thống kê số lượng xếp loại sinh viên");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn chức năng (0-9): ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddStudent(students);
                    break;
                case "2":
                    AddTeacher(teachers);
                    break;
                case "3":
                    DisplayStudentList(students);
                    break;
                case "4":
                    DisplayTeacherList(teachers);
                    break;
                case "5":
                    DisplayCounts(students, teachers);
                    break;
                case "6":
                    DisplayStudentsByFaculty(students, "CNTT");
                    break;
                case "7":
                    DisplayTeachersByAddress(teachers, "Quận 9");
                    break;
                case "8":
                    DisplayTopStudentsByFaculty(students, "CNTT");
                    break;
                case "9":
                    CountStudentRank(students);
                    break;
                case "0":
                    exit = true;
                    Console.WriteLine("Kết thúc chương trình.");
                    break;
                default:
                    Console.WriteLine("Lựa chọn không hợp lệ, mời chọn lại.");
                    break;
            }
        }
    }

    static void AddStudent(List<Student> students)
    {
        Console.WriteLine("\n=== Nhập thông tin sinh viên ===");
        Student s = new Student();
        s.Input();
        students.Add(s);
        Console.WriteLine("Thêm sinh viên thành công!");
    }

    static void AddTeacher(List<Teacher> teachers)
    {
        Console.WriteLine("\n=== Nhập thông tin giáo viên ===");
        Teacher t = new Teacher();
        t.Input();
        teachers.Add(t);
        Console.WriteLine("Thêm giáo viên thành công!");
    }

    // HÀM HIỂN THỊ SINH VIÊN ĐÃ CẢI TIẾN
    static void DisplayStudentList(List<Student> students)
    {
        Console.WriteLine("\n=== Danh sách sinh viên ===");
        if (students.Count == 0)
        {
            Console.WriteLine("Danh sách sinh viên trống.");
            return;
        }

        // Vẽ tiêu đề bảng
        Console.WriteLine(new string('-', 90));
        Console.WriteLine("| {0,-10} | {1,-20} | {2,-10} | {3,-20} | {4,-10} |",
                          "MÃ SV", "TÊN", "ĐIỂM TB", "KHOA", "NGÀY SINH");
        Console.WriteLine(new string('-', 90));

        // Xuất dữ liệu từng sinh viên
        foreach (var s in students)
        {
            Console.WriteLine("| {0,-10} | {1,-20} | {2,-10:F2} | {3,-20} | {4,-10} |",
                              s.StudentID ?? "N/A",
                              s.Name ?? "N/A",
                              s.AverageScore,
                              s.Faculty ?? "N/A",
                              s.DateOfBirth ?? "N/A");
        }
        Console.WriteLine(new string('-', 90));
    }

    // HÀM HIỂN THỊ GIÁO VIÊN ĐÃ CẢI TIẾN
    static void DisplayTeacherList(List<Teacher> teachers)
    {
        Console.WriteLine("\n=== Danh sách giáo viên ===");
        if (teachers.Count == 0)
        {
            Console.WriteLine("Danh sách giáo viên trống.");
            return;
        }

        // Vẽ tiêu đề bảng
        Console.WriteLine(new string('-', 100));
        Console.WriteLine("| {0,-10} | {1,-20} | {2,-15} | {3,-20} | {4,-15} |",
                          "MÃ GV", "TÊN", "TRÌNH ĐỘ", "BỘ MÔN", "ĐỊA CHỈ");
        Console.WriteLine(new string('-', 100));

        // Xuất dữ liệu từng giáo viên
        foreach (var t in teachers)
        {
            Console.WriteLine("| {0,-10} | {1,-20} | {2,-15} | {3,-20} | {4,-15} |",
                              t.TeacherID ?? "N/A",
                              t.Name ?? "N/A",
                              t.Qualification ?? "N/A",
                              t.Department ?? "N/A",
                              (t.Address != null && t.Address.Length > 15) ? t.Address.Substring(0, 12) + "..." : t.Address ?? "N/A"); // Cắt bớt địa chỉ nếu quá dài
        }
        Console.WriteLine(new string('-', 100));
    }

    // Các hàm tìm kiếm/lọc khác cũng cần được cập nhật để gọi hàm hiển thị mới.
    // Ví dụ:

    static void DisplayStudentsByFaculty(List<Student> students, string faculty)
    {
        Console.WriteLine($"\n=== Danh sách sinh viên khoa {faculty} ===");
        var filtered = students.Where(s => s.Faculty != null && s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();
        if (filtered.Count == 0)
        {
            Console.WriteLine("Không có sinh viên thuộc khoa này.");
            return;
        }
        DisplayStudentList(filtered); // Dùng lại hàm hiển thị đã format
    }

    static void DisplayTeachersByAddress(List<Teacher> teachers, string addressKeyword)
    {
        Console.WriteLine($"\n=== Danh sách giáo viên có địa chỉ chứa '{addressKeyword}' ===");
        var filtered = teachers.Where(t => t.Address != null && t.Address.IndexOf(addressKeyword, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        if (filtered.Count == 0)
        {
            Console.WriteLine("Không có giáo viên nào thỏa mãn.");
            return;
        }
        DisplayTeacherList(filtered); // Dùng lại hàm hiển thị đã format
    }

    static void DisplayTopStudentsByFaculty(List<Student> students, string faculty)
    {
        Console.WriteLine($"\n=== Sinh viên có điểm TB cao nhất thuộc khoa {faculty} ===");
        var studentsInFaculty = students.Where(s => s.Faculty != null && s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase));
        if (!studentsInFaculty.Any())
        {
            Console.WriteLine("Không có sinh viên thuộc khoa này.");
            return;
        }
        float maxScore = studentsInFaculty.Max(s => s.AverageScore);
        var topStudents = studentsInFaculty.Where(s => s.AverageScore == maxScore).ToList();

        // Dùng lại hàm hiển thị đã format
        DisplayStudentList(topStudents);
    }

    // Hàm CountStudentRank vẫn giữ nguyên, nhưng cần sửa nhẹ về logic:
    static void CountStudentRank(List<Student> students)
    {
        Console.WriteLine("\n=== Thống kê số lượng sinh viên theo xếp loại ===");

        var rankGroups = students.GroupBy(s =>
        {
            if (s.AverageScore >= 9) return "Xuất sắc";
            else if (s.AverageScore >= 8) return "Giỏi";
            else if (s.AverageScore >= 7) return "Khá";
            else if (s.AverageScore >= 5) return "Trung bình";
            else return "Yếu/Kém"; // Kết hợp yếu và kém cho đơn giản
        }).OrderByDescending(g => g.Count()); // Sắp xếp để dễ nhìn

        Console.WriteLine("| {0,-15} | {1,-10} |", "XẾP LOẠI", "SỐ LƯỢNG");
        Console.WriteLine(new string('-', 30));

        foreach (var group in rankGroups)
        {
            Console.WriteLine("| {0,-15} | {1,-10} |", group.Key, group.Count());
        }

        // Đảm bảo in ra các xếp loại không có sinh viên
        var allRanks = new List<string> { "Xuất sắc", "Giỏi", "Khá", "Trung bình", "Yếu/Kém" };
        foreach (var rank in allRanks)
        {
            if (!rankGroups.Any(g => g.Key == rank))
            {
                Console.WriteLine("| {0,-15} | {1,-10} |", rank, 0);
            }
        }
        Console.WriteLine(new string('-', 30));
    }

    static void CountStudentRank(List<Student> students)
    {
        Console.WriteLine("\nThống kê số lượng sinh viên theo xếp loại:");

        var rankGroups = students.GroupBy(s =>
        {
            if (s.AverageScore >= 9) return "Xuất sắc";
            else if (s.AverageScore >= 8) return "Giỏi";
            else if (s.AverageScore >= 7) return "Khá";
            else if (s.AverageScore >= 5) return "Trung bình";
            else if (s.AverageScore >= 4) return "Yếu";
            else return "Kém";
        });

        foreach (var group in rankGroups)
        {
            Console.WriteLine("{0}: {1} sinh viên", group.Key, group.Count());
        }
    }
}

