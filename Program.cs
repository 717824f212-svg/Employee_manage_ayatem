namespace Employee_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeContainer container = new EmployeeContainer();
            Employee emp = null;
            while (true)
            {
                Console.WriteLine("1.Employee Add");
                Console.WriteLine("2.Employee update");
                Console.WriteLine("3.Employee Remove");
                Console.WriteLine("4.Employee View");
                Console.WriteLine("5.Exit");
                Console.WriteLine();
                Console.WriteLine("Enter Your Choice :");
                int choice = int.Parse(Console.ReadLine());
                switch(choice) {
                    case 1:
                        Console.WriteLine("Enter the Employee Id :");
                        int id=int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter the Employee Name :");
                        string name=Console.ReadLine();
                        Console.WriteLine("Enter the Employee Age :");
                        int age = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter the Employee City :");
                        string city = Console.ReadLine();
                        emp = new Employee(id,name,age,city);
                        if (container.AddEmployee(emp))
                        {
                            Console.WriteLine("Employee Added");
                        }
                        else
                        {
                            Console.WriteLine("Employee is not Added");
                        }
                        break;
                    case 2:
                        if (emp!=null)
                        {
                            Console.WriteLine("Update City Name Only .....");
                            Console.WriteLine("Enter the City Name :");
                            string ci=Console.ReadLine();
                            emp.City = ci;
                            if (container.UpdateEmp(1, emp))
                            {
                                Console.WriteLine("updated success fully .");
                                Console.WriteLine("if you click view option,show update details ...");
                            }
                            else
                            {
                                Console.WriteLine(" not updated .");
                            }

                        }
                        break;
                    case 3:
                        Console.WriteLine("Enter the Employee Id : ");
                        int i= int.Parse(Console.ReadLine());
                        if (container.RemoveEmp(i))
                        {
                            Console.WriteLine("deleted successfully ");
                        }
                        else
                        {
                            Console.WriteLine("not deleted the Employeee");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Enter the Employee Id : ");
                        int n = int.Parse(Console.ReadLine());
                        container.ViewEmployee(n);

                        break;
                    case 5:
                        Console.WriteLine("Thank You");
                        return;
                    default:
                        Console.WriteLine("Invalid Option .... ");
                        break;

                }
            
            }
        }
    }
}
