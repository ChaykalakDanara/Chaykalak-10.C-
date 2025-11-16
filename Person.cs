using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chaykalak_10.C_
{
    internal class Person
    {
        public string? Name { get; set; }

        public virtual void SayHello()
        {
            Console.WriteLine($"Привет, меня зовут {Name}!");
        }
    }
}
