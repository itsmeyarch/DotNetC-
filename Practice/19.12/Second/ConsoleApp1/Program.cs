using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Employee
    {
        public string FullName { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public string Email { get; set; }

        public override string ToString()
        {
            return $"{FullName} | {Position} | {Salary} | {Email}";
        }
    }

    class Program
    {
        static List<Employee> employees = new List<Employee>();

        static void Main()
        {
            employees.Add(new Employee { FullName = "Іваненко І.І.", Position = "Developer", Salary = 2500, Email = "ivanenko@company.com" });
            employees.Add(new Employee { FullName = "Петренко П.П.", Position = "Manager", Salary = 1800, Email = "petrenko@company.com" });
            employees.Add(new Employee { FullName = "Сидоренко О.О.", Position = "QA", Salary = 1500, Email = "sydorenko@company.com" });

            while (true)
            {
                Console.WriteLine("1 - Додати");
                Console.WriteLine("2 - Видалити");
                Console.WriteLine("3 - Змінити");
                Console.WriteLine("4 - Пошук");
                Console.WriteLine("5 - Сортування");
                Console.WriteLine("6 - Показати всіх");
                Console.WriteLine("0 - Вихід");
                Console.Write("Вибір: ");

                string choice = Console.ReadLine();

                if (choice == "1") AddEmployee();
                else if (choice == "2") RemoveEmployee();
                else if (choice == "3") EditEmployee();
                else if (choice == "4") SearchEmployee();
                else if (choice == "5") SortEmployees();
                else if (choice == "6") PrintList(employees);
                else if (choice == "0") break;
            }
        }

        static void AddEmployee()
        {
            Employee emp = new Employee();

            Console.Write("ПІБ: ");
            emp.FullName = Console.ReadLine();

            Console.Write("Посада: ");
            emp.Position = Console.ReadLine();

            Console.Write("Зарплата: ");
            emp.Salary = decimal.Parse(Console.ReadLine());

            Console.Write("Email: ");
            emp.Email = Console.ReadLine();

            employees.Add(emp);
        }

        static void RemoveEmployee()
        {
            PrintList(employees);
            Console.Write("Номер для видалення: ");
            int index = int.Parse(Console.ReadLine()) - 1;

            if (index >= 0 && index < employees.Count)
            {
                employees.RemoveAt(index);
            }
        }

        static void EditEmployee()
        {
            PrintList(employees);
            Console.Write("Номер для зміни: ");
            int index = int.Parse(Console.ReadLine()) - 1;

            if (index >= 0 && index < employees.Count)
            {
                Employee emp = employees[index];

                Console.Write("Нове ПІБ (або Enter): ");
                string val = Console.ReadLine();
                if (val != "") emp.FullName = val;

                Console.Write("Нова посада (або Enter): ");
                val = Console.ReadLine();
                if (val != "") emp.Position = val;

                Console.Write("Нова зарплата (або Enter): ");
                val = Console.ReadLine();
                if (val != "") emp.Salary = decimal.Parse(val);

                Console.Write("Новий email (або Enter): ");
                val = Console.ReadLine();
                if (val != "") emp.Email = val;
            }
        }

        static void SearchEmployee()
        {
            Console.WriteLine("1 - За ПІБ, 2 - За посадою, 3 - За email, 4 - За мін. зарплатою");
            string mode = Console.ReadLine();
            Console.Write("Значення: ");
            string query = Console.ReadLine().ToLower();

            List<Employee> result = new List<Employee>();

            if (mode == "1")
                result = employees.Where(e => e.FullName.ToLower().Contains(query)).ToList();
            else if (mode == "2")
                result = employees.Where(e => e.Position.ToLower().Contains(query)).ToList();
            else if (mode == "3")
                result = employees.Where(e => e.Email.ToLower().Contains(query)).ToList();
            else if (mode == "4" && decimal.TryParse(query, out decimal minSal))
                result = employees.Where(e => e.Salary >= minSal).ToList();

            PrintList(result);
        }

        static void SortEmployees()
        {
            Console.WriteLine("1 - За ПІБ, 2 - За посадою, 3 - За зарплатою, 4 - За email");
            string mode = Console.ReadLine();

            if (mode == "1")
                employees = employees.OrderBy(e => e.FullName).ToList();
            else if (mode == "2")
                employees = employees.OrderBy(e => e.Position).ToList();
            else if (mode == "3")
                employees = employees.OrderBy(e => e.Salary).ToList();
            else if (mode == "4")
                employees = employees.OrderBy(e => e.Email).ToList();

            PrintList(employees);
        }

        static void PrintList(List<Employee> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Список порожній");
                return;
            }

            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {list[i]}");
            }
        }
    }
}