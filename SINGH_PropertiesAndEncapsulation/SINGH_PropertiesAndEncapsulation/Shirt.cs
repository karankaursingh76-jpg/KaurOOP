using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SINGH_PropertiesAndEncapsulation
{
    internal class Shirt
    {
        //Declare the properties of the shirt class
        private string brand;
        private string color;

        //Set properties for the shirt fields

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }
        public string Color
        {
            get { return color; }
            set { color = value; }
        }


            //Method to display the shirt details 

            public void DisplayInfo()
        {
            Console.WriteLine($"Brand: {Brand} \nColor: {Color}");
        }

    } 
}
