using CarStuff;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageStuff
{
    public class Garage
    {
        List<Car> Cars;

        public Garage() { Cars = new List<Car>(); }

        public void AddCar(Car car)
        {
            Cars.Add(car); 
        }

        public void RemoveCar(Car car)
        {
            Cars.Remove(car);
        }

        public void DisplayCars()
        {
            Console.WriteLine("Here are the cars you have in your garage:");
            foreach (Car car in Cars)
            {
                Console.WriteLine(car.Model);
            }
        }
    }
}
