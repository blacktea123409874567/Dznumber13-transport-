using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DzNumber13_transport_system_
{
    public class Bicycle : Transport
    {
        private bool _HasBasket;
        public bool HasBasket {  get { return _HasBasket; } }


        public void RingBell()
        {
            Console.WriteLine("Дзинь-дзинь!");
        }


        public Bicycle(string model, int speed, bool Basket) : base(model, speed)
        {
            _HasBasket = Basket;
        }
    }
}
