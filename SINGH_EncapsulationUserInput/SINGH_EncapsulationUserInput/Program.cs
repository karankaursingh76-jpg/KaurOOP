using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SINGH_EncapsulationUserInput
{
    internal class Program
    {
        static void Main(string[] args)
        {
        Main:
            Console.Clear();
            Console.WriteLine("This program will ask you about Shirt details.\n\n");
            Console.Write("Brand Name: \t");
            string bbrand = Console.ReadLine();

            Console.Write("Color: \t");
            string bcolor = Console.ReadLine();



            //Instantiate the Shoe Class
            Shirt myshirt = new Shirt();

            myshirt.Brand = bbrand;
            myshirt.Color = bcolor;

            //Call the Method to display  the Shoe details Information
            myshirt.DisplayshirtDetails();

            //Input another Student details
            Console.WriteLine("\n Do you want to input another Shirt details (yes/no)?  ");
            string ans = Console.ReadLine();

            if (ans == "yes")
            {
                goto Main;
            }
            else if (ans == "no")
            {
                return;
            }

        }
    }
}
