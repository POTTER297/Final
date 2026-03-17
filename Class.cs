using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final
{
    internal class Class
    {
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public List<Student> Students { get; } = new List<Student>();

        public Class() { }

        public Class(string courseName, string courseCode)
        {
            CourseName = courseName;
            CourseCode = courseCode;
        }

        public void AddStudent(string firstName, string lastName, string studentId, double score)
        {
            var s = new Student(firstName, lastName, studentId, score);
            s.grade = Grade(score);
            Students.Add(s);
        }

        public static string Grade(double score)
        {
            if (score >= 80 && score <= 100) return "A";
            if (score >= 75) return "B+";
            if (score >= 70) return "B";
            if (score >= 65) return "C+";
            if (score >= 60) return "C";
            if (score >= 55) return "D+";
            if (score >= 50) return "D";
            return "F";
        }

        public void PrintStudentsGrades()
        {
            Console.WriteLine($"Course: {CourseName} ({CourseCode})");
            if (Students.Count == 0)
            {
                Console.WriteLine("No students.");
                return;
            }

            foreach (var s in Students)
            {
                Console.WriteLine($"{s.studentid} {s.Firstname} {s.Lastname} Score:{s.score} Grade:{s.grade}");
            }
        }

        public Student GetHighestScoreStudent()
        {
            if (Students.Count == 0) return null;
            return Students.OrderByDescending(s => s.score).First();
        }

        public Student GetLowestScoreStudent()
        {
            if (Students.Count == 0) return null;
            return Students.OrderBy(s => s.score).First();
        }

        public double GetAverageScore()
        {
            if (Students.Count == 0) return 0.0;
            return Students.Average(s => s.score);
        }
    }
}
