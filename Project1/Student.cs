using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project1
{
    internal class Student
    {
        public string Name;
        public string LastName;
        public string FatherName;
        public string DateOfBirth;
        public string JoinDate;
        public string Nationality;
        public Student(string name, string lastname, string fathername, string dateofbirth, string joindate, string nationality)
        {
            Name = name;
            LastName = lastname;
            FatherName = fathername;
            DateOfBirth = dateofbirth;
            JoinDate = joindate;
            Nationality = nationality;
        }
    }
}
