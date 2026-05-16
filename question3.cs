using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab8prem
{
    class Student
    {
        public string Name;
        public string Address;
        public string Campus;
    }

    class Question3
    {
        static void Main()
        {
            List<Student> stu = new List<Student>();

            Console.Write("Enter number of students: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Student s = new Student();

                Console.Write("Enter Name: ");
                s.Name = Console.ReadLine();

                Console.Write("Enter Address: ");
                s.Address = Console.ReadLine();

                Console.Write("Enter Campus: ");
                s.Campus = Console.ReadLine();

                stu.Add(s);
            }

            var result = from s in stu
                         where s.Address == "Kirtipur"
                         && s.Campus == "Patan Multiple Campus"
                         select s;

            Console.WriteLine("\nSelected Students:");

            foreach (var x in result)
            {
                Console.WriteLine(x.Name + " " + x.Address + " " + x.Campus);
            }

            Console.ReadKey();
        }
    }

}
