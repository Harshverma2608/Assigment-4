using System;

class Car
{
    private int speed;
    public int Speed
    {
        get { return speed; }
        set
        {
            if (value > 180)
                speed = 180; 
            else
                speed = value;
        }
    }
}

/*class Program
{
    static void Main()
    {
        Car car = new Car();

        car.Speed = 150;   
        Console.WriteLine($"Speed set to 150 → Actual Speed: {car.Speed}");

        car.Speed = 200;   
        Console.WriteLine($"Speed set to 200 → Actual Speed: {car.Speed}");
    }
}*/
