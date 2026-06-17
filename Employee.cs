using System;
using System.Collections.Generic;
using System.Text;

namespace Employee_System
{
    public class Employee
    {
        public int Id { get; set;  }
        public string Name { get; set; }
        public int Age { get; set; }
        public string City {  get; set; }

        public Employee(int Id, string Name, int Age, string City)
        {
            this.Id = Id;
            this.Name = Name;
            this.Age = Age;
            this.City = City;
        }
    }
}
