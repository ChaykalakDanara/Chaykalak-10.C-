using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chaykalak_10.C_
{
    class Student : Person
    {
        public string? University { get; set; }
        public override void SayHello()
        {
            base.SayHello();
            Console.WriteLine($"Я учусь в {University}.");
        }
    }
}
