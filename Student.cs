using System;

class Student
{
    private int age;
    public int Age
    {
        get { return age; }
        set
        {
            if (value >= 5 && value <= 25)
                age = value;
            else
                age = 18; 
        }
    }
}

/*class Program
{
    static void Main()
    {
        Student s1 = new Student { Age = 4 };   // invalid, set to 18
        Student s2 = new Student { Age = 20 };  // valid
        Student s3 = new Student { Age = 30 };  // invalid, set to 18

        Console.WriteLine($"Age(4): {s1.Age}");
        Console.WriteLine($"Age(20): {s2.Age}");
        Console.WriteLine($"Age(30): {s3.Age}");
    }
}*/