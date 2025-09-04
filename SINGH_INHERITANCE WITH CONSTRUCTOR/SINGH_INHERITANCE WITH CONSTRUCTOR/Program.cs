using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SINGH_INHERITANCE_WITH_CONSTRUCTOR
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Singh, Karandeep Kaur D.
            // IT306
            // EXER_06: Simple Inheritance

            // Student instantiate object
            Student student = new Student("Karan Singh", "BSIT");

            // Call method to display
            student.DisplayStudType();
            //student.BasicInfo(); 

            // Regular Student instantiate object
            RegularStudent regularStudent = new RegularStudent("Tabo Toni Isbelle", "BSIT", "IT306");

            // Call method to display regular student 
            regularStudent.SectionEnrolled(); 

            // Irregular Student instantiate object
            IrregularStudent irregularStudent = new IrregularStudent("Joy Espinosa", "BSTM", 18);

            // Call method to display irregular student 
            irregularStudent.EnrolledSemUnits();

            Console.ReadLine();
        }
    }
}
