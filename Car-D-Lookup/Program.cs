using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;
using CarStuff;
using GarageStuff;


namespace ZoomZoom
{
    public class Program
    {
        public static void Main()
        {
            Garage garage = new Garage();

            Car car1 = new Car();
            Car car2 = new Car();

            garage.AddCar(car1);
            garage.AddCar(car2);

            garage.DisplayCars();
        }
    }
}