using PolyMorfDemo.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolyMorfDemo.Interface
{
    internal class Car : IVehicle, IFly
    {
        public string Speed { get; set; }

        public void Drive()
        {
            Console.WriteLine("Bilen startar!");
        }

        public void MakeSound()
        {
            Console.WriteLine("TOO TOOT, VROOOM");
        }

        public void Fly()
        {
            Console.WriteLine("Bilar kan inte flyga... ÄN!");
        }
    }
}
