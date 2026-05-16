using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab8prem
{
    class Employee
    {
        public int Id;
        public string Name;
        public double Salary;
    }

    class Question2
    {
        static void Main()
        {
            List<Employee> emp = new List<Employee>();

            Console.Write("Enter number of employees: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Employee e = new Employee();

                Console.Write("Enter Employee ID: ");
                e.Id = int.Parse(Console.ReadLine());

                Console.Write("Enter Employee Name: ");
                e.Name = Console.ReadLine();

                Console.Write("Enter Salary: ");
                e.Salary = double.Parse(Console.ReadLine());

                emp.Add(e);
            }

            var result = from e in emp
                         orderby e.Name descending
                         select e;

            Console.WriteLine("\nEmployee Records in Descending Order:");

            foreach (var x in result)
            {
                Console.WriteLine(x.Id + " " + x.Name + " " + x.Salary);
            }

            Console.ReadKey();
        }
    }
}
