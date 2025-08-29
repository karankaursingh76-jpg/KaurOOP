using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SINGH_COConstructorUserInput
{
    internal class Car
    {
        //Declaring the fields
        public string name;
        public string color;
        public string brand;

        public Car (string tname, string tcolor, string tbrand)
        {
           name = tname;
           color = tcolor;
           brand = tbrand;
        }
        public void DisplayCarDetails()

        {
            Console.Clear();
            Console.WriteLine(Environment.NewLine);
            Console.WriteLine("----- Here are my Car Details -----");
            Console.WriteLine("Car Name: " + name);
            Console.WriteLine(" Car Color: " + color);
            Console.WriteLine(" Car Brand:" + brand);



        }
    } 

}
