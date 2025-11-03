using System;

class Employee
{
    private double basicSalary;

    public double BasicSalary
    {
        set { basicSalary = value; }
    }

    public double TotalSalary
    {
        get { return basicSalary + (0.2 * basicSalary); }
    }
}

/*class Program
{
    static void Main()
    {
        Employee emp = new Employee();
        emp.BasicSalary = 30000;  

        Console.WriteLine($"Basic Salary: 30000");
        Console.WriteLine($"Total Salary (with 20% bonus): {emp.TotalSalary}");
    }
}*/
