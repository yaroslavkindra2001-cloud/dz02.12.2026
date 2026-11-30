
using System;
using System.Linq;

class Employee
{
    public string Name;
    public string Position;
    public string Phone;
    public string Email;
    public double Salary;

    public Employee(string name, string position, string phone, string email, double salary)
    {
        Name = name;
        Position = position;
        Phone = phone;
        Email = email;
        Salary = salary;
    }
}

class Company
{
    public string Name;
    public DateTime FoundationDate;
    public string Business;
    public string Director;
    public int EmployeesCount;
    public string Address;
    public Employee[] Employees;

    public Company(string name, DateTime date, string business,
        string director, int count, string address, Employee[] employees)
    {
        Name = name;
        FoundationDate = date;
        Business = business;
        Director = director;
        EmployeesCount = count;
        Address = address;
        Employees = employees;
    }

    public override string ToString()
    {
        return Name + " | " + Business + " | " + Director +
               " | " + EmployeesCount + " | " + Address;
    }
}

class Program
{
    static void Main()
    {
        Employee[] employees1 =
        {
            new Employee("Lionel Messi", "Manager", "231234567", "lionel@gmail.com", 5000),
            new Employee("John White", "Developer", "441234567", "john@gmail.com", 4000),
            new Employee("David Black", "Manager", "231112222", "david@gmail.com", 3500)
        };

        Employee[] employees2 =
        {
            new Employee("Lionel Brown", "Designer", "231998877", "dianna@gmail.com", 3000),
            new Employee("Michael Green", "Manager", "551234567", "michael@gmail.com", 4500),
            new Employee("Daniel White", "Developer", "231111111", "daniel@gmail.com", 2500)
        };

        Employee[] employees3 =
        {
            new Employee("Lionel Black", "Manager", "991234567", "lionel@company.com", 6000),
            new Employee("Alex Smith", "Designer", "231234000", "alex@gmail.com", 3200)
        };

        Company[] companies =
        {
            new Company("White Food", new DateTime(2020, 5, 10),
                "Marketing", "John White", 150, "London", employees1),

            new Company("Black Technology", new DateTime(2022, 3, 15),
                "IT", "David Black", 250, "London", employees2),

            new Company("Food Market", new DateTime(2024, 1, 20),
                "Marketing", "Lionel Black", 80, "Paris", employees3),

            new Company("White Store", new DateTime(2025, 6, 10),
                "IT", "Michael Green", 320, "London", employees1)
        };

        Console.WriteLine("========== ЗАВДАННЯ 1 ==========");

        // Всі фірми
        var q1 = from c in companies
                 select c;

        Print(q1);

        // Фірми, у назві яких є Food
        var q2 = from c in companies
                 where c.Name.Contains("Food")
                 select c;

        Print(q2);

        // Фірми з маркетингу
        var q3 = from c in companies
                 where c.Business == "Marketing"
                 select c;

        Print(q3);

        // Маркетинг або IT
        var q4 = from c in companies
                 where c.Business == "Marketing" || c.Business == "IT"
                 select c;

        Print(q4);

        // Більше 100 співробітників
        var q5 = from c in companies
                 where c.EmployeesCount > 100
                 select c;

        Print(q5);

        // Від 100 до 300 співробітників
        var q6 = from c in companies
                 where c.EmployeesCount >= 100 && c.EmployeesCount <= 300
                 select c;

        Print(q6);

        // Фірми в Лондоні
        var q7 = from c in companies
                 where c.Address == "London"
                 select c;

        Print(q7);

        // Прізвище директора White
        var q8 = from c in companies
                 where c.Director.Split(' ').Last() == "White"
                 select c;

        Print(q8);

        // Засновані більше двох років тому
        var q9 = from c in companies
                 where c.FoundationDate < DateTime.Now.AddYears(-2)
                 select c;

        Print(q9);

        // З дня заснування минуло 123 дні
        var q10 = from c in companies
                  where (DateTime.Now - c.FoundationDate).Days == 123
                  select c;

        Print(q10);

        // Прізвище директора Black і назва містить White
        var q11 = from c in companies
                  where c.Director.Split(' ').Last() == "Black"
                  && c.Name.Contains("White")
                  select c;

        Print(q11);

        Console.WriteLine("\n========== ЗАВДАННЯ 2 ==========");

        // Всі фірми
        Print(companies.Select(c => c));

        // Назва містить Food
        Print(companies.Where(c => c.Name.Contains("Food")));

        // Маркетинг
        Print(companies.Where(c => c.Business == "Marketing"));

        // Маркетинг або IT
        Print(companies.Where(c => c.Business == "Marketing" || c.Business == "IT"));

        // Більше 100 співробітників
        Print(companies.Where(c => c.EmployeesCount > 100));

        // Від 100 до 300 співробітників
        Print(companies.Where(c => c.EmployeesCount >= 100 && c.EmployeesCount <= 300));

        // Лондон
        Print(companies.Where(c => c.Address == "London"));

        // Директор White
        Print(companies.Where(c => c.Director.Split(' ').Last() == "White"));

        // Більше двох років
        Print(companies.Where(c => c.FoundationDate < DateTime.Now.AddYears(-2)));

        // 123 дні
        Print(companies.Where(c => (DateTime.Now - c.FoundationDate).Days == 123));

        // Директор Black і назва White
        Print(companies.Where(c =>
            c.Director.Split(' ').Last() == "Black" &&
            c.Name.Contains("White")));

        Console.WriteLine("\n========== ЗАВДАННЯ 3 ==========");

        // Всі співробітники конкретної фірми
        var e1 = from c in companies
                 where c.Name == "White Food"
                 from e in c.Employees
                 select e;

        PrintEmployees(e1);

        // Зарплата більша за 4000
        var e2 = from c in companies
                 where c.Name == "White Food"
                 from e in c.Employees
                 where e.Salary > 4000
                 select e;

        PrintEmployees(e2);

        // Менеджери всіх фірм
        var e3 = from c in companies
                 from e in c.Employees
                 where e.Position == "Manager"
                 select e;

        PrintEmployees(e3);

        // Телефон починається з 23
        var e4 = from c in companies
                 from e in c.Employees
                 where e.Phone.StartsWith("23")
                 select e;

        PrintEmployees(e4);

        // Email починається з di
        var e5 = from c in companies
                 from e in c.Employees
                 where e.Email.StartsWith("di")
                 select e;

        PrintEmployees(e5);

        // Ім'я Lionel
        var e6 = from c in companies
                 from e in c.Employees
                 where e.Name.Split(' ')[0] == "Lionel"
                 select e;

        PrintEmployees(e6);

        Console.WriteLine("\n========== ЗАВДАННЯ 4 ==========");

        int[] numbers = { 121, 75, 81, 99, 123, 456, 38, 111 };

        var ascending = from n in numbers
                        orderby SumDigits(n) ascending
                        select n;

        Console.WriteLine("За зростанням:");
        foreach (int n in ascending)
            Console.Write(n + " ");

        var descending = from n in numbers
                         orderby SumDigits(n) descending
                         select n;

        Console.WriteLine("\nЗа спаданням:");
        foreach (int n in descending)
            Console.Write(n + " ");

        Console.WriteLine();
    }

    static void Print(System.Collections.Generic.IEnumerable<Company> list)
    {
        Console.WriteLine("\n--------------------");

        foreach (Company c in list)
            Console.WriteLine(c);
    }

    static void PrintEmployees(System.Collections.Generic.IEnumerable<Employee> list)
    {
        Console.WriteLine("\n--------------------");

        foreach (Employee e in list)
        {
            Console.WriteLine(e.Name + " | " + e.Position +
                " | " + e.Phone + " | " + e.Email + " | " + e.Salary);
        }
    }

    static int SumDigits(int number)
    {
        number = Math.Abs(number);
        int sum = 0;

        while (number > 0)
        {
            sum += number % 10;
            number /= 10;
        }

        return sum;
    }
}
