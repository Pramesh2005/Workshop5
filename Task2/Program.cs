using System;
using VehicleApp;

namespace Task2
{
    class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car("Toyota", 180, 5);
            Motorcycle bike = new Motorcycle("Yamaha", 120, true);

            // Demonstrating code reusability
            car.Start();
            car.DisplayInfo();
            car.Stop();

            Console.WriteLine();

            bike.Start();
            bike.DisplayInfo();
            bike.Stop();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
