using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolyMorfDemo.VirtualOverride
{
    internal class Animal
    {
        public string Name { get; set; }
        
        public void PrintName()
        {
            Console.WriteLine($"Djuret heter: {Name}");
        }

        public virtual void MakeSound()
        {
            Console.WriteLine("Obestämt ljud");
        }
    }
}
