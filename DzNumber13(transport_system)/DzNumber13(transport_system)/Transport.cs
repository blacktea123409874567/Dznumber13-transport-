using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DzNumber13_transport_system_
{
    public class Transport
    {
        protected string _model {  get; }

        protected int _speed {  get; }

        public void Move()
        {
            Console.WriteLine($"move {_speed} meters");
        }

        public Transport(string model, int speed ) 
        {
            if (string.IsNullOrWhiteSpace(model))
            {
                throw new ArgumentNullException("model is Null or White Space");
            }
            _model = model;
            _speed = speed;
        }

        public override string ToString() 
        {
            return $"{_model} has an average speed of {_speed} meter of second";
        }
    }
}
