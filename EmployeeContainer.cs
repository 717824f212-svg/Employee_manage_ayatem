using System;
using System.Collections.Generic;
using System.Text;

namespace Employee_System
{
    public class EmployeeContainer
    {
        List<Employee> obj;
        public EmployeeContainer()
        {
            obj = new List<Employee>();
        }

        //add
        public bool AddEmployee(Employee employee)
        {
            bool flag = false;
            if (employee != null)
            {
                obj.Add(employee);
                flag = true;
            }
            return flag;
        }

        //update
        public bool UpdateEmp(int id, Employee emp)
        {
            bool flag = false;
            foreach (Employee item in obj)
            {
                if (item.Id == id)
                {
                    item.City = emp.City;
                    flag = true;
                }
            }
            return flag;
        }
        //remove
        public bool RemoveEmp(int id)
        {
            bool flag = false;
            foreach (Employee item in obj)
            {
                if (item.Id == id)
                {
                    obj.Remove(item);
                    flag = true;
                }
            }
            return flag;
        }
        //view
        public void ViewEmployee(int id)
        {
            foreach (Employee item in obj)
            {
                if (item.Id == id)
                {
                    Console.WriteLine($"Employee Name : {item.Name} , Age : {item.Age} , City : {item.City}");
                }
                else
                {
                    Console.WriteLine("Invalid Emlpoyee Id");
                }
            }

        }
}
}
