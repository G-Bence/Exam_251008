using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_251008
{
    /*dolgozok.txt*/
    internal class Employee
    {
        private string name;
        private string position;
        private string email;
        private string phoneNumber;
        private string salary;
        private string gender;

        public Employee(string name, string position, string email, string phoneNumber, string salary, string gender)
        {
            this.name = name;
            this.position = position;
            this.email = email;
            this.phoneNumber = phoneNumber;
            this.salary = salary;
            this.gender = gender;
        }

        public string Name { get => name; set => name = value; }
        public string Position { get => position; set => position = value; }
        public string Email { get => email; set => email = value; }
        public string PhoneNumber { get => phoneNumber; set => phoneNumber = value; }
        public string Salary { get => salary; set => salary = value; }
        public string Gender { get => gender; set => gender = value; }


        public override string ToString()
        {
            return $"Name: {this.name} \nPosition: {this.position} \nE-mail: {this.email} \nPhone Number: {this.phoneNumber} \nSalary: {this.salary}Ft \nGender: {this.gender}";
        }
    }


}
