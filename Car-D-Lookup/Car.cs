using System;
using System.Collections.Generic;
using System.Text;

namespace CarStuff
{
    public class Car
    {
        public Guid ID { get; set; }
        public string Model { get; set; }

        public Car() 
        { 
            ID = Guid.NewGuid();
            GetModel();
        }

        public Car(Guid id, string model) 
        { 
            ID = id; Model = model; 
        }
        
        public string GetModel()
        {
            Console.WriteLine("What is the Model of your car?");
            Model = Console.ReadLine() ?? "";
            return Model; 
        }
    }
}
