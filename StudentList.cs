using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final
{
    internal class StudentList
    {
        private readonly List<Student> students = new List<Student>();

        public IReadOnlyList<Student> Students => students.AsReadOnly();

        public void Add(Student s)
        {
            if (s == null) throw new ArgumentNullException(nameof(s));
            students.Add(s);
        }

        public void Add(string first, string last, string id, double score)
        {
            var s = new Student(first ?? string.Empty, last ?? string.Empty, id ?? string.Empty, score);
            students.Add(s);
        }

        public void Print()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students.");
                return;
            }

            foreach (var s in students)
            {
                Console.WriteLine($"{s.studentid} {s.Firstname} {s.Lastname} Score:{s.score} Grade:{s.grade}");
            }
        }

        public Student GetHighest()
        {
            return students.Count == 0 ? null : students.OrderByDescending(s => s.score).First();
        }

        public Student GetLowest()
        {
            return students.Count == 0 ? null : students.OrderBy(s => s.score).First();
        }

        public double GetAverage()
        {
            return students.Count == 0 ? 0.0 : students.Average(s => s.score);
        }
    }
}

