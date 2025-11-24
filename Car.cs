using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16
{
    public class Car
    {

        public string Model { get; set; }
        public bool IsAvaliable { get; set; } = true;
        public decimal PricePerDay { get; set; }
        public Car(string model, decimal priceperday)
        {
            Model = model;
            PricePerDay = priceperday;
        }

       
    }
}
