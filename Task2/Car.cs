using System;

namespace VehicleApp
{
    public class Car : Vehicle
    {
        public int Seats { get; set; }

        public Car(string brand, double speed, int seats) : base(brand, speed)
        {
            Seats = seats;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Seats: {Seats}");
        }
    }
}
