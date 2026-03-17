using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final
{
    internal class newClass : Class
    {
        public newClass(string c) : base()
        {
            this.CourseName = c;
        }

        public newClass(string courseName, string courseCode) : base(courseName, courseCode)
        {
        }

    }
}