using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SINGH_EncapsulationUserInput
{
    internal class Shirt
    {
        //Declare the properties of the shirt class
        public string Brand { get; set; }
        public string Color { get; set; }

        public void DisplayshirtDetails()
        {
            Console.Clear();
            Console.WriteLine(Environment.NewLine);
            Console.WriteLine("----Shirt Details----");
            Console.WriteLine("Brand Name: " + Brand);
            Console.WriteLine("Color: " + Color);



        }
    }
}  

