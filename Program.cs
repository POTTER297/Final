using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Final
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Class course = null;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Commands: เพื่มรายวิชา, เพื่มรายชื่อ, รายชื่อในรายวิชา, คะแนนสูงสุด, คะแนนน้อยสุด, ค่าเฉลี่ย, ออกจากโปรแกรม");
                Console.Write("Enter command: ");
                var cmd = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(cmd)) continue;

                cmd = cmd.Trim().ToLower();
                if (cmd == "ออกจากโปรแกรม") break;

                if (cmd == "เพื่มรายวิชา")
                {
                    Console.Write("ชือวิชา: ");
                    var name = Console.ReadLine();
                    Console.Write("รหัสวิชา: ");
                    var code = Console.ReadLine();
                    course = new Class(name ?? "", code ?? "");
                    Console.WriteLine("คุณได้เพื่มรายวิชาแล้ว.");
                    continue;
                }

                if (cmd == "เพื่มรายชื่อ")
                {
                    if (course == null)
                    {
                        Console.WriteLine("ไม่สามารถทำได้ต้องสร้างรายวิชาก่อน");
                        continue;
                    }
                    Console.Write("ชื่อจริง: ");
                    var first = Console.ReadLine();
                    Console.Write("นามสกุล: ");
                    var last = Console.ReadLine();
                    Console.Write("รหัสนักศึกษา: ");
                    var id = Console.ReadLine();
                    Console.Write("คะแนน (0-100): ");
                    var scoreText = Console.ReadLine();
                    double score;
                    if (!double.TryParse(scoreText, out score) || score < 0 || score > 100)
                    {
                        Console.WriteLine("ใส่คะแนนเป็นตัวเลข.");
                        continue;
                    }
                    course.AddStudent(first ?? "", last ?? "", id ?? "", score);
                    Console.WriteLine("Student added.");
                    continue;
                }

                if (course == null)
                {
                    Console.WriteLine("No course. Use 'create' first.");
                    continue;
                }

                if (cmd == "รายชื่อในรายวิชา")
                {
                    course.PrintStudentsGrades();
                    continue;
                }

                if (cmd == "คะแนนสูงสุด")
                {
                    var s = course.GetHighestScoreStudent();
                    if (s == null) Console.WriteLine("No students.");
                    else Console.WriteLine($"Highest: {s.studentid} {s.Firstname} {s.Lastname} Score:{s.score} Grade:{s.grade}");
                    continue;
                }

                if (cmd == "คะแนนน้อยสุด")
                {
                    var s = course.GetLowestScoreStudent();
                    if (s == null) Console.WriteLine("No students.");
                    else Console.WriteLine($"Lowest: {s.studentid} {s.Firstname} {s.Lastname} Score:{s.score} Grade:{s.grade}");
                    continue;
                }

                if (cmd == "ค่าเฉลี่ย")
                {
                    var avg = course.GetAverageScore();
                    Console.WriteLine($"Average: {avg:F2}");
                    continue;
                }

                Console.WriteLine("Unknown command.");
            }
        }
    }
}
