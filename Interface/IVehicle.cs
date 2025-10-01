using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolyMorfDemo.Interface
{
    internal interface IVehicle
    {
        string Speed { get; set; }

        void MakeSound();

        void Drive();
    }
}
