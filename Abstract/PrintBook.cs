using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolyMorfDemo.Abstract
{
    internal class PrintBook : Book
    {
        public PrintBook(string title) : base(title)
        {

        }

        public override void Open()
        {
            Console.WriteLine("Detta är en fysisk kopia!");
        }
    }
}
