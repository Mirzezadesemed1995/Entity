using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16
{
    public class Rent
    {
        public void Rentservice(Car car, int days)
        {
            if (!car.IsAvaliable)
            {
                throw new InvalidOperationException("Bu masin artiq icarededir");
            }
            if(days<=0)
            {
                throw new ArgumentException("Gunu duzgun daxil edin");
                car.IsAvaliable = false;
            }
            decimal totalPrice = days * car.PricePerDay;
            Console.WriteLine($"{car.Model} masini{days}guncluk icareye verildi");
            Console.WriteLine($"Umumi qiymet{totalPrice}Azn");
        }


    }
}
