using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace COM_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Motor motor = new Motor();
            motor.Ligar();

        }
        public class Motor
        {    public void Ligar()
            {
                Console.WriteLine("Motor ligado!");
            }
        }
        public class Carro 
        {
            public void Dirigir()
            {
                Motor motor = new Motor();
                motor.Ligar();
            }
        }

    }
}
