using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DzNumber13_transport_system_
{
    public class Car : Transport
    {
        private bool _door;
        public bool Door { get; }

        public void Honk()
        {
            Console.WriteLine("бип-бип");
        }

        public Car(string model, int speed, bool door): base(model, speed)
        {
            _door = door;
        }
    }
}
