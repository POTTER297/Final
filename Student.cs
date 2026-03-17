using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final
{
    internal class Student
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string studentid { get; set; }
        public double score { get; set; }
        public string grade { get; set; }

        public Student() { }

        public Student(string Firstname, string Lastname, string studentid, double score)
        {
            this.Firstname = Firstname;
            this.Lastname = Lastname;
            this.Lastname = studentid;
            this.score = score;
        }
    }
}