using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolyMorfDemo.Interface
{
    internal class Bike : IVehicle
    {
        public string Speed { get; set; }

        public void Drive()
        {
            Console.WriteLine("Nu kör vi liite försiktigt!");
        }

        public void MakeSound()
        {
            Console.WriteLine("Bling bling!");
        }
    }
}
