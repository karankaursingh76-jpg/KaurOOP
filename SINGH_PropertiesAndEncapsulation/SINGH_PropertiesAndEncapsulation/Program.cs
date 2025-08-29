using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SINGH_PropertiesAndEncapsulation
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Karandeep Kaur D. Singh
            //IT306
            //Basics on Encapsulation


            //Instantiate the shirt class
            Shirt shirt = new Shirt();

            //Set the properties for the shirt fields
            shirt.Brand = "Oxygen";
            shirt.Color = "Black";

            //Display the shirt information
            shirt.DisplayInfo();

            Console.ReadKey();
        }
    }
}
