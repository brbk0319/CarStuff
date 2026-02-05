using CarStuff;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace ZoomZoom
{
    public class Program
    {
        public static void Main()
        {
            Dictionary<Guid, Car> carDictionary = new();

            Car car1 = new Car();
            Car car2 = new Car();

            carDictionary.Add(car1.ID, car1);
            carDictionary.Add(car2.ID, car2);

            foreach (var key in carDictionary.Keys)
            {
                Console.WriteLine($"ID: {key} | Model: {carDictionary[key].Model}");
            }
        }
    }
}