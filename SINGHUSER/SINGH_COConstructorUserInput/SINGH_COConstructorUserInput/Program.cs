using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SINGH_COConstructorUserInput
{
    internal class Program
    {
        static void Main(string[] args)
        {
        //Name: Karandeep Kaur D. Singh
        //Section: IT 306P
        // User Input with Constructor
        Main:
            Console.Clear();
            //Ask the users the input values
            Console.WriteLine("This program will ask your favorite car.\n\n");
            Console.Write("Enter Name of the car: \t\t ");
            string tname = Console.ReadLine();

            Console.Write("Enter the color of the car: \t");
            string tcolor = Console.ReadLine();

            Console.Write("Enter the brand of the car: \t");
            string tbrand = Console.ReadLine();

            //Initiate a class object
            Car car1 = new Car(tname, tcolor, tbrand);

            //Call the Method to Display
            car1.DisplayCarDetails();

            //Input another car details
            Console.Write("\nDo you want to try again (yes/no)? ");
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
     
